namespace SchoolManagementSystem.Models;

public class HeatList
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public int HeatNumber { get; set; }
    public int StudentId { get; set; }
    public int LaneNumber { get; set; }
    public string? House { get; set; } // House name for inter-house events
    
    // Navigation properties
    public virtual SportsDayEvent? Event { get; set; }
    public virtual Student? Student { get; set; }
}


