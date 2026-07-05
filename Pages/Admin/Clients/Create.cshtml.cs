using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RelaxMassage.Data;
using RelaxMassage.Models;

namespace RelaxMassage.Pages.Admin.Clients;

[Authorize(Roles = "Admin")]
public class CreateModel : PageModel
{
    private readonly AppDbContext _db;

    public CreateModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Models.Client Client { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        Client.CreatedAt = DateTime.UtcNow;
        _db.Clients.Add(Client);
        await _db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
