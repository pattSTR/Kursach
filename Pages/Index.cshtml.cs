using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RelaxMassage.Data;
using RelaxMassage.Models;

namespace RelaxMassage.Pages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public List<Service> PopularServices { get; set; } = new();
    public SalonSettings Settings { get; set; } = new();

    public IndexModel(AppDbContext db) => _db = db;

    public async Task OnGetAsync()
    {
        PopularServices = await _db.Services
            .Include(s => s.Category)
            .Take(4)
            .ToListAsync();
        Settings = await _db.SalonSettings.FirstOrDefaultAsync() ?? new SalonSettings();
    }
}
