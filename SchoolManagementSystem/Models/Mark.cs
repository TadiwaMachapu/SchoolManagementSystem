namespace SchoolManagementSystem.Models;

public class Mark
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int SubjectId { get; set; }
    public string AssessmentType { get; set; } = string.Empty; // Classwork, Homework, Test, Exam
    public decimal Score { get; set; }
    public decimal MaxScore { get; set; } = 100;
    public decimal Percentage => MaxScore > 0 ? (Score / MaxScore) * 100 : 0;
    public DateTime AssessmentDate { get; set; }
    public string? Comments { get; set; }
    public string RecordedByUserId { get; set; } = string.Empty;
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual Student? Student { get; set; }
    public virtual Subject? Subject { get; set; }
    public virtual ApplicationUser? RecordedBy { get; set; }
}


