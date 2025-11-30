namespace SchoolManagementSystem.Models;

public class PlayerStat
{
    public int Id { get; set; }
    public int PlayerId { get; set; }
    public int FixtureId { get; set; }
    public string StatType { get; set; } = string.Empty; // Goals, Assists, Saves, etc.
    public int Value { get; set; }
    public string? Notes { get; set; }
    
    // Navigation properties
    public virtual SportsPlayer? Player { get; set; }
    public virtual Fixture? Fixture { get; set; }
}


