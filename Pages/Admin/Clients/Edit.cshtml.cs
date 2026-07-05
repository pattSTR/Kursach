using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RelaxMassage.Data;
using RelaxMassage.Models;

namespace RelaxMassage.Pages.Admin.Clients;

[Authorize(Roles = "Admin")]
public class EditModel : PageModel
{
    private readonly AppDbContext _db;

    public EditModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Models.Client Client { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var client = await _db.Clients.FindAsync(id);
        if (client == null) return NotFound();
        Client = client;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var client = await _db.Clients.FindAsync(Client.Id);
        if (client == null) return NotFound();

        client.FirstName = Client.FirstName;
        client.LastName = Client.LastName;
        client.Phone = Client.Phone;
        client.Email = Client.Email;

        await _db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
