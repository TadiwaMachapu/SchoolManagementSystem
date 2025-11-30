using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Data;

namespace SchoolManagementSystem.Pages.Marks;

[Authorize]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<MarkDto> Marks { get; set; } = new();
    public List<string> Subjects { get; set; } = new();

    public async Task OnGetAsync()
    {
        var userId = User.Identity?.Name;
        if (string.IsNullOrEmpty(userId)) return;

        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userId);
        if (user == null) return;

        IQueryable<Models.Mark> query = _context.Marks
            .Include(m => m.Student)
            .Include(m => m.Subject);

        if (User.IsInRole("Parent"))
        {
            // Parent sees only their child's marks
            var child = await _context.Students.FirstOrDefaultAsync(s => s.ParentId == user.Id && s.IsActive);
            if (child != null)
            {
                query = query.Where(m => m.StudentId == child.Id);
            }
            else
            {
                Marks = new List<MarkDto>();
                return;
            }
        }
        else if (User.IsInRole("Teacher"))
        {
            // Teacher sees only their students
            var teacherClasses = await _context.TeacherClasses
                .Where(tc => tc.TeacherId == user.Id)
                .Select(tc => tc.ClassId)
                .ToListAsync();

            var studentIds = await _context.Students
                .Where(s => s.ClassId.HasValue && teacherClasses.Contains(s.ClassId.Value))
                .Select(s => s.Id)
                .ToListAsync();

            query = query.Where(m => studentIds.Contains(m.StudentId));
        }

        var marks = await query
            .OrderByDescending(m => m.AssessmentDate)
            .Take(100)
            .ToListAsync();

        Marks = marks.Select(m => new MarkDto
        {
            Id = m.Id,
            StudentName = $"{m.Student!.FirstName} {m.Student.LastName}",
            SubjectName = m.Subject?.Name ?? "Unknown",
            AssessmentType = m.AssessmentType,
            Score = m.Score,
            MaxScore = m.MaxScore,
            Percentage = m.Percentage,
            AssessmentDate = m.AssessmentDate
        }).ToList();

        Subjects = await _context.Subjects
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .Select(s => s.Name)
            .ToListAsync();
    }

    public class MarkDto
    {
        public int Id { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string SubjectName { get; set; } = string.Empty;
        public string AssessmentType { get; set; } = string.Empty;
        public decimal Score { get; set; }
        public decimal MaxScore { get; set; }
        public decimal Percentage { get; set; }
        public DateTime AssessmentDate { get; set; }
    }
}


