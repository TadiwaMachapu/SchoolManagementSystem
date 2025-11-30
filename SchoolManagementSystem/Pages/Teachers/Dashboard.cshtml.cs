using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Pages.Teachers;

[Authorize(Roles = "Teacher,Admin")]
public class DashboardModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DashboardModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public int StudentCount { get; set; }
    public int ClassCount { get; set; }
    public int DisciplineCount { get; set; }
    public int UpcomingFixtures { get; set; }
    public List<DisciplineRecordDto> RecentDiscipline { get; set; } = new();
    public List<string> AttendanceLabels { get; set; } = new();
    public List<int> AttendancePresent { get; set; } = new();
    public List<int> AttendanceAbsent { get; set; } = new();

    public async Task OnGetAsync()
    {
        var userId = User.Identity?.Name;
        if (string.IsNullOrEmpty(userId)) return;

        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userId);
        if (user == null) return;

        // Get teacher's classes
        var teacherClasses = await _context.TeacherClasses
            .Where(tc => tc.TeacherId == user.Id)
            .Select(tc => tc.ClassId)
            .ToListAsync();

        if (User.IsInRole("Admin"))
        {
            // Admin sees all
            StudentCount = await _context.Students.CountAsync(s => s.IsActive);
            ClassCount = await _context.Classes.CountAsync();
        }
        else
        {
            // Teacher sees only their classes
            StudentCount = await _context.Students
                .CountAsync(s => s.IsActive && s.ClassId.HasValue && teacherClasses.Contains(s.ClassId.Value));
            ClassCount = teacherClasses.Count;
        }

        // Discipline count (this week)
        var weekStart = DateTime.UtcNow.AddDays(-(int)DateTime.UtcNow.DayOfWeek);
        var weekEnd = weekStart.AddDays(7);

        var studentIds = User.IsInRole("Admin")
            ? await _context.Students.Where(s => s.IsActive).Select(s => s.Id).ToListAsync()
            : await _context.Students
                .Where(s => s.IsActive && s.ClassId.HasValue && teacherClasses.Contains(s.ClassId.Value))
                .Select(s => s.Id)
                .ToListAsync();

        DisciplineCount = await _context.DisciplineRecords
            .CountAsync(d => studentIds.Contains(d.StudentId) && d.RecordedAt >= weekStart && d.RecordedAt < weekEnd);

        // Recent discipline records
        var recentRecords = await _context.DisciplineRecords
            .Include(d => d.Student)
            .Include(d => d.OffenceType)
            .Where(d => studentIds.Contains(d.StudentId))
            .OrderByDescending(d => d.RecordedAt)
            .Take(5)
            .ToListAsync();

        RecentDiscipline = recentRecords.Select(r => new DisciplineRecordDto
        {
            StudentName = $"{r.Student!.FirstName} {r.Student.LastName}",
            OffenceType = r.OffenceType?.Name ?? "Unknown",
            Points = r.Points,
            RecordedAt = r.RecordedAt
        }).ToList();

        // Upcoming fixtures
        UpcomingFixtures = await _context.Fixtures
            .CountAsync(f => f.MatchDate >= DateTime.UtcNow && f.Status == "Scheduled");

        // Attendance data for chart (last 7 days)
        for (int i = 6; i >= 0; i--)
        {
            var date = DateTime.UtcNow.AddDays(-i);
            AttendanceLabels.Add(date.ToString("MMM dd"));

            var presentCount = await _context.Attendances
                .CountAsync(a => studentIds.Contains(a.StudentId) && 
                                a.Date.Date == date.Date && 
                                a.Status == "Present");

            var absentCount = await _context.Attendances
                .CountAsync(a => studentIds.Contains(a.StudentId) && 
                                a.Date.Date == date.Date && 
                                a.Status == "Absent");

            AttendancePresent.Add(presentCount);
            AttendanceAbsent.Add(absentCount);
        }
    }

    public class DisciplineRecordDto
    {
        public string StudentName { get; set; } = string.Empty;
        public string OffenceType { get; set; } = string.Empty;
        public int Points { get; set; }
        public DateTime RecordedAt { get; set; }
    }
}


