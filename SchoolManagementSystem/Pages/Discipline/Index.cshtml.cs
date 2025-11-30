using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Data;

namespace SchoolManagementSystem.Pages.Discipline;

[Authorize(Roles = "Admin,Teacher")]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<DisciplineRecordDto> DisciplineRecords { get; set; } = new();

    public async Task OnGetAsync()
    {
        var userId = User.Identity?.Name;
        if (string.IsNullOrEmpty(userId)) return;

        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userId);
        if (user == null) return;

        IQueryable<Models.DisciplineRecord> query = _context.DisciplineRecords
            .Include(d => d.Student)
            .Include(d => d.OffenceType)
            .Include(d => d.RecordedBy);

        if (!User.IsInRole("Admin"))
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

            query = query.Where(d => studentIds.Contains(d.StudentId));
        }

        var records = await query
            .OrderByDescending(d => d.RecordedAt)
            .Take(100)
            .ToListAsync();

        DisciplineRecords = records.Select(r => new DisciplineRecordDto
        {
            Id = r.Id,
            StudentName = $"{r.Student!.FirstName} {r.Student.LastName}",
            OffenceType = r.OffenceType?.Name ?? "Unknown",
            Points = r.Points,
            Description = r.Description,
            RecordedByName = r.RecordedBy != null ? $"{r.RecordedBy.FirstName} {r.RecordedBy.LastName}" : "Unknown",
            RecordedAt = r.RecordedAt,
            Status = r.Status
        }).ToList();
    }

    public class DisciplineRecordDto
    {
        public int Id { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string OffenceType { get; set; } = string.Empty;
        public int Points { get; set; }
        public string Description { get; set; } = string.Empty;
        public string RecordedByName { get; set; } = string.Empty;
        public DateTime RecordedAt { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}


