using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Data;

namespace SchoolManagementSystem.Pages.Students;

[Authorize(Roles = "Admin,Teacher")]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<StudentDto> Students { get; set; } = new();
    public List<string> ClassNames { get; set; } = new();

    public async Task OnGetAsync()
    {
        var userId = User.Identity?.Name;
        if (string.IsNullOrEmpty(userId)) return;

        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userId);
        if (user == null) return;

        IQueryable<Models.Student> query = _context.Students.Include(s => s.Class).Include(s => s.Parent);

        if (!User.IsInRole("Admin"))
        {
            // Teacher sees only their classes
            var teacherClasses = await _context.TeacherClasses
                .Where(tc => tc.TeacherId == user.Id)
                .Select(tc => tc.ClassId)
                .ToListAsync();

            query = query.Where(s => s.ClassId.HasValue && teacherClasses.Contains(s.ClassId.Value));
        }

        var students = await query
            .Where(s => s.IsActive)
            .OrderBy(s => s.Grade)
            .ThenBy(s => s.LastName)
            .ToListAsync();

        Students = students.Select(s => new StudentDto
        {
            Id = s.Id,
            StudentNumber = s.StudentNumber,
            FirstName = s.FirstName,
            LastName = s.LastName,
            Grade = s.Grade,
            ClassName = s.Class?.Name,
            ParentName = s.Parent != null ? $"{s.Parent.FirstName} {s.Parent.LastName}" : null
        }).ToList();

        ClassNames = await _context.Classes
            .OrderBy(c => c.Name)
            .Select(c => c.Name)
            .ToListAsync();
    }

    public class StudentDto
    {
        public int Id { get; set; }
        public string StudentNumber { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int Grade { get; set; }
        public string? ClassName { get; set; }
        public string? ParentName { get; set; }
    }
}


