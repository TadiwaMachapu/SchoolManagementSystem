using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Data;

namespace SchoolManagementSystem.Pages.Parents;

[Authorize(Roles = "Parent")]
public class MyChildModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public MyChildModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public ChildDto? Child { get; set; }
    public List<ChildDto> AllChildren { get; set; } = new();

    public async Task OnGetAsync(int? id)
    {
        var userId = User.Identity?.Name;
        if (string.IsNullOrEmpty(userId)) return;

        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userId);
        if (user == null) return;

        var children = await _context.Students
            .Include(s => s.Class)
            .Where(s => s.ParentId == user.Id && s.IsActive)
            .OrderBy(s => s.Grade)
            .ThenBy(s => s.LastName)
            .ToListAsync();

        AllChildren = children.Select(c => new ChildDto
        {
            Id = c.Id,
            StudentNumber = c.StudentNumber,
            FirstName = c.FirstName,
            LastName = c.LastName,
            DateOfBirth = c.DateOfBirth,
            Grade = c.Grade,
            ClassName = c.Class?.Name
        }).ToList();

        var child = id.HasValue
            ? children.FirstOrDefault(c => c.Id == id.Value)
            : children.FirstOrDefault();

        if (child != null)
        {
            Child = new ChildDto
            {
                Id = child.Id,
                StudentNumber = child.StudentNumber,
                FirstName = child.FirstName,
                LastName = child.LastName,
                DateOfBirth = child.DateOfBirth,
                Grade = child.Grade,
                ClassName = child.Class?.Name,
                MedicalNotes = child.MedicalNotes,
                EmergencyContactName = child.EmergencyContactName,
                EmergencyContactPhone = child.EmergencyContactPhone
            };
        }
    }

    public class ChildDto
    {
        public int Id { get; set; }
        public string StudentNumber { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public int Grade { get; set; }
        public string? ClassName { get; set; }
        public string? MedicalNotes { get; set; }
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactPhone { get; set; }
    }
}


