using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Data;

namespace SchoolManagementSystem.Pages.Parents;

[Authorize(Roles = "Parent")]
public class DisciplineModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DisciplineModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<DisciplineRecordDto> Records { get; set; } = new();
    public int TotalPoints { get; set; }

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

        var records = await _context.DisciplineRecords
            .Include(d => d.OffenceType)
            .Include(d => d.Student)
            .Where(d => children.Contains(d.StudentId))
            .OrderByDescending(d => d.RecordedAt)
            .ToListAsync();

        Records = records.Select(r => new DisciplineRecordDto
        {
            Date = r.RecordedAt,
            OffenceType = r.OffenceType?.Name ?? "Unknown",
            Points = r.Points,
            Description = r.Description,
            Status = r.Status,
            StudentName = $"{r.Student!.FirstName} {r.Student.LastName}"
        }).ToList();

        var monthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
        TotalPoints = await _context.DisciplineRecords
            .Where(d => children.Contains(d.StudentId) && d.RecordedAt >= monthStart)
            .SumAsync(d => d.Points);
    }

    public class DisciplineRecordDto
    {
        public DateTime Date { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string OffenceType { get; set; } = string.Empty;
        public int Points { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}


