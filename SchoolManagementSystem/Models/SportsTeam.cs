namespace SchoolManagementSystem.Models;

public class SportsTeam
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // e.g., "U/11 Soccer A Team"
    public string Sport { get; set; } = string.Empty; // Soccer, Rugby, Cricket, etc.
    public string AgeGroup { get; set; } = string.Empty; // U/11, U/13, etc.
    public int? GradeLevel { get; set; }
    public string? CoachId { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public virtual ApplicationUser? Coach { get; set; }
    public virtual ICollection<SportsPlayer>? Players { get; set; }
    public virtual ICollection<Fixture>? Fixtures { get; set; }
    public virtual ICollection<TrainingSchedule>? TrainingSchedules { get; set; }
}


