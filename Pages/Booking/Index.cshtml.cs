using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using RelaxMassage.Data;
using RelaxMassage.Models;
using RelaxMassage.Services;

namespace RelaxMassage.Pages.Booking;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly SlotService _slotService;
    private readonly UserManager<ApplicationUser> _userManager;

    public IndexModel(AppDbContext db, SlotService slotService, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _slotService = slotService;
        _userManager = userManager;
    }

    public List<Service> Services { get; set; } = new();
    public List<Master> Masters { get; set; } = new();
    public string? SelectedServiceName { get; set; }
    public string? SelectedMasterName { get; set; }

    [BindProperty]
    public int? ServiceId { get; set; }
    [BindProperty]
    public int? MasterId { get; set; }
    [BindProperty]
    public DateTime? SelectedDate { get; set; }
    [BindProperty]
    public string? SelectedTime { get; set; }
    [BindProperty]
    [Required(ErrorMessage = "Введите имя")]
    [RegularExpression(@"^[А-Яа-яЁёA-Za-z\s\-]{2,50}$", ErrorMessage = "Имя должно содержать от 2 до 50 букв (кириллица/латиница)")]
    public string? GuestName { get; set; }
    [BindProperty]
    [Required(ErrorMessage = "Введите телефон")]
    [RegularExpression(@"^[\+]?[\d\s\(\)\-]{7,20}$", ErrorMessage = "Введите корректный номер телефона")]
    public string? GuestPhone { get; set; }
    [BindProperty]
    [StringLength(500, ErrorMessage = "Комментарий не должен превышать 500 символов")]
    public string? Comment { get; set; }

    public async Task OnGetAsync(int? serviceId)
    {
        Services = await _db.Services.Include(s => s.Category).OrderBy(s => s.Name).ToListAsync();
        if (serviceId.HasValue)
        {
            ServiceId = serviceId;
            Masters = await _db.MasterServices
                .Where(ms => ms.ServiceId == serviceId)
                .Select(ms => ms.Master!)
                .ToListAsync();
            var svc = await _db.Services.FindAsync(serviceId);
            SelectedServiceName = svc?.Name;
        }

        if (User.Identity?.IsAuthenticated == true)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                GuestName = $"{user.FirstName} {user.LastName}";
                GuestPhone = user.PhoneNumber;
            }
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ServiceId.HasValue || !SelectedDate.HasValue || string.IsNullOrEmpty(SelectedTime))
        {
            Services = await _db.Services.Include(s => s.Category).OrderBy(s => s.Name).ToListAsync();
            ModelState.AddModelError(string.Empty, "Выберите услугу, дату и время.");
            return Page();
        }

        if (User.Identity?.IsAuthenticated != true)
        {
            if (string.IsNullOrWhiteSpace(GuestName) || string.IsNullOrWhiteSpace(GuestPhone))
            {
                Services = await _db.Services.Include(s => s.Category).OrderBy(s => s.Name).ToListAsync();
                if (string.IsNullOrWhiteSpace(GuestName))
                    ModelState.AddModelError(nameof(GuestName), "Введите имя.");
                if (string.IsNullOrWhiteSpace(GuestPhone))
                    ModelState.AddModelError(nameof(GuestPhone), "Введите телефон.");
                return Page();
            }
        }

        int masterId;
        if (MasterId.HasValue && MasterId.Value > 0)
        {
            masterId = MasterId.Value;
        }
        else
        {
            masterId = await _db.MasterServices
                .Where(ms => ms.ServiceId == ServiceId)
                .Select(ms => ms.MasterId)
                .FirstOrDefaultAsync();
        }

        if (masterId == 0)
        {
            Services = await _db.Services.Include(s => s.Category).OrderBy(s => s.Name).ToListAsync();
            return Page();
        }

        var parsedTime = TimeSpan.Parse(SelectedTime!);

        var service = await _db.Services.FindAsync(ServiceId.Value);
        int durationMinutes = service?.DurationMinutes ?? 60;
        var requestedEnd = parsedTime.Add(TimeSpan.FromMinutes(durationMinutes));

        var sameDayAppointments = await _db.Appointments
            .Where(a => a.MasterId == masterId
                && a.AppointmentDate.Date == SelectedDate.Value.Date
                && a.Status != AppointmentStatus.Cancelled)
            .ToListAsync();

        var serviceDurations = sameDayAppointments
            .Select(a => a.ServiceId)
            .Distinct()
            .ToDictionary(
                sid => sid,
                sid => _db.Services.Where(s => s.Id == sid).Select(s => s.DurationMinutes).FirstOrDefault()
            );

        var hasConflict = sameDayAppointments.Any(a =>
        {
            var svcDuration = serviceDurations.TryGetValue(a.ServiceId, out var d) ? d : 60;
            var existingEnd = a.AppointmentTime.Add(TimeSpan.FromMinutes(svcDuration));
            return a.AppointmentTime < requestedEnd && existingEnd > parsedTime;
        });

        if (hasConflict)
        {
            Services = await _db.Services.Include(s => s.Category).OrderBy(s => s.Name).ToListAsync();
            ModelState.AddModelError(string.Empty, "Это время уже занято. Выберите другое время.");
            return Page();
        }

        var appointment = new Appointment
        {
            ServiceId = ServiceId.Value,
            MasterId = masterId,
            AppointmentDate = SelectedDate.Value,
            AppointmentTime = parsedTime,
            Status = AppointmentStatus.New,
            CreatedAt = DateTime.UtcNow,
            Comment = Comment
        };

        if (User.Identity?.IsAuthenticated == true)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null) appointment.ClientId = user.Id;
        }
        else
        {
            appointment.GuestName = GuestName;
            appointment.GuestPhone = GuestPhone;
        }

        _db.Appointments.Add(appointment);
        await _db.SaveChangesAsync();

        return RedirectToPage("/Booking/Confirmation", new { id = appointment.Id });
    }

    public async Task<IActionResult> OnGetAvailableDatesAsync(int masterId, int serviceId, int month, int year)
    {
        var dates = await _slotService.GetAvailableDatesAsync(masterId, serviceId, month, year);
        return new JsonResult(dates.Select(d => d.ToString("yyyy-MM-dd")));
    }

    public async Task<IActionResult> OnGetAvailableSlotsAsync(int masterId, int serviceId, string date)
    {
        var dateTime = DateTime.Parse(date);
        var slots = await _slotService.GetAllSlotsWithStatusAsync(masterId, serviceId, dateTime);
        return new JsonResult(slots.Select(s => new
        {
            time = s.Time.ToString(@"hh\:mm"),
            available = s.IsAvailable,
            busyReason = s.BusyReason
        }));
    }

    public async Task<IActionResult> OnGetMastersByServiceAsync(int serviceId)
    {
        var masters = await _db.MasterServices
            .Where(ms => ms.ServiceId == serviceId)
            .Select(ms => new
            {
                ms.Master!.Id,
                ms.Master.FullName,
                ms.Master.Specialization,
                ms.Master.ExperienceYears
            })
            .ToListAsync();
        return new JsonResult(masters);
    }
}
