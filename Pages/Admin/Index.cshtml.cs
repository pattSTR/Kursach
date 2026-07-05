using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RelaxMassage.Data;
using RelaxMassage.Models;

namespace RelaxMassage.Pages.Admin;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    private static readonly TimeZoneInfo MskZone = TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time");

    public IndexModel(AppDbContext db) => _db = db;

    public int MonthlyAppointments { get; set; }
    public int UpcomingAppointments { get; set; }
    public int TotalClients { get; set; }
    public int MonthlyReviews { get; set; }
    public List<Appointment> RecentAppointments { get; set; } = new();

    public async Task OnGetAsync()
    {
        var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, MskZone);
        var monthStart = new DateTime(now.Year, now.Month, 1);

        MonthlyAppointments = await _db.Appointments
            .CountAsync(a => a.AppointmentDate >= monthStart && a.AppointmentDate <= now);

        UpcomingAppointments = await _db.Appointments
            .CountAsync(a => a.AppointmentDate >= now.Date && a.Status != AppointmentStatus.Cancelled);

        TotalClients = await _db.Users.CountAsync();

        MonthlyReviews = await _db.Reviews
            .CountAsync(r => r.CreatedAt >= monthStart && r.CreatedAt <= now);

        RecentAppointments = await _db.Appointments
            .OrderByDescending(a => a.CreatedAt)
            .Take(5)
            .Include(a => a.Client)
            .Include(a => a.Service)
            .Include(a => a.Master)
            .ToListAsync();
    }
}
