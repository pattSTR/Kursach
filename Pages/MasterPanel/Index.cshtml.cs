using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RelaxMassage.Data;
using RelaxMassage.Models;

namespace RelaxMassage.Pages.MasterPanel;

[Authorize(Roles = "Master")]
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private static readonly TimeZoneInfo MskZone = TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time");

    public IndexModel(AppDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public int MonthlyAppointments { get; set; }
    public int UpcomingAppointments { get; set; }
    public int CompletedAppointments { get; set; }
    public int TotalReviews { get; set; }
    public List<Appointment> RecentAppointments { get; set; } = new();
    public Models.Master? CurrentMaster { get; set; }

    public async Task OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return;

        CurrentMaster = await _db.Masters.FirstOrDefaultAsync(m => m.UserId == user.Id);
        if (CurrentMaster == null) return;

        var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, MskZone);
        var monthStart = new DateTime(now.Year, now.Month, 1);

        MonthlyAppointments = await _db.Appointments
            .CountAsync(a => a.MasterId == CurrentMaster.Id && a.AppointmentDate >= monthStart && a.AppointmentDate <= now);

        UpcomingAppointments = await _db.Appointments
            .CountAsync(a => a.MasterId == CurrentMaster.Id && a.AppointmentDate >= now.Date && a.Status != AppointmentStatus.Cancelled);

        CompletedAppointments = await _db.Appointments
            .CountAsync(a => a.MasterId == CurrentMaster.Id && a.Status == AppointmentStatus.Completed);

        TotalReviews = await _db.Reviews
            .CountAsync(r => r.MasterId == CurrentMaster.Id);

        RecentAppointments = await _db.Appointments
            .Where(a => a.MasterId == CurrentMaster.Id)
            .OrderByDescending(a => a.CreatedAt)
            .Take(5)
            .Include(a => a.Client)
            .Include(a => a.Service)
            .Include(a => a.Master)
            .ToListAsync();
    }
}
