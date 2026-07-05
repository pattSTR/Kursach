using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RelaxMassage.Data;
using RelaxMassage.Models;

namespace RelaxMassage.Pages.MasterPanel.Schedule;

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

    public List<MasterSchedule> Schedules { get; set; } = new();
    public Models.Master? CurrentMaster { get; set; }

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        CurrentMaster = await _db.Masters.FirstOrDefaultAsync(m => m.UserId == user.Id);
        if (CurrentMaster == null) return NotFound();

        Schedules = await _db.MasterSchedules
            .Where(s => s.MasterId == CurrentMaster.Id)
            .OrderBy(s => s.DayOfWeek)
            .ToListAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        CurrentMaster = await _db.Masters.FirstOrDefaultAsync(m => m.UserId == user.Id);
        if (CurrentMaster == null) return NotFound();

        var existingSchedules = await _db.MasterSchedules
            .Where(s => s.MasterId == CurrentMaster.Id)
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
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostGenerateAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return NotFound();

        CurrentMaster = await _db.Masters.FirstOrDefaultAsync(m => m.UserId == user.Id);
        if (CurrentMaster == null) return NotFound();

        var existing = await _db.MasterSchedules.Where(s => s.MasterId == CurrentMaster.Id).ToListAsync();
        if (!existing.Any())
        {
            for (int i = 1; i <= 7; i++)
            {
                _db.MasterSchedules.Add(new MasterSchedule
                {
                    MasterId = CurrentMaster.Id,
                    DayOfWeek = i,
                    StartTime = new TimeSpan(9, 0, 0),
                    EndTime = new TimeSpan(19, 0, 0),
                    IsWorking = i < 7
                });
            }
            await _db.SaveChangesAsync();
            StatusMessage = "Расписание создано (Пн-Сб: 9:00-19:00, Вс: выходной)";
        }
        return RedirectToPage();
    }
}
