namespace SchoolManagementSystem.Models;

public class Student
{
    public int Id { get; set; }
    public string StudentNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string? ProfilePhoto { get; set; }
    public string Gender { get; set; } = string.Empty;
    public int Grade { get; set; }
    public int? ClassId { get; set; }
    public string? MedicalNotes { get; set; }
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactPhone { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    
    // Foreign keys
    public string? ParentId { get; set; }
    
    // Navigation properties
    public virtual Class? Class { get; set; }
    public virtual ApplicationUser? Parent { get; set; }
    public virtual ICollection<DisciplineRecord>? DisciplineRecords { get; set; }
    public virtual ICollection<Attendance>? Attendances { get; set; }
    public virtual ICollection<Mark>? Marks { get; set; }
    public virtual ICollection<SportsPlayer>? SportsPlayers { get; set; }
    public virtual ICollection<BusAllocation>? BusAllocations { get; set; }
}


