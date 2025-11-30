namespace SchoolManagementSystem.Models;

public class OffenceType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // e.g., "Late to class", "Disruptive behavior"
    public int Points { get; set; } // Default points for this offence
    public string? Description { get; set; }
    public string Severity { get; set; } = "Medium"; // Low, Medium, High, Critical
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public virtual ICollection<DisciplineRecord>? DisciplineRecords { get; set; }
}


