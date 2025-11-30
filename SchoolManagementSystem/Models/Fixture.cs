namespace SchoolManagementSystem.Models;

public class Fixture
{
    public int Id { get; set; }
    public int TeamId { get; set; }
    public string OpponentSchool { get; set; } = string.Empty;
    public string Venue { get; set; } = string.Empty;
    public DateTime MatchDate { get; set; }
    public TimeSpan MatchTime { get; set; }
    public string? HomeScore { get; set; }
    public string? AwayScore { get; set; }
    public string Status { get; set; } = "Scheduled"; // Scheduled, Completed, Cancelled, Postponed
    public string? MatchReport { get; set; }
    public string? MatchReportPhoto { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual SportsTeam? Team { get; set; }
    public virtual ICollection<FixtureAttendance>? FixtureAttendances { get; set; }
    public virtual ICollection<PlayerStat>? PlayerStats { get; set; }
    public virtual ICollection<BusAllocation>? BusAllocations { get; set; }
}


