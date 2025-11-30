namespace SchoolManagementSystem.Models;

public class TeacherClass
{
    public int Id { get; set; }
    public string TeacherId { get; set; } = string.Empty;
    public int ClassId { get; set; }
    public string? Subject { get; set; } // Optional: if teacher teaches specific subject
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual ApplicationUser? Teacher { get; set; }
    public virtual Class? Class { get; set; }
}


