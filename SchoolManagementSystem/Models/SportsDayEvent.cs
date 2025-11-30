namespace SchoolManagementSystem.Models;

public class SportsDayEvent
{
    public int Id { get; set; }
    public string EventName { get; set; } = string.Empty; // e.g., "100m Sprint"
    public string EventType { get; set; } = string.Empty; // Track, Field, Relay
    public string AgeGroup { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public DateTime EventDate { get; set; }
    public string Status { get; set; } = "Scheduled"; // Scheduled, Completed
    
    // Navigation properties
    public virtual ICollection<HeatList>? HeatLists { get; set; }
    public virtual ICollection<EventResult>? EventResults { get; set; }
}


