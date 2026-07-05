using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RelaxMassage.Data;
using RelaxMassage.Models;

namespace RelaxMassage.Pages.Masters;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _db;
    public DetailsModel(AppDbContext db) => _db = db;

    [BindProperty(SupportsGet = true, Name = "id")]
    public int MasterId { get; set; }

    public Master? Master { get; set; }
    public List<MasterSchedule> Schedules { get; set; } = new();
    public List<Service> Services { get; set; } = new();
    public List<Review> Reviews { get; set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        Master = await _db.Masters.FindAsync(MasterId);
        if (Master == null) return NotFound();

        Schedules = await _db.MasterSchedules
            .Where(s => s.MasterId == MasterId)
            .OrderBy(s => s.DayOfWeek)
            .ToListAsync();

        Services = await _db.MasterServices
            .Where(ms => ms.MasterId == MasterId)
            .Select(ms => ms.Service!)
            .ToListAsync();

        Reviews = await _db.Reviews
            .Where(r => r.MasterId == MasterId && r.IsApproved)
            .Include(r => r.Client)
            .OrderByDescending(r => r.CreatedAt)
            .Take(10)
            .ToListAsync();

        return Page();
    }
}
