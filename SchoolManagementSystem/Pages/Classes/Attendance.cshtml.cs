using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem.Pages.Classes;

[Authorize(Roles = "Admin,Teacher")]
public class AttendanceModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public AttendanceModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public List<StudentOption> Students { get; set; } = new();
    public List<ClassOption> Classes { get; set; } = new();

    public class InputModel
    {
        public int ClassId { get; set; }

        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Now;
    }

    public class StudentOption
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class ClassOption
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public async Task OnGetAsync()
    {
        await LoadClassesAsync();
    }

    public async Task OnPostAsync()
    {
        await LoadClassesAsync();
        if (Input.ClassId > 0)
        {
            await LoadStudentsAsync();
        }
    }

    public async Task<IActionResult> OnPostSaveAsync(List<AttendanceInput> Attendance)
    {
        if (!ModelState.IsValid || Attendance == null)
        {
            await LoadClassesAsync();
            await LoadStudentsAsync();
            return Page();
        }

        var userId = User.Identity?.Name;
        if (string.IsNullOrEmpty(userId)) return RedirectToPage("/Identity/Account/Login");

        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userId);
        if (user == null) return RedirectToPage("/Identity/Account/Login");

        foreach (var att in Attendance)
        {
            var attendance = new Models.Attendance
            {
                StudentId = att.StudentId,
                ClassId = Input.ClassId,
                Date = Input.Date,
                Status = att.Status,
                RecordedByUserId = user.Id,
                RecordedAt = DateTime.UtcNow
            };
            _context.Attendances.Add(attendance);
        }

        await _context.SaveChangesAsync();
        return RedirectToPage("./Attendance");
    }

    private async Task LoadClassesAsync()
    {
        var userId = User.Identity?.Name;
        if (string.IsNullOrEmpty(userId)) return;

        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userId);
        if (user == null) return;

        IQueryable<Class> query = _context.Classes;

        if (!User.IsInRole("Admin"))
        {
            var teacherClassIds = await _context.TeacherClasses
                .Where(tc => tc.TeacherId == user.Id)
                .Select(tc => tc.ClassId)
                .ToListAsync();

            query = query.Where(c => teacherClassIds.Contains(c.Id));
        }

        Classes = await query
            .OrderBy(c => c.Name)
            .Select(c => new ClassOption { Id = c.Id, Name = c.Name })
            .ToListAsync();
    }

    private async Task LoadStudentsAsync()
    {
        if (Input.ClassId <= 0) return;

        Students = await _context.Students
            .Where(s => s.ClassId == Input.ClassId && s.IsActive)
            .OrderBy(s => s.LastName)
            .ThenBy(s => s.FirstName)
            .Select(s => new StudentOption
            {
                Id = s.Id,
                Name = $"{s.FirstName} {s.LastName}"
            })
            .ToListAsync();
    }

    public class AttendanceInput
    {
        public int StudentId { get; set; }
        public string Status { get; set; } = "Present";
    }
}


