namespace SchoolManagementSystem.Models;

public class TrainingSchedule
{
    public int Id { get; set; }
    public int TeamId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public string Venue { get; set; } = string.Empty;
    public string? Notes { get; set; }
    
    // Navigation properties
    public virtual SportsTeam? Team { get; set; }
}


