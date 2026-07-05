using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RelaxMassage.Data;
using RelaxMassage.Models;

namespace RelaxMassage.Pages.Admin.Appointments;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db) => _db = db;

    public List<Appointment> Appointments { get; set; } = new();
    public List<Master> AllMasters { get; set; } = new();

    public string? DateFrom { get; set; }
    public string? DateTo { get; set; }
    public int? FilterMasterId { get; set; }
    public string? FilterStatus { get; set; }

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task OnGetAsync(string? dateFrom, string? dateTo, int? masterId, string? status)
    {
        AllMasters = await _db.Masters.OrderBy(m => m.FullName).ToListAsync();

        DateFrom = dateFrom;
        DateTo = dateTo;
        FilterMasterId = masterId;
        FilterStatus = status;

        var query = _db.Appointments.AsQueryable();

        if (DateTime.TryParse(dateFrom, out var from))
            query = query.Where(a => a.AppointmentDate >= from);

        if (DateTime.TryParse(dateTo, out var to))
            query = query.Where(a => a.AppointmentDate <= to.AddDays(1));

        if (masterId.HasValue)
            query = query.Where(a => a.MasterId == masterId);

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<AppointmentStatus>(status, out var s))
            query = query.Where(a => a.Status == s);

        Appointments = await query
            .OrderByDescending(a => a.AppointmentDate)
            .ThenBy(a => a.AppointmentTime)
            .Include(a => a.Client)
            .Include(a => a.Service)
            .Include(a => a.Master)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostUpdateStatusAsync(int id, string newStatus)
    {
        var appointment = await _db.Appointments.FindAsync(id);
        if (appointment == null) return NotFound();

        if (Enum.TryParse<AppointmentStatus>(newStatus, out var status))
        {
            appointment.Status = status;
            await _db.SaveChangesAsync();
            StatusMessage = $"Статус записи #{id} изменён на \"{newStatus}\"";
        }

        return RedirectToPage();
    }
}
