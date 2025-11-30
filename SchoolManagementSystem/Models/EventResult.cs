namespace SchoolManagementSystem.Models;

public class EventResult
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public int StudentId { get; set; }
    public int Position { get; set; } // 1st, 2nd, 3rd, etc.
    public string? Time { get; set; } // For track events
    public decimal? Distance { get; set; } // For field events
    public int Points { get; set; } // Points awarded
    public string? House { get; set; } // For inter-house points
    
    // Navigation properties
    public virtual SportsDayEvent? Event { get; set; }
    public virtual Student? Student { get; set; }
}


