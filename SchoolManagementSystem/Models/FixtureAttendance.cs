namespace SchoolManagementSystem.Models;

public class FixtureAttendance
{
    public int Id { get; set; }
    public int FixtureId { get; set; }
    public int PlayerId { get; set; }
    public string Status { get; set; } = "Present"; // Present, Absent, Late
    public string? Notes { get; set; }
    
    // Navigation properties
    public virtual Fixture? Fixture { get; set; }
    public virtual SportsPlayer? Player { get; set; }
}


