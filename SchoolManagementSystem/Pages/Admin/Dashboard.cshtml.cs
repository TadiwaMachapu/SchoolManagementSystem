using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Data;

namespace SchoolManagementSystem.Pages.Admin;

[Authorize(Roles = "Admin")]
public class DashboardModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DashboardModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public int TotalStudents { get; set; }
    public int TotalClasses { get; set; }
    public int DisciplineThisMonth { get; set; }
    public int ActiveTeams { get; set; }
    public List<string> OffenceLabels { get; set; } = new();
    public List<int> OffenceCounts { get; set; } = new();
    public List<string> TrendLabels { get; set; } = new();
    public List<int> TrendCounts { get; set; } = new();
    public List<string> GradeLabels { get; set; } = new();
    public List<int> GradeCounts { get; set; } = new();
    public List<string> SportLabels { get; set; } = new();
    public List<int> SportCounts { get; set; } = new();

    public async Task OnGetAsync()
    {
        TotalStudents = await _context.Students.CountAsync(s => s.IsActive);
        TotalClasses = await _context.Classes.CountAsync();
        
        var monthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
        DisciplineThisMonth = await _context.DisciplineRecords
            .CountAsync(d => d.RecordedAt >= monthStart);
        
        ActiveTeams = await _context.SportsTeams.CountAsync(t => t.IsActive);

        // Discipline by offence type
        var offenceStats = await _context.DisciplineRecords
            .Include(d => d.OffenceType)
            .Where(d => d.RecordedAt >= monthStart)
            .GroupBy(d => d.OffenceType!.Name)
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(6)
            .ToListAsync();

        OffenceLabels = offenceStats.Select(x => x.Name).ToList();
        OffenceCounts = offenceStats.Select(x => x.Count).ToList();

        // Discipline trends (last 30 days)
        for (int i = 29; i >= 0; i--)
        {
            var date = DateTime.UtcNow.AddDays(-i);
            TrendLabels.Add(date.ToString("MMM dd"));
            
            var count = await _context.DisciplineRecords
                .CountAsync(d => d.RecordedAt.Date == date.Date);
            TrendCounts.Add(count);
        }

        // Students by grade
        var gradeStats = await _context.Students
            .Where(s => s.IsActive)
            .GroupBy(s => s.Grade)
            .Select(g => new { Grade = g.Key, Count = g.Count() })
            .OrderBy(x => x.Grade)
            .ToListAsync();

        GradeLabels = gradeStats.Select(x => $"Grade {x.Grade}").ToList();
        GradeCounts = gradeStats.Select(x => x.Count).ToList();

        // Sports participation
        var sportStats = await _context.SportsPlayers
            .Include(sp => sp.Team)
            .Where(sp => sp.Status == "Active")
            .GroupBy(sp => sp.Team!.Sport)
            .Select(g => new { Sport = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(5)
            .ToListAsync();

        SportLabels = sportStats.Select(x => x.Sport).ToList();
        SportCounts = sportStats.Select(x => x.Count).ToList();
    }
}


