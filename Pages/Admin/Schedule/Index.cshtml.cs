using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RelaxMassage.Data;
using RelaxMassage.Models;

namespace RelaxMassage.Pages.Admin.Schedule;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db) => _db = db;

    public List<Master> AllMasters { get; set; } = new();
    public List<MasterSchedule> Schedules { get; set; } = new();
    public int? SelectedMasterId { get; set; }
    public string? SelectedMasterName { get; set; }

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task OnGetAsync(int? masterId)
    {
        AllMasters = await _db.Masters.OrderBy(m => m.FullName).ToListAsync();

        if (masterId.HasValue)
        {
            SelectedMasterId = masterId;
            var master = await _db.Masters.FindAsync(masterId);
            SelectedMasterName = master?.FullName;

            Schedules = await _db.MasterSchedules
                .Where(s => s.MasterId == masterId)
                .OrderBy(s => s.DayOfWeek)
                .ToListAsync();
        }
    }

    public async Task<IActionResult> OnPostAsync(int masterId)
    {
        var existingSchedules = await _db.MasterSchedules
            .Where(s => s.MasterId == masterId)
            .OrderBy(s => s.DayOfWeek)
            .ToListAsync();

        for (int i = 0; i < existingSchedules.Count; i++)
        {
            var existing = existingSchedules[i];

            var startTimeStr = Request.Form[$"Schedules[{i}].StartTime"].FirstOrDefault();
            var endTimeStr = Request.Form[$"Schedules[{i}].EndTime"].FirstOrDefault();

            if (TimeSpan.TryParse(startTimeStr, out var startTime))
                existing.StartTime = startTime;

            if (TimeSpan.TryParse(endTimeStr, out var endTime))
                existing.EndTime = endTime;

            existing.IsWorking = Request.Form[$"Schedules[{i}].IsWorking"].ToString().Contains("true");
        }

        await _db.SaveChangesAsync();
        StatusMessage = "Расписание сохранено";
        return RedirectToPage(new { masterId });
    }

    public async Task<IActionResult> OnPostGenerateAsync(int masterId)
    {
        var existing = await _db.MasterSchedules.Where(s => s.MasterId == masterId).ToListAsync();
        if (!existing.Any())
        {
            for (int i = 1; i <= 7; i++)
            {
                _db.MasterSchedules.Add(new MasterSchedule
                {
                    MasterId = masterId,
                    DayOfWeek = i,
                    StartTime = new TimeSpan(9, 0, 0),
                    EndTime = new TimeSpan(19, 0, 0),
                    IsWorking = i < 7
                });
            }
            await _db.SaveChangesAsync();
            StatusMessage = "Расписание создано (Пн-Сб: 9:00-19:00, Вс: выходной)";
        }
        return RedirectToPage(new { masterId });
    }
}
