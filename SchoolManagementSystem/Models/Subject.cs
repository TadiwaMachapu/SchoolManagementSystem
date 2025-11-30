namespace SchoolManagementSystem.Models;

public class Subject
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // e.g., "Mathematics", "English"
    public string Code { get; set; } = string.Empty; // e.g., "MATH", "ENG"
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public virtual ICollection<Mark>? Marks { get; set; }
}


