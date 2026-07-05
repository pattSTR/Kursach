using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RelaxMassage.Data;
using RelaxMassage.Models;

namespace RelaxMassage.Pages.Services;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public IndexModel(AppDbContext db) => _db = db;

    public List<Service> Services { get; set; } = new();
    public List<Category> Categories { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? CategoryId { get; set; }

    public async Task OnGetAsync()
    {
        Categories = await _db.Categories.ToListAsync();
        var query = _db.Services.Include(s => s.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(Search))
            query = query.Where(s => s.Name.Contains(Search) || s.Description.Contains(Search));

        if (CategoryId.HasValue)
            query = query.Where(s => s.CategoryId == CategoryId.Value);

        Services = await query.OrderBy(s => s.Name).ToListAsync();
    }
}
