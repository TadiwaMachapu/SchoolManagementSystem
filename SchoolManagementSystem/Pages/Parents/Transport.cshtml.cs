using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Data;

namespace SchoolManagementSystem.Pages.Parents;

[Authorize(Roles = "Parent")]
public class TransportModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public TransportModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<AllocationDto> Allocations { get; set; } = new();

    public async Task OnGetAsync()
    {
        await LoadAllocationsAsync();
    }

    public async Task<IActionResult> OnPostAsync(int allocationId, string status)
    {
        var userId = User.Identity?.Name;
        if (string.IsNullOrEmpty(userId)) return RedirectToPage("/Identity/Account/Login");

        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userId);
        if (user == null) return RedirectToPage("/Identity/Account/Login");

        var child = await _context.Students.FirstOrDefaultAsync(s => s.ParentId == user.Id && s.IsActive);
        if (child == null) return Forbid();

        var children = await _context.Students
            .Where(s => s.ParentId == user.Id && s.IsActive)
            .Select(s => s.Id)
            .ToListAsync();

        var allocation = await _context.BusAllocations
            .FirstOrDefaultAsync(ba => ba.Id == allocationId && ba.StudentId != null && children.Contains(ba.StudentId.Value));

        if (allocation != null)
        {
            allocation.ParentConsentStatus = status;
            allocation.ParentConsentDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        return RedirectToPage();
    }

    private async Task LoadAllocationsAsync()
    {
        var userId = User.Identity?.Name;
        if (string.IsNullOrEmpty(userId)) return;

        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userId);
        if (user == null) return;

        var children = await _context.Students
            .Where(s => s.ParentId == user.Id && s.IsActive)
            .Select(s => s.Id)
            .ToListAsync();
        
        if (!children.Any()) return;

        var allocations = await _context.BusAllocations
            .Include(ba => ba.Bus)
            .Include(ba => ba.Fixture)
            .Include(ba => ba.Student)
            .Where(ba => ba.StudentId != null && children.Contains(ba.StudentId.Value))
            .OrderByDescending(ba => ba.AllocationDate)
            .ToListAsync();

        Allocations = allocations.Select(a => new AllocationDto
        {
            Id = a.Id,
            StudentName = a.Student != null ? $"{a.Student.FirstName} {a.Student.LastName}" : "Unknown",
            BusNumber = a.Bus?.BusNumber ?? "Unknown",
            EventName = a.Fixture != null ? $"Match: {a.Fixture.OpponentSchool}" : "General Transport",
            Date = a.AllocationDate,
            ConsentStatus = a.ParentConsentStatus ?? "Pending"
        }).ToList();
    }

    public class AllocationDto
    {
        public int Id { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string BusNumber { get; set; } = string.Empty;
        public string EventName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string ConsentStatus { get; set; } = string.Empty;
    }
}


