using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RelaxMassage.Data;
using RelaxMassage.Models;

namespace RelaxMassage.Pages.Admin.Settings;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db) => _db = db;

    [BindProperty]
    public SalonSettings Settings { get; set; } = new();

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task OnGetAsync()
    {
        Settings = await _db.SalonSettings.FirstOrDefaultAsync() ?? new SalonSettings();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var existing = await _db.SalonSettings.FirstOrDefaultAsync();
        if (existing != null)
        {
            existing.SalonName = Settings.SalonName;
            existing.Address = Settings.Address;
            existing.Phone = Settings.Phone;
            existing.Email = Settings.Email;
            existing.Description = Settings.Description;
            existing.SlotBlockMinutes = Settings.SlotBlockMinutes;
            existing.CancelBeforeHours = Settings.CancelBeforeHours;
        }
        else
        {
            _db.SalonSettings.Add(Settings);
        }

        await _db.SaveChangesAsync();
        StatusMessage = "Настройки сохранены";
        return RedirectToPage();
    }
}
