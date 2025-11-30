using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Data;

namespace SchoolManagementSystem.Pages.Parents;

[Authorize(Roles = "Parent")]
public class MarksModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public MarksModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<MarkDto> Marks { get; set; } = new();

    public async Task OnGetAsync()
    {
        var userId = User.Identity?.Name;
        if (string.IsNullOrEmpty(userId)) return;

        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userId);
        if (user == null) return;

        var children = await _context.Students
            .Where(s => s.ParentId == user.Id && s.IsActive)
            .Select(s => s.Id)
            .ToListAsync();
        
        if (!children.Any()) return;

        var marks = await _context.Marks
            .Include(m => m.Subject)
            .Include(m => m.Student)
            .Where(m => children.Contains(m.StudentId))
            .OrderByDescending(m => m.AssessmentDate)
            .ToListAsync();

        Marks = marks.Select(m => new MarkDto
        {
            StudentName = $"{m.Student!.FirstName} {m.Student.LastName}",
            SubjectName = m.Subject?.Name ?? "Unknown",
            AssessmentType = m.AssessmentType,
            Score = m.Score,
            MaxScore = m.MaxScore,
            Percentage = m.Percentage,
            Date = m.AssessmentDate
        }).ToList();
    }

    public class MarkDto
    {
        public string StudentName { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public string AssessmentType { get; set; } = string.Empty;
        public decimal Score { get; set; }
        public decimal MaxScore { get; set; }
        public decimal Percentage { get; set; }
        public DateTime Date { get; set; }
    }
}


