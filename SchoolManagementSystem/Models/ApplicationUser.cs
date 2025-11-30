using Microsoft.AspNetCore.Identity;

namespace SchoolManagementSystem.Models;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? ProfilePhoto { get; set; }
    public string? Address { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual ICollection<Student>? Students { get; set; } // For parents
    public virtual ICollection<TeacherClass>? TeacherClasses { get; set; } // For teachers
    public virtual ICollection<SportsTeam>? CoachedTeams { get; set; } // For coaches
}


