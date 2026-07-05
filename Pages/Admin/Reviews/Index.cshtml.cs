using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RelaxMassage.Data;
using RelaxMassage.Models;

namespace RelaxMassage.Pages.Admin.Reviews;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db) => _db = db;

    public List<Review> Reviews { get; set; } = new();

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task OnGetAsync()
    {
        Reviews = await _db.Reviews
            .Include(r => r.Client)
            .Include(r => r.Service)
            .Include(r => r.Master)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostToggleApprovalAsync(int id)
    {
        var review = await _db.Reviews.FindAsync(id);
        if (review == null) return NotFound();

        review.IsApproved = !review.IsApproved;
        await _db.SaveChangesAsync();
        StatusMessage = review.IsApproved ? "Отзыв одобрен" : "Отзыв скрыт";
        return RedirectToPage();
    }
}
