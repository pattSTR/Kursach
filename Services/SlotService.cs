using Microsoft.EntityFrameworkCore;
using RelaxMassage.Data;
using RelaxMassage.Models;

namespace RelaxMassage.Services;

public class SlotService
{
    private readonly AppDbContext _db;
    private readonly int _slotBlockMinutes;
    private static readonly TimeZoneInfo MskZone = TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time");

    public SlotService(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _slotBlockMinutes = config.GetValue<int>("SalonSettings:SlotBlockMinutes", 10);
    }

    private static DateTime NowMsk() => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, MskZone);

    public async Task<List<TimeSpan>> GetAvailableSlotsAsync(int masterId, int serviceId, DateTime date)
    {
        var service = await _db.Services.FindAsync(serviceId);
        if (service == null) return new List<TimeSpan>();

        // masterId == 0 means "Any master" — check all masters who can perform this service
        List<int> masterIds;
        if (masterId == 0)
        {
            masterIds = await _db.MasterServices
                .Where(ms => ms.ServiceId == serviceId)
                .Select(ms => ms.MasterId)
                .ToListAsync();
            if (!masterIds.Any()) return new List<TimeSpan>();
        }
        else
        {
            var master = await _db.Masters.FindAsync(masterId);
            if (master == null) return new List<TimeSpan>();
            masterIds = new List<int> { masterId };
        }

        var dayOfWeek = (int)date.DayOfWeek;
        if (dayOfWeek == 0) dayOfWeek = 7;

        // Collect schedules for all relevant masters on this day
        var schedules = await _db.MasterSchedules
            .Where(s => masterIds.Contains(s.MasterId) && s.DayOfWeek == dayOfWeek && s.IsWorking)
            .ToListAsync();

        if (!schedules.Any())
            return new List<TimeSpan>();

        // Collect all existing appointments for all relevant masters on this date
        var existingAppointments = await _db.Appointments
            .Where(a => masterIds.Contains(a.MasterId)
                && a.AppointmentDate.Date == date.Date
                && a.Status != AppointmentStatus.Cancelled)
            .ToListAsync();

        // Determine the broadest working window across all available masters
        var earliestStart = schedules.Min(s => s.StartTime);
        var latestEnd = schedules.Max(s => s.EndTime);

        var slots = new List<TimeSpan>();
        var current = earliestStart;

        while (current + TimeSpan.FromMinutes(service.DurationMinutes) <= latestEnd)
        {
            bool isAvailable = false;

            // A slot is available if at least one master who is working has this time free
            foreach (var schedule in schedules)
            {
                var slotEnd = current.Add(TimeSpan.FromMinutes(service.DurationMinutes));

                // Check the slot fits within this master's working hours
                if (current < schedule.StartTime || slotEnd > schedule.EndTime)
                    continue;

                // Check no overlapping appointment for this master
                var masterAppts = existingAppointments.Where(a => a.MasterId == schedule.MasterId);
                bool conflict = false;
                foreach (var appt in masterAppts)
                {
                    var apptService = await _db.Services.FindAsync(appt.ServiceId);
                    int duration = apptService?.DurationMinutes ?? 60;

                    var apptEnd = appt.AppointmentTime.Add(TimeSpan.FromMinutes(duration));

                    if (current < apptEnd && slotEnd > appt.AppointmentTime)
                    {
                        conflict = true;
                        break;
                    }
                }

                if (!conflict)
                {
                    isAvailable = true;
                    break;
                }
            }

            if (isAvailable && date.Date == NowMsk().Date)
            {
                if (current <= NowMsk().TimeOfDay)
                    isAvailable = false;
            }

            if (isAvailable)
                slots.Add(current);

            current = current.Add(TimeSpan.FromMinutes(service.DurationMinutes));
        }

        return slots;
    }

    public async Task<List<SlotInfo>> GetAllSlotsWithStatusAsync(int masterId, int serviceId, DateTime date)
    {
        var result = new List<SlotInfo>();

        var service = await _db.Services.FindAsync(serviceId);
        if (service == null) return result;

        // masterId == 0 means "Any master" — check all masters who can perform this service
        List<int> masterIds;
        if (masterId == 0)
        {
            masterIds = await _db.MasterServices
                .Where(ms => ms.ServiceId == serviceId)
                .Select(ms => ms.MasterId)
                .ToListAsync();
            if (!masterIds.Any()) return result;
        }
        else
        {
            var master = await _db.Masters.FindAsync(masterId);
            if (master == null) return result;
            masterIds = new List<int> { masterId };
        }

        var dayOfWeek = (int)date.DayOfWeek;
        if (dayOfWeek == 0) dayOfWeek = 7;

        // Collect schedules for all relevant masters on this day
        var schedules = await _db.MasterSchedules
            .Where(s => masterIds.Contains(s.MasterId) && s.DayOfWeek == dayOfWeek && s.IsWorking)
            .ToListAsync();

        if (!schedules.Any())
            return result;

        // Collect all existing appointments for all relevant masters on this date
        var existingAppointments = await _db.Appointments
            .Where(a => masterIds.Contains(a.MasterId)
                && a.AppointmentDate.Date == date.Date
                && a.Status != AppointmentStatus.Cancelled)
            .ToListAsync();

        var current = schedules.Min(s => s.StartTime);
        var end = schedules.Max(s => s.EndTime);

        while (current + TimeSpan.FromMinutes(service.DurationMinutes) <= end)
        {
            bool isAvailable = false;
            string? busyBy = null;

            // A slot is available if at least one master who is working has this time free
            foreach (var schedule in schedules)
            {
                var slotEnd = current.Add(TimeSpan.FromMinutes(service.DurationMinutes));

                // Check the slot fits within this master's working hours
                if (current < schedule.StartTime || slotEnd > schedule.EndTime)
                    continue;

                // Check no overlapping appointment for this master
                var masterAppts = existingAppointments.Where(a => a.MasterId == schedule.MasterId);
                bool conflict = false;
                foreach (var appt in masterAppts)
                {
                    var apptService = await _db.Services.FindAsync(appt.ServiceId);
                    int duration = apptService?.DurationMinutes ?? 60;

                    var apptEnd = appt.AppointmentTime.Add(TimeSpan.FromMinutes(duration));

                    if (current < apptEnd && slotEnd > appt.AppointmentTime)
                    {
                        conflict = true;
                        busyBy = apptService?.Name ?? "другая запись";
                        break;
                    }
                }

                if (!conflict)
                {
                    isAvailable = true;
                    busyBy = null;
                    break;
                }
            }

            if (isAvailable && date.Date == NowMsk().Date)
            {
                if (current <= NowMsk().TimeOfDay)
                {
                    isAvailable = false;
                    busyBy = "уже прошло";
                }
            }

            result.Add(new SlotInfo
            {
                Time = current,
                IsAvailable = isAvailable,
                BusyReason = busyBy
            });

            current = current.Add(TimeSpan.FromMinutes(service.DurationMinutes));
        }

        return result;
    }

    public async Task<List<DateTime>> GetAvailableDatesAsync(int masterId, int serviceId, int month, int year)
    {
        var dates = new List<DateTime>();
        var daysInMonth = DateTime.DaysInMonth(year, month);

        for (int day = 1; day <= daysInMonth; day++)
        {
            var date = new DateTime(year, month, day);
            if (date.Date < NowMsk().Date) continue;

            var slots = await GetAvailableSlotsAsync(masterId, serviceId, date);
            if (slots.Any())
                dates.Add(date);
        }

        return dates;
    }
}

public class SlotInfo
{
    public TimeSpan Time { get; set; }
    public bool IsAvailable { get; set; }
    public string? BusyReason { get; set; }
}