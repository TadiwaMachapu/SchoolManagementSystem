using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Data;

namespace SchoolManagementSystem.Pages.Sports;

[Authorize]
public class TeamsModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public TeamsModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<TeamDto> Teams { get; set; } = new();

    public async Task OnGetAsync()
    {
        var teams = await _context.SportsTeams
            .Include(t => t.Coach)
            .Where(t => t.IsActive)
            .OrderBy(t => t.Sport)
            .ThenBy(t => t.Name)
            .ToListAsync();

        Teams = teams.Select(t => new TeamDto
        {
            Id = t.Id,
            Name = t.Name,
            Sport = t.Sport,
            AgeGroup = t.AgeGroup,
            CoachName = t.Coach != null ? $"{t.Coach.FirstName} {t.Coach.LastName}" : null,
            PlayerCount = _context.SportsPlayers.Count(sp => sp.TeamId == t.Id && sp.Status == "Active")
        }).ToList();
    }

    public class TeamDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Sport { get; set; } = string.Empty;
        public string AgeGroup { get; set; } = string.Empty;
        public string? CoachName { get; set; }
        public int PlayerCount { get; set; }
    }
}


