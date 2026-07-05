using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RelaxMassage.Data;
using RelaxMassage.Models;

namespace RelaxMassage.Pages.Admin.Masters;

[Authorize(Roles = "Admin")]
public class CreateModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public CreateModel(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    [BindProperty]
    public Master Master { get; set; } = new();

    public List<Service> AllServices { get; set; } = new();

    [BindProperty]
    public List<int> SelectedServiceIds { get; set; } = new();

    public async Task OnGetAsync()
    {
        AllServices = await _db.Services.OrderBy(s => s.Name).ToListAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        AllServices = await _db.Services.OrderBy(s => s.Name).ToListAsync();
        if (!ModelState.IsValid) return Page();

        var file = Request.Form.Files["PhotoFile"];
        if (file != null && file.Length > 0)
        {
            var uploadsDir = Path.Combine(_env.WebRootPath, "images", "masters");
            Directory.CreateDirectory(uploadsDir);
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsDir, fileName);
            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);
            Master.PhotoPath = $"/images/masters/{fileName}";
        }

        _db.Masters.Add(Master);
        await _db.SaveChangesAsync();

        foreach (var svcId in SelectedServiceIds)
        {
            _db.MasterServices.Add(new MasterService { MasterId = Master.Id, ServiceId = svcId });
        }
        await _db.SaveChangesAsync();

        return RedirectToPage("Index");
    }
}
