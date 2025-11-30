namespace SchoolManagementSystem.Models;

public class DisciplineRecord
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int OffenceTypeId { get; set; }
    public string RecordedByUserId { get; set; } = string.Empty; // Teacher/Admin who recorded
    public int Points { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? EvidencePhoto { get; set; } // Path to uploaded image
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
    public DateTime? IncidentDate { get; set; }
    public string Status { get; set; } = "Active"; // Active, Resolved, Escalated
    
    // Navigation properties
    public virtual Student? Student { get; set; }
    public virtual OffenceType? OffenceType { get; set; }
    public virtual ApplicationUser? RecordedBy { get; set; }
}


