using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RelaxMassage.Data;
using RelaxMassage.Models;

namespace RelaxMassage.Pages.Admin.Services;

[Authorize(Roles = "Admin")]
public class EditModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public EditModel(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    [BindProperty]
    public Service Service { get; set; } = new();

    public List<Category> Categories { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var service = await _db.Services.FindAsync(id);
        if (service == null) return NotFound();

        Service = service;
        Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
        if (!ModelState.IsValid) return Page();

        var file = Request.Form.Files["ImageFile"];
        if (file != null && file.Length > 0)
        {
            var uploadsDir = Path.Combine(_env.WebRootPath, "images", "services");
            Directory.CreateDirectory(uploadsDir);
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsDir, fileName);
            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);
            Service.ImagePath = $"/images/services/{fileName}";
        }

        _db.Attach(Service).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
