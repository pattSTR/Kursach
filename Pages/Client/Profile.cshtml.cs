using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RelaxMassage.Data;
using RelaxMassage.Models;

namespace RelaxMassage.Pages.Client;

[Authorize]
public class ProfileModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private static readonly TimeZoneInfo MskZone = TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time");

    public ProfileModel(AppDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public ApplicationUser CurrentUser { get; set; } = default!;
    public List<Appointment> UpcomingAppointments { get; set; } = new();
    public List<Appointment> PastAppointments { get; set; } = new();
    public List<Review> Reviews { get; set; } = new();
    private HashSet<(int ServiceId, int MasterId)> ReviewedPairs { get; set; } = new();

    public bool HasReviewed(int serviceId, int masterId) => ReviewedPairs.Contains((serviceId, masterId));

    [BindProperty]
    public string? EditFirstName { get; set; }
    [BindProperty]
    public string? EditLastName { get; set; }
    [BindProperty]
    public string? EditPhone { get; set; }

    public string? StatusMessage { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToPage("/Account/Login");

        CurrentUser = user;
        EditFirstName = user.FirstName;
        EditLastName = user.LastName;
        EditPhone = user.PhoneNumber;

        var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, MskZone);

        UpcomingAppointments = await _db.Appointments
            .Where(a => a.ClientId == user.Id && a.AppointmentDate >= now.Date && a.Status != AppointmentStatus.Cancelled)
            .Include(a => a.Service)
            .Include(a => a.Master)
            .OrderBy(a => a.AppointmentDate)
            .ThenBy(a => a.AppointmentTime)
            .ToListAsync();

        PastAppointments = await _db.Appointments
            .Where(a => a.ClientId == user.Id && (a.AppointmentDate < now.Date || a.Status == AppointmentStatus.Completed || a.Status == AppointmentStatus.Cancelled))
            .Include(a => a.Service)
            .Include(a => a.Master)
            .OrderByDescending(a => a.AppointmentDate)
            .ToListAsync();

        Reviews = await _db.Reviews
            .Where(r => r.ClientId == user.Id)
            .Include(r => r.Master)
            .Include(r => r.Service)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        ReviewedPairs = Reviews.Select(r => (r.ServiceId!.Value, r.MasterId!.Value)).ToHashSet();

        return Page();
    }

    public async Task<IActionResult> OnPostEditProfileAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToPage("/Account/Login");

        if (!string.IsNullOrWhiteSpace(EditPhone))
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(EditPhone.Trim(), @"^\+375\d{9}$"))
            {
                StatusMessage = "Ошибка: номер должен быть в формате +375XXXXXXXXX (12 цифр).";
                CurrentUser = user;
                EditFirstName = user.FirstName;
                EditLastName = user.LastName;
                EditPhone = user.PhoneNumber;
                return Page();
            }
        }

        user.FirstName = EditFirstName ?? user.FirstName;
        user.LastName = EditLastName ?? user.LastName;
        user.PhoneNumber = EditPhone;

        var result = await _userManager.UpdateAsync(user);
        if (result.Succeeded)
            StatusMessage = "Профиль обновлён.";
        else
            StatusMessage = "Ошибка при обновлении профиля.";

        CurrentUser = user;
        EditFirstName = user.FirstName;
        EditLastName = user.LastName;
        EditPhone = user.PhoneNumber;

        var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, MskZone);
        UpcomingAppointments = await _db.Appointments
            .Where(a => a.ClientId == user.Id && a.AppointmentDate >= now.Date && a.Status != AppointmentStatus.Cancelled)
            .Include(a => a.Service)
            .Include(a => a.Master)
            .OrderBy(a => a.AppointmentDate)
            .ThenBy(a => a.AppointmentTime)
            .ToListAsync();

        PastAppointments = await _db.Appointments
            .Where(a => a.ClientId == user.Id && (a.AppointmentDate < now.Date || a.Status == AppointmentStatus.Completed || a.Status == AppointmentStatus.Cancelled))
            .Include(a => a.Service)
            .Include(a => a.Master)
            .OrderByDescending(a => a.AppointmentDate)
            .ToListAsync();

        Reviews = await _db.Reviews
            .Where(r => r.ClientId == user.Id)
            .Include(r => r.Master)
            .Include(r => r.Service)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        ReviewedPairs = Reviews.Select(r => (r.ServiceId!.Value, r.MasterId!.Value)).ToHashSet();

        return Page();
    }

    public async Task<IActionResult> OnPostCancelAppointmentAsync(int appointmentId)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToPage("/Account/Login");

        var appointment = await _db.Appointments
            .FirstOrDefaultAsync(a => a.Id == appointmentId && a.ClientId == user.Id);

        if (appointment != null && appointment.Status == AppointmentStatus.New)
        {
            appointment.Status = AppointmentStatus.Cancelled;
            await _db.SaveChangesAsync();
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteReviewAsync(int reviewId)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToPage("/Account/Login");

        var review = await _db.Reviews
            .FirstOrDefaultAsync(r => r.Id == reviewId && r.ClientId == user.Id);

        if (review != null)
        {
            _db.Reviews.Remove(review);
            await _db.SaveChangesAsync();
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostAddReviewAsync(int serviceId, int masterId, int rating, string? comment)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToPage("/Account/Login");

        if (rating < 1 || rating > 5) rating = 5;

        var alreadyExists = await _db.Reviews
            .AnyAsync(r => r.ClientId == user.Id && r.ServiceId == serviceId && r.MasterId == masterId);

        if (!alreadyExists)
        {
            var review = new Review
            {
                ClientId = user.Id,
                ServiceId = serviceId,
                MasterId = masterId,
                Rating = rating,
                Comment = comment ?? string.Empty,
                CreatedAt = DateTime.UtcNow,
                IsApproved = true
            };
            _db.Reviews.Add(review);
            await _db.SaveChangesAsync();
        }

        return RedirectToPage();
    }
}
