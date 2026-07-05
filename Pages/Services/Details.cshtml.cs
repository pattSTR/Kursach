using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RelaxMassage.Data;
using RelaxMassage.Models;

namespace RelaxMassage.Pages.Services;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _db;
    public DetailsModel(AppDbContext db) => _db = db;

    [BindProperty(SupportsGet = true, Name = "id")]
    public int ServiceId { get; set; }

    public Service? Service { get; set; }
    public List<Master> Masters { get; set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        Service = await _db.Services.Include(s => s.Category)
            .FirstOrDefaultAsync(s => s.Id == ServiceId);
        if (Service == null) return NotFound();

        Masters = await _db.MasterServices
            .Where(ms => ms.ServiceId == ServiceId)
            .Select(ms => ms.Master!)
            .ToListAsync();

        return Page();
    }
}
