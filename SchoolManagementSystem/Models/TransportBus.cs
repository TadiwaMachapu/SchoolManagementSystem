namespace SchoolManagementSystem.Models;

public class TransportBus
{
    public int Id { get; set; }
    public string BusNumber { get; set; } = string.Empty;
    public string? BusName { get; set; }
    public string? RouteName { get; set; }
    public string? DriverName { get; set; }
    public string? DriverPhone { get; set; }
    public int Capacity { get; set; }
    public string? Stops { get; set; }
    public string? VehicleRegistration { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual ICollection<BusAllocation>? BusAllocations { get; set; }
}


