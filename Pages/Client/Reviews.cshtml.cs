using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RelaxMassage.Data;
using RelaxMassage.Models;

namespace RelaxMassage.Pages.Client;

[Authorize]
public class ReviewsModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public ReviewsModel(AppDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public List<Review> Reviews { get; set; } = new();
    public List<Appointment> CompletedAppointments { get; set; } = new();

    [BindProperty]
    public int? ServiceId { get; set; }
    [BindProperty]
    public int? MasterId { get; set; }
    [BindProperty]
    public int Rating { get; set; } = 5;
    [BindProperty]
    [Required(ErrorMessage = "Напишите комментарий")]
    [StringLength(1000, MinimumLength = 5, ErrorMessage = "Комментарий должен содержать от 5 до 1000 символов")]
    public string Comment { get; set; } = string.Empty;

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return;

        Reviews = await _db.Reviews
            .Where(r => r.ClientId == user.Id)
            .Include(r => r.Service)
            .Include(r => r.Master)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        CompletedAppointments = await _db.Appointments
            .Where(a => a.ClientId == user.Id && a.Status == AppointmentStatus.Completed)
            .Include(a => a.Service)
            .Include(a => a.Master)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        if (string.IsNullOrWhiteSpace(Comment) || Comment.Trim().Length < 5)
        {
            ModelState.AddModelError(nameof(Comment), "Комментарий должен содержать от 5 до 1000 символов");
            Reviews = await _db.Reviews
                .Where(r => r.ClientId == user.Id)
                .Include(r => r.Service)
                .Include(r => r.Master)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
            CompletedAppointments = await _db.Appointments
                .Where(a => a.ClientId == user.Id && a.Status == AppointmentStatus.Completed)
                .Include(a => a.Service)
                .Include(a => a.Master)
                .ToListAsync();
            return Page();
        }

        var review = new Review
        {
            ClientId = user.Id,
            ServiceId = ServiceId,
            MasterId = MasterId,
            Rating = Math.Clamp(Rating, 1, 5),
            Comment = Comment.Trim(),
            CreatedAt = DateTime.UtcNow,
            IsApproved = false
        };

        _db.Reviews.Add(review);
        await _db.SaveChangesAsync();
        StatusMessage = "Отзыв отправлен на модерацию";
        return RedirectToPage();
    }
}
