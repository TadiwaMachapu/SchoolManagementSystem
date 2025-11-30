namespace SchoolManagementSystem.Models;

public class SportsPlayer
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int TeamId { get; set; }
    public string Position { get; set; } = string.Empty; // Optional
    public string Status { get; set; } = "Active"; // Active, Injured, Suspended
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual Student? Student { get; set; }
    public virtual SportsTeam? Team { get; set; }
    public virtual ICollection<PlayerStat>? PlayerStats { get; set; }
    public virtual ICollection<FixtureAttendance>? FixtureAttendances { get; set; }
}


