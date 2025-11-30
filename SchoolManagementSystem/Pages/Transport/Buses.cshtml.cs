using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Data;

namespace SchoolManagementSystem.Pages.Transport;

[Authorize(Roles = "Admin,Teacher")]
public class BusesModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public BusesModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<BusDto> Buses { get; set; } = new();

    public async Task OnGetAsync()
    {
        var buses = await _context.TransportBuses
            .Where(b => b.IsActive)
            .OrderBy(b => b.BusNumber)
            .ToListAsync();

        Buses = buses.Select(b => new BusDto
        {
            Id = b.Id,
            BusNumber = b.BusNumber,
            BusName = b.BusName ?? "N/A",
            DriverName = b.DriverName,
            Capacity = b.Capacity,
            AllocatedCount = _context.BusAllocations.Count(ba => ba.BusId == b.Id && ba.Status == "Approved")
        }).ToList();
    }

    public class BusDto
    {
        public int Id { get; set; }
        public string BusNumber { get; set; } = string.Empty;
        public string BusName { get; set; } = string.Empty;
        public string? DriverName { get; set; }
        public int Capacity { get; set; }
        public int AllocatedCount { get; set; }
    }
}


