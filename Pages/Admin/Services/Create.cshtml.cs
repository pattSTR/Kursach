using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RelaxMassage.Data;
using RelaxMassage.Models;

namespace RelaxMassage.Pages.Admin.Services;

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
    public Service Service { get; set; } = new();

    public List<Category> Categories { get; set; } = new();

    public async Task OnGetAsync()
    {
        Categories = await _db.Categories.OrderBy(c => c.Name).ToListAsync();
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

        _db.Services.Add(Service);
        await _db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
