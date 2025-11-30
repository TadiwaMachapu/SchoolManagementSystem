using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Data;

namespace SchoolManagementSystem.Pages.Sports;

[Authorize]
public class FixturesModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public FixturesModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<FixtureDto> Fixtures { get; set; } = new();

    public async Task OnGetAsync()
    {
        var fixtures = await _context.Fixtures
            .Include(f => f.Team)
            .OrderBy(f => f.MatchDate)
            .ThenBy(f => f.MatchTime)
            .ToListAsync();

        Fixtures = fixtures.Select(f => new FixtureDto
        {
            Id = f.Id,
            TeamName = f.Team?.Name ?? "Unknown",
            OpponentSchool = f.OpponentSchool,
            Venue = f.Venue,
            MatchDate = f.MatchDate,
            MatchTime = f.MatchTime,
            Status = f.Status
        }).ToList();
    }

    public class FixtureDto
    {
        public int Id { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string OpponentSchool { get; set; } = string.Empty;
        public string Venue { get; set; } = string.Empty;
        public DateTime MatchDate { get; set; }
        public TimeSpan MatchTime { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}


