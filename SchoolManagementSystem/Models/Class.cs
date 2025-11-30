namespace SchoolManagementSystem.Models;

public class Class
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // e.g., "Grade 4B"
    public int Grade { get; set; }
    public string? Description { get; set; }
    public int AcademicYear { get; set; } = DateTime.Now.Year;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual ICollection<Student>? Students { get; set; }
    public virtual ICollection<TeacherClass>? TeacherClasses { get; set; }
}


