using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RelaxMassage.Data;
using RelaxMassage.Models;

namespace RelaxMassage.Pages.MasterPanel.Appointments;

[Authorize(Roles = "Master")]
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public IndexModel(AppDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public List<Appointment> Appointments { get; set; } = new();
    public Models.Master? CurrentMaster { get; set; }

    public string? DateFrom { get; set; }
    public string? DateTo { get; set; }
    public string? FilterStatus { get; set; }

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(string? dateFrom, string? dateTo, string? status)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        CurrentMaster = await _db.Masters.FirstOrDefaultAsync(m => m.UserId == user.Id);
        if (CurrentMaster == null) return NotFound();

        DateFrom = dateFrom;
        DateTo = dateTo;
        FilterStatus = status;

        var query = _db.Appointments.Where(a => a.MasterId == CurrentMaster.Id);

        if (DateTime.TryParse(dateFrom, out var from))
            query = query.Where(a => a.AppointmentDate >= from);

        if (DateTime.TryParse(dateTo, out var to))
            query = query.Where(a => a.AppointmentDate <= to.AddDays(1));

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<AppointmentStatus>(status, out var s))
            query = query.Where(a => a.Status == s);

        Appointments = await query
            .OrderByDescending(a => a.AppointmentDate)
            .ThenBy(a => a.AppointmentTime)
            .Include(a => a.Client)
            .Include(a => a.Service)
            .Include(a => a.Master)
            .ToListAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostUpdateStatusAsync(int id, string newStatus)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        CurrentMaster = await _db.Masters.FirstOrDefaultAsync(m => m.UserId == user.Id);
        if (CurrentMaster == null) return NotFound();

        var appointment = await _db.Appointments.FindAsync(id);
        if (appointment == null || appointment.MasterId != CurrentMaster.Id) return NotFound();

        if (Enum.TryParse<AppointmentStatus>(newStatus, out var status))
        {
            appointment.Status = status;
            await _db.SaveChangesAsync();
            StatusMessage = $"Статус записи #{id} изменён на \"{newStatus}\"";
        }

        return RedirectToPage();
    }
}
