namespace SchoolManagementSystem.Models;

public class BusAllocation
{
    public int Id { get; set; }
    public int BusId { get; set; }
    public int? StudentId { get; set; } // Nullable for staff allocations
    public string? StaffUserId { get; set; } // For teacher/coach allocations
    public int? FixtureId { get; set; } // Link to specific event/fixture
    public int? SportsDayEventId { get; set; } // Link to sports day
    public DateTime AllocationDate { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Approved, Declined
    public string? ParentConsentStatus { get; set; } // Pending, Approved, Declined (for parents)
    public DateTime? ParentConsentDate { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual TransportBus? Bus { get; set; }
    public virtual Student? Student { get; set; }
    public virtual ApplicationUser? Staff { get; set; }
    public virtual Fixture? Fixture { get; set; }
    public virtual SportsDayEvent? SportsDayEvent { get; set; }
}


