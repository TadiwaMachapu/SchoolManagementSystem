using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Data;

namespace SchoolManagementSystem.Pages.Parents;

[Authorize(Roles = "Parent")]
public class SportsModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public SportsModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<TeamDto> Teams { get; set; } = new();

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

        var players = await _context.SportsPlayers
            .Include(sp => sp.Team)
            .Include(sp => sp.Student)
            .Where(sp => children.Contains(sp.StudentId) && sp.Status == "Active")
            .ToListAsync();

        Teams = players.Select(p => new TeamDto
        {
            StudentName = $"{p.Student!.FirstName} {p.Student.LastName}",
            TeamName = p.Team?.Name ?? "Unknown",
            Sport = p.Team?.Sport ?? "Unknown",
            AgeGroup = p.Team?.AgeGroup ?? "Unknown",
            Position = p.Position,
            Status = p.Status
        }).ToList();
    }

    public class TeamDto
    {
        public string StudentName { get; set; } = string.Empty;
        public string TeamName { get; set; } = string.Empty;
        public string Sport { get; set; } = string.Empty;
        public string AgeGroup { get; set; } = string.Empty;
        public string? Position { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}


