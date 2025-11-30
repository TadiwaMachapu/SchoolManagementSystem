namespace SchoolManagementSystem.Models;

public class Attendance
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int? ClassId { get; set; }
    public DateTime Date { get; set; }
    public string Status { get; set; } = "Present"; // Present, Absent, Late, Excused
    public string? Notes { get; set; }
    public string RecordedByUserId { get; set; } = string.Empty;
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual Student? Student { get; set; }
    public virtual Class? Class { get; set; }
    public virtual ApplicationUser? RecordedBy { get; set; }
}


