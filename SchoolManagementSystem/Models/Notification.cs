namespace SchoolManagementSystem.Models;

public class Notification
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Type { get; set; } = "Info"; // Info, Warning, Success, Error
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? RelatedEntityType { get; set; } // Discipline, Fixture, etc.
    public int? RelatedEntityId { get; set; }
    
    // Navigation properties
    public virtual ApplicationUser? User { get; set; }
}


