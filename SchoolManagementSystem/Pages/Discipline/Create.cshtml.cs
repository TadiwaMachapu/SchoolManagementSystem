using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace SchoolManagementSystem.Pages.Discipline;

[Authorize(Roles = "Admin,Teacher")]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public CreateModel(ApplicationDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public List<StudentOption> Students { get; set; } = new();
    public List<OffenceTypeOption> OffenceTypes { get; set; } = new();

    public class InputModel
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        public int OffenceTypeId { get; set; }

        [Required]
        [Range(1, 1000)]
        public int Points { get; set; }

        [Required]
        public string Description { get; set; } = string.Empty;

        public IFormFile? EvidencePhoto { get; set; }

        public DateTime? IncidentDate { get; set; }

        public string Status { get; set; } = "Active";
    }

    public class StudentOption
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Grade { get; set; }
    }

    public class OffenceTypeOption
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Points { get; set; }
    }

    public async Task OnGetAsync()
    {
        await LoadOptionsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return Page();
        }

        var userId = User.Identity?.Name;
        if (string.IsNullOrEmpty(userId)) return RedirectToPage("/Identity/Account/Login");

        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userId);
        if (user == null) return RedirectToPage("/Identity/Account/Login");

        // Verify teacher has access to this student
        if (!User.IsInRole("Admin"))
        {
            var student = await _context.Students
                .Include(s => s.Class)
                .FirstOrDefaultAsync(s => s.Id == Input.StudentId);

            if (student?.ClassId == null) return Forbid();

            var hasAccess = await _context.TeacherClasses
                .AnyAsync(tc => tc.TeacherId == user.Id && tc.ClassId == student.ClassId);

            if (!hasAccess) return Forbid();
        }

        string? photoPath = null;
        if (Input.EvidencePhoto != null && Input.EvidencePhoto.Length > 0)
        {
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "discipline");
            Directory.CreateDirectory(uploadsFolder);
            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(Input.EvidencePhoto.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await Input.EvidencePhoto.CopyToAsync(stream);
            }
            photoPath = $"/uploads/discipline/{uniqueFileName}";
        }

        var record = new DisciplineRecord
        {
            StudentId = Input.StudentId,
            OffenceTypeId = Input.OffenceTypeId,
            Points = Input.Points,
            Description = Input.Description,
            EvidencePhoto = photoPath,
            IncidentDate = Input.IncidentDate ?? DateTime.UtcNow,
            RecordedAt = DateTime.UtcNow,
            RecordedByUserId = user.Id,
            Status = Input.Status
        };

        _context.DisciplineRecords.Add(record);
        await _context.SaveChangesAsync();

        // Create notification for parent
        var studentForNotification = await _context.Students
            .Include(s => s.Parent)
            .FirstOrDefaultAsync(s => s.Id == Input.StudentId);

        if (studentForNotification?.ParentId != null)
        {
            var notification = new Notification
            {
                UserId = studentForNotification.ParentId,
                Title = "Discipline Record Added",
                Message = $"A discipline record has been added for {studentForNotification.FirstName} {studentForNotification.LastName}",
                Type = "Warning",
                RelatedEntityType = "Discipline",
                RelatedEntityId = record.Id
            };
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }

    private async Task LoadOptionsAsync()
    {
        var userId = User.Identity?.Name;
        if (string.IsNullOrEmpty(userId)) return;

        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userId);
        if (user == null) return;

        IQueryable<Student> studentQuery = _context.Students.Where(s => s.IsActive);

        if (!User.IsInRole("Admin"))
        {
            var teacherClasses = await _context.TeacherClasses
                .Where(tc => tc.TeacherId == user.Id)
                .Select(tc => tc.ClassId)
                .ToListAsync();

            studentQuery = studentQuery.Where(s => s.ClassId.HasValue && teacherClasses.Contains(s.ClassId.Value));
        }

        Students = await studentQuery
            .OrderBy(s => s.LastName)
            .ThenBy(s => s.FirstName)
            .Select(s => new StudentOption
            {
                Id = s.Id,
                Name = $"{s.FirstName} {s.LastName}",
                Grade = s.Grade
            })
            .ToListAsync();

        OffenceTypes = await _context.OffenceTypes
            .Where(o => o.IsActive)
            .OrderBy(o => o.Name)
            .Select(o => new OffenceTypeOption
            {
                Id = o.Id,
                Name = o.Name,
                Points = o.Points
            })
            .ToListAsync();
    }
}

