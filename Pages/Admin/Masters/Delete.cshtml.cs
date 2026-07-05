using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RelaxMassage.Data;
using RelaxMassage.Models;

namespace RelaxMassage.Pages.Admin.Masters;

[Authorize(Roles = "Admin")]
public class DeleteModel : PageModel
{
    private readonly AppDbContext _db;

    public DeleteModel(AppDbContext db) => _db = db;

    public Master? Master { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Master = await _db.Masters.FindAsync(id);
        if (Master == null) return NotFound();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var master = await _db.Masters.FindAsync(id);
        if (master == null) return NotFound();

        var services = await _db.MasterServices.Where(ms => ms.MasterId == id).ToListAsync();
        _db.MasterServices.RemoveRange(services);

        _db.Masters.Remove(master);
        await _db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
