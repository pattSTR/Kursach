using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RelaxMassage.Data;
using RelaxMassage.Models;

namespace RelaxMassage.Pages.Admin.Clients;

[Authorize(Roles = "Admin")]
public class DeleteModel : PageModel
{
    private readonly AppDbContext _db;

    public DeleteModel(AppDbContext db) => _db = db;

    public Models.Client? Client { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Client = await _db.Clients.FindAsync(id);
        if (Client == null) return NotFound();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var client = await _db.Clients.FindAsync(id);
        if (client == null) return NotFound();

        _db.Clients.Remove(client);
        await _db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
