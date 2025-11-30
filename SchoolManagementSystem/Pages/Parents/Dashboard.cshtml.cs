using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Data;

namespace SchoolManagementSystem.Pages.Parents;

[Authorize(Roles = "Parent")]
public class DashboardModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DashboardModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<ChildDto> Children { get; set; } = new();
    public int TotalDisciplinePoints { get; set; }
    public int TotalAttendancePercentage { get; set; }
    public decimal TotalAverageMarks { get; set; }
    public int TotalSportsTeams { get; set; }
    public List<DisciplineRecordDto> RecentDiscipline { get; set; } = new();
    public List<NotificationDto> Notifications { get; set; } = new();

    public async Task OnGetAsync()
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

        if (!children.Any()) return;

        Children = children.Select(c => new ChildDto
        {
            Id = c.Id,
            StudentNumber = c.StudentNumber,
            FirstName = c.FirstName,
            LastName = c.LastName,
            Grade = c.Grade,
            ClassName = c.Class?.Name
        }).ToList();

        var childIds = children.Select(c => c.Id).ToList();
        var monthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);

        // Total discipline points (this month)
        TotalDisciplinePoints = await _context.DisciplineRecords
            .Where(d => childIds.Contains(d.StudentId) && d.RecordedAt >= monthStart)
            .SumAsync(d => d.Points);

        // Total attendance percentage (this month)
        var totalDays = await _context.Attendances
            .CountAsync(a => childIds.Contains(a.StudentId) && a.Date >= monthStart);
        var presentDays = await _context.Attendances
            .CountAsync(a => childIds.Contains(a.StudentId) && a.Date >= monthStart && a.Status == "Present");
        TotalAttendancePercentage = totalDays > 0 ? (presentDays * 100 / totalDays) : 0;

        // Total average marks
        var marks = await _context.Marks
            .Where(m => childIds.Contains(m.StudentId))
            .ToListAsync();
        TotalAverageMarks = marks.Any() ? (decimal)marks.Average(m => m.Percentage) : 0;

        // Total sports teams
        TotalSportsTeams = await _context.SportsPlayers
            .CountAsync(sp => childIds.Contains(sp.StudentId) && sp.Status == "Active");

        // Recent discipline (all children)
        var recentRecords = await _context.DisciplineRecords
            .Include(d => d.OffenceType)
            .Include(d => d.Student)
            .Where(d => childIds.Contains(d.StudentId))
            .OrderByDescending(d => d.RecordedAt)
            .Take(5)
            .ToListAsync();

        RecentDiscipline = recentRecords.Select(r => new DisciplineRecordDto
        {
            Date = r.RecordedAt,
            OffenceType = r.OffenceType?.Name ?? "Unknown",
            Points = r.Points,
            StudentName = $"{r.Student!.FirstName} {r.Student.LastName}"
        }).ToList();

        // Notifications
        var notifications = await _context.Notifications
            .Where(n => n.UserId == user.Id)
            .OrderByDescending(n => n.CreatedAt)
            .Take(10)
            .ToListAsync();

        Notifications = notifications.Select(n => new NotificationDto
        {
            Title = n.Title,
            Message = n.Message,
            CreatedAt = n.CreatedAt,
            IsRead = n.IsRead
        }).ToList();
    }

    public class ChildDto
    {
        public int Id { get; set; }
        public string StudentNumber { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int Grade { get; set; }
        public string? ClassName { get; set; }
    }

    public class DisciplineRecordDto
    {
        public DateTime Date { get; set; }
        public string OffenceType { get; set; } = string.Empty;
        public int Points { get; set; }
        public string StudentName { get; set; } = string.Empty;
    }

    public class NotificationDto
    {
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsRead { get; set; }
    }
}


