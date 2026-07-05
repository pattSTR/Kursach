using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RelaxMassage.Data;
using RelaxMassage.Models;

namespace RelaxMassage.Pages.Client;

[Authorize]
public class AppointmentsModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private static readonly TimeZoneInfo MskZone = TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time");

    public AppointmentsModel(AppDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public List<Appointment> UpcomingAppointments { get; set; } = new();
    public List<Appointment> PastAppointments { get; set; } = new();

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return;

        var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, MskZone);

        var allAppointments = await _db.Appointments
            .Where(a => a.ClientId == user.Id)
            .Include(a => a.Service)
            .Include(a => a.Master)
            .OrderBy(a => a.AppointmentDate)
            .ToListAsync();

        UpcomingAppointments = allAppointments
            .Where(a => a.AppointmentDate >= now.Date && a.Status != AppointmentStatus.Cancelled)
            .ToList();

        PastAppointments = allAppointments
            .Where(a => a.AppointmentDate < now.Date || a.Status == AppointmentStatus.Completed)
            .OrderByDescending(a => a.AppointmentDate)
            .ToList();
    }

    public async Task<IActionResult> OnPostCancelAsync(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        var appointment = await _db.Appointments.FindAsync(id);

        if (appointment == null || appointment.ClientId != user?.Id)
            return NotFound();

        var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, MskZone);
        if (appointment.AppointmentDate.Add(appointment.AppointmentTime) <= now.AddHours(2))
        {
            StatusMessage = "Ошибка: отмена возможна не позднее чем за 2 часа до записи";
            return RedirectToPage();
        }

        appointment.Status = AppointmentStatus.Cancelled;
        await _db.SaveChangesAsync();
        StatusMessage = "Запись отменена";
        return RedirectToPage();
    }
}
