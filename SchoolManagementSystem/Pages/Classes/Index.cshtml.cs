using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Data;

namespace SchoolManagementSystem.Pages.Classes;

[Authorize(Roles = "Admin,Teacher")]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<ClassDto> Classes { get; set; } = new();

    public async Task OnGetAsync()
    {
        var userId = User.Identity?.Name;
        if (string.IsNullOrEmpty(userId)) return;

        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userId);
        if (user == null) return;

        IQueryable<Models.Class> query = _context.Classes;

        if (!User.IsInRole("Admin"))
        {
            var teacherClassIds = await _context.TeacherClasses
                .Where(tc => tc.TeacherId == user.Id)
                .Select(tc => tc.ClassId)
                .ToListAsync();

            query = query.Where(c => teacherClassIds.Contains(c.Id));
        }

        var classes = await query
            .OrderBy(c => c.Grade)
            .ThenBy(c => c.Name)
            .ToListAsync();

        Classes = new List<ClassDto>();
        foreach (var c in classes)
        {
            var studentCount = await _context.Students.CountAsync(s => s.ClassId == c.Id && s.IsActive);
            var teacherCount = await _context.TeacherClasses.CountAsync(tc => tc.ClassId == c.Id);

            Classes.Add(new ClassDto
            {
                Id = c.Id,
                Name = c.Name,
                Grade = c.Grade,
                StudentCount = studentCount,
                TeacherCount = teacherCount
            });
        }
    }

    public class ClassDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Grade { get; set; }
        public int StudentCount { get; set; }
        public int TeacherCount { get; set; }
    }
}


