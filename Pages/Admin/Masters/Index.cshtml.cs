using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RelaxMassage.Data;
using RelaxMassage.Models;

namespace RelaxMassage.Pages.Admin.Masters;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db) => _db = db;

    public List<Master> Masters { get; set; } = new();

    public async Task OnGetAsync()
    {
        Masters = await _db.Masters
            .Include(m => m.MasterServices).ThenInclude(ms => ms.Service)
            .OrderBy(m => m.FullName)
            .ToListAsync();
    }
}
