using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RelaxMassage.Data;
using RelaxMassage.Models;

namespace RelaxMassage.Pages.Booking;

public class ConfirmationModel : PageModel
{
    private readonly AppDbContext _db;
    public ConfirmationModel(AppDbContext db) => _db = db;

    [BindProperty(SupportsGet = true, Name = "id")]
    public int AppointmentId { get; set; }

    public Appointment? Appointment { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        Appointment = await _db.Appointments
            .Include(a => a.Service)
            .Include(a => a.Master)
            .FirstOrDefaultAsync(a => a.Id == AppointmentId);
        if (Appointment == null) return NotFound();
        return Page();
    }
}
