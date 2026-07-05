using Microsoft.AspNetCore.Identity;
using RelaxMassage.Models;

namespace RelaxMassage.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<AppDbContext>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        if (!await roleManager.RoleExistsAsync("Admin"))
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        if (!await roleManager.RoleExistsAsync("Client"))
            await roleManager.CreateAsync(new IdentityRole("Client"));
        if (!await roleManager.RoleExistsAsync("Master"))
            await roleManager.CreateAsync(new IdentityRole("Master"));

        if (await userManager.FindByEmailAsync("admin@relaxmassage.by") == null)
        {
            var admin = new ApplicationUser
            {
                UserName = "admin@relaxmassage.by",
                Email = "admin@relaxmassage.by",
                FirstName = "\u0410\u0434\u043C\u0438\u043D\u0438\u0441\u0442\u0440\u0430\u0442\u043E\u0440",
                LastName = "\u0421\u0430\u043B\u043E\u043D\u0430",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(admin, "Admin123!");
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        if (!context.SalonSettings.Any())
        {
            context.SalonSettings.Add(new SalonSettings
            {
                SalonName = "RelaxMassage",
                Address = "\u0433. \u041C\u0438\u043D\u0441\u043A, \u0443\u043B. \u041D\u0435\u043C\u0430\u043D\u0441\u043A\u0430\u044F, 9",
                Phone = "+375 (29) 123-45-67",
                Email = "info@relaxmassage.by",
                Description = "\u041F\u0440\u043E\u0444\u0435\u0441\u0441\u0438\u043E\u043D\u0430\u043B\u044C\u043D\u044B\u0439 \u043C\u0430\u0441\u0441\u0430\u0436\u043D\u044B\u0439 \u0441\u0430\u043B\u043E\u043D. \u0420\u0430\u0441\u0441\u043B\u0430\u0431\u043B\u0435\u043D\u0438\u0435 \u0438 \u0437\u0434\u043E\u0440\u043E\u0432\u044C\u0435 \u0434\u043B\u044F \u0432\u0430\u0448\u0435\u0433\u043E \u0442\u0435\u043B\u0430."
            });
            await context.SaveChangesAsync();
        }

        var salonSettingsId = context.SalonSettings.First().Id;

        if (!context.Categories.Any())
        {
            var cats = new List<Category>
            {
                new Category { Name = "\u041A\u043B\u0430\u0441\u0441\u0438\u0447\u0435\u0441\u043A\u0438\u0439 \u043C\u0430\u0441\u0441\u0430\u0436" },
                new Category { Name = "\u0410\u043D\u0442\u0438\u0446\u0435\u043B\u043B\u044E\u043B\u0438\u0442\u043D\u044B\u0439 \u043C\u0430\u0441\u0441\u0430\u0436" },
                new Category { Name = "\u0420\u0430\u0441\u0441\u043B\u0430\u0431\u043B\u044F\u044E\u0449\u0438\u0439 \u043C\u0430\u0441\u0441\u0430\u0436" },
                new Category { Name = "\u0422\u043E\u0447\u0435\u0447\u043D\u044B\u0439 \u043C\u0430\u0441\u0441\u0430\u0436" },
                new Category { Name = "\u0411\u0430\u043D\u043E\u0447\u043D\u044B\u0439 \u043C\u0430\u0441\u0441\u0430\u0436" }
            };
            context.Categories.AddRange(cats);
            await context.SaveChangesAsync();

            var masters = new List<Master>
            {
                new Master { FullName = "\u0418\u0432\u0430\u043D\u043E\u0432\u0430 \u0410\u043D\u043D\u0430 \u0421\u0435\u0440\u0433\u0435\u0435\u0432\u043D\u0430", Specialization = "\u041A\u043B\u0430\u0441\u0441\u0438\u0447\u0435\u0441\u043A\u0438\u0439 \u0438 \u0440\u0430\u0441\u0441\u043B\u0430\u0431\u043B\u044F\u044E\u0449\u0438\u0439 \u043C\u0430\u0441\u0441\u0430\u0436", Description = "\u041E\u043F\u044B\u0442\u043D\u044B\u0439 \u043C\u0430\u0441\u0441\u0430\u0436\u0438\u0441\u0442 \u0441 8-\u043B\u0435\u0442\u043D\u0438\u043C \u0441\u0442\u0430\u0436\u0435\u043C. \u0421\u043F\u0435\u0446\u0438\u0430\u043B\u0438\u0437\u0438\u0440\u0443\u0435\u0442\u0441\u044F \u043D\u0430 \u043A\u043B\u0430\u0441\u0441\u0438\u0447\u0435\u0441\u043A\u043E\u043C \u0438 \u0440\u0430\u0441\u0441\u043B\u0430\u0431\u043B\u044F\u044E\u0449\u0435\u043C \u043C\u0430\u0441\u0441\u0430\u0436\u0435.", ExperienceYears = 8, PhotoPath = "/images/masters/\u043C\u0430\u0441\u0441\u0430\u0436\u0438\u0441\u043A\u0430.jfif", SalonSettingsId = salonSettingsId },
                new Master { FullName = "\u041F\u0435\u0442\u0440\u043E\u0432 \u0414\u043C\u0438\u0442\u0440\u0438\u0439 \u0412\u0438\u043A\u0442\u043E\u0440\u043E\u0432\u0438\u0447", Specialization = "\u0421\u043F\u043E\u0440\u0442\u0438\u0432\u043D\u044B\u0439 \u0438 \u043B\u0435\u0447\u0435\u0431\u043D\u044B\u0439 \u043C\u0430\u0441\u0441\u0430\u0436", Description = "\u041C\u0430\u0441\u0441\u0430\u0436\u0438\u0441\u0442 \u0441\u043F\u043E\u0440\u0442\u0438\u0432\u043D\u043E\u0433\u043E \u043F\u0440\u043E\u0444\u0438\u043B\u044F. \u041F\u043E\u043C\u043E\u0433\u0430\u0435\u0442 \u0441\u043F\u043E\u0440\u0442\u0441\u043C\u0435\u043D\u0430\u043C \u0432\u043E\u0441\u0441\u0442\u0430\u043D\u0430\u0432\u043B\u0438\u0432\u0430\u0442\u044C\u0441\u044F \u043F\u043E\u0441\u043B\u0435 \u0442\u0440\u0435\u043D\u0438\u0440\u043E\u0432\u043E\u043A.", ExperienceYears = 6, PhotoPath = "/images/masters/\u043C\u0430\u0441\u0441\u0430\u0436\u0438\u0441\u0442.jfif", SalonSettingsId = salonSettingsId },
                new Master { FullName = "\u0421\u0438\u0434\u043E\u0440\u043E\u0432\u0430 \u0415\u043B\u0435\u043D\u0430 \u0410\u043B\u0435\u043A\u0441\u0430\u043D\u0434\u0440\u043E\u0432\u043D\u0430", Specialization = "\u0410\u043D\u0442\u0438\u0446\u0435\u043B\u043B\u044E\u043B\u0438\u0442\u043D\u044B\u0439 \u0438 \u0431\u0430\u043D\u043E\u0447\u043D\u044B\u0439 \u043C\u0430\u0441\u0441\u0430\u0436", Description = "\u0421\u043F\u0435\u0446\u0438\u0430\u043B\u0438\u0441\u0442 \u043F\u043E \u0430\u043D\u0442\u0438\u0446\u0435\u043B\u043B\u044E\u043B\u0438\u0442\u043D\u044B\u043C \u043F\u0440\u043E\u0433\u0440\u0430\u043C\u043C\u0430\u043C \u0438 \u0431\u0430\u043D\u043E\u0447\u043D\u043E\u043C\u0443 \u043C\u0430\u0441\u0441\u0430\u0436\u0443.", ExperienceYears = 5, PhotoPath = "/images/masters/\u043C\u0430\u0441\u0441\u0430\u0436\u0438\u0441\u043A\u0430.jfif", SalonSettingsId = salonSettingsId },
                new Master { FullName = "\u041A\u043E\u0437\u043B\u043E\u0432 \u0421\u0435\u0440\u0433\u0435\u0439 \u041D\u0438\u043A\u043E\u043B\u0430\u0435\u0432\u0438\u0447", Specialization = "\u0422\u043E\u0447\u0435\u0447\u043D\u044B\u0439 \u043C\u0430\u0441\u0441\u0430\u0436", Description = "\u041C\u0430\u0441\u0442\u0435\u0440 \u0432\u043E\u0441\u0442\u043E\u0447\u043D\u044B\u0445 \u043F\u0440\u0430\u043A\u0442\u0438\u043A, \u0441\u043F\u0435\u0446\u0438\u0430\u043B\u0438\u0441\u0442 \u043F\u043E \u0442\u043E\u0447\u0435\u0447\u043D\u043E\u043C\u0443 \u043C\u0430\u0441\u0441\u0430\u0436\u0443.", ExperienceYears = 10, PhotoPath = "/images/masters/\u043C\u0430\u0441\u0441\u0430\u0436\u0438\u0441\u0442.jfif", SalonSettingsId = salonSettingsId },
                new Master { FullName = "\u041C\u043E\u0440\u043E\u0437\u043E\u0432\u0430 \u041E\u043B\u044C\u0433\u0430 \u0418\u0432\u0430\u043D\u043E\u0432\u043D\u0430", Specialization = "SPA-\u043F\u0440\u043E\u0446\u0435\u0434\u0443\u0440\u044B \u0438 \u0440\u0430\u0441\u0441\u043B\u0430\u0431\u043B\u044F\u044E\u0449\u0438\u0439 \u043C\u0430\u0441\u0441\u0430\u0436", Description = "SPA-\u0442\u0435\u0440\u0430\u043F\u0435\u0432\u0442 \u0441 \u043E\u043F\u044B\u0442\u043E\u043C \u0440\u0430\u0431\u043E\u0442\u044B \u0432 \u0432\u0435\u0434\u0443\u0449\u0438\u0445 \u043E\u0442\u0435\u043B\u044F\u0445 \u041C\u0438\u043D\u0441\u043A\u0430.", ExperienceYears = 7, PhotoPath = "/images/masters/\u043C\u0430\u0441\u0441\u0430\u0436\u0438\u0441\u043A\u0430.jfif", SalonSettingsId = salonSettingsId },
                new Master { FullName = "\u041D\u043E\u0432\u0438\u043A\u043E\u0432\u0430 \u0422\u0430\u0442\u044C\u044F\u043D\u0430 \u0410\u043B\u0435\u043A\u0441\u0435\u0435\u0432\u043D\u0430", Specialization = "\u0410\u043D\u0442\u0438\u0446\u0435\u043B\u043B\u044E\u043B\u0438\u0442\u043D\u044B\u0439 \u0438 \u0431\u0430\u043D\u043E\u0447\u043D\u044B\u0439 \u043C\u0430\u0441\u0441\u0430\u0436", Description = "\u0421\u043F\u0435\u0446\u0438\u0430\u043B\u0438\u0437\u0438\u0440\u0443\u0435\u0442\u0441\u044F \u043D\u0430 \u0430\u043D\u0442\u0438\u0446\u0435\u043B\u043B\u044E\u043B\u0438\u0442\u043D\u044B\u0445 \u043F\u0440\u043E\u0433\u0440\u0430\u043C\u043C\u0430\u0445 \u0438 \u0431\u0430\u043D\u043E\u0447\u043D\u043E\u043C \u043C\u0430\u0441\u0441\u0430\u0436\u0435. \u0418\u043C\u0435\u0435\u0442 4-\u043B\u0435\u0442\u043D\u0438\u0439 \u043E\u043F\u044B\u0442.", ExperienceYears = 4, PhotoPath = "/images/masters/\u043C\u0430\u0441\u0441\u0430\u0436\u0438\u0441\u043A\u0430.jfif", SalonSettingsId = salonSettingsId },
                new Master { FullName = "\u0411\u0435\u043B\u043E\u0432 \u0410\u043B\u0435\u043A\u0441\u0435\u0439 \u0414\u043C\u0438\u0442\u0440\u0438\u0435\u0432\u0438\u0447", Specialization = "\u041A\u043B\u0430\u0441\u0441\u0438\u0447\u0435\u0441\u043A\u0438\u0439 \u0438 \u0441\u043F\u043E\u0440\u0442\u0438\u0432\u043D\u044B\u0439 \u043C\u0430\u0441\u0441\u0430\u0436", Description = "\u041C\u0430\u0441\u0442\u0435\u0440 \u043A\u043B\u0430\u0441\u0441\u0438\u0447\u0435\u0441\u043A\u043E\u0433\u043E \u0438 \u0441\u043F\u043E\u0440\u0442\u0438\u0432\u043D\u043E\u0433\u043E \u043C\u0430\u0441\u0441\u0430\u0436\u0430. \u0412\u044B\u043F\u043E\u043B\u043D\u044F\u0435\u0442 \u043C\u0430\u0441\u0441\u0430\u0436 \u0448\u0435\u0438 \u0438 \u043F\u043B\u0435\u0447.", ExperienceYears = 5, PhotoPath = "/images/masters/\u043C\u0430\u0441\u0441\u0430\u0436\u0438\u0441\u0442.jfif", SalonSettingsId = salonSettingsId },
                new Master { FullName = "\u041A\u043E\u0437\u043B\u043E\u0432\u0430 \u0414\u0430\u0440\u044C\u044F \u0410\u043B\u0435\u043A\u0441\u0430\u043D\u0434\u0440\u043E\u0432\u043D\u0430", Specialization = "\u0422\u043E\u0447\u0435\u0447\u043D\u044B\u0439 \u0438 SPA-\u043C\u0430\u0441\u0441\u0430\u0436", Description = "\u0421\u043F\u0435\u0446\u0438\u0430\u043B\u0438\u0441\u0442 \u043F\u043E \u0442\u043E\u0447\u0435\u0447\u043D\u043E\u043C\u0443 \u043C\u0430\u0441\u0441\u0430\u0436\u0443 \u0438 SPA-\u043F\u0440\u043E\u0446\u0435\u0434\u0443\u0440\u0430\u043C. \u0412\u044B\u043F\u0443\u0441\u043A\u043D\u0438\u0446\u0430 \u043C\u0435\u0434\u0438\u0446\u0438\u043D\u0441\u043A\u043E\u0433\u043E \u0443\u043D\u0438\u0432\u0435\u0440\u0441\u0438\u0442\u0435\u0442\u0430.", ExperienceYears = 6, PhotoPath = "/images/masters/\u043C\u0430\u0441\u0441\u0430\u0436\u0438\u0441\u043A\u0430.jfif", SalonSettingsId = salonSettingsId }
            };
            context.Masters.AddRange(masters);
            await context.SaveChangesAsync();

            var services = new List<Service>
            {
                new Service { Name = "\u041A\u043B\u0430\u0441\u0441\u0438\u0447\u0435\u0441\u043A\u0438\u0439 \u043C\u0430\u0441\u0441\u0430\u0436 \u0441\u043F\u0438\u043D\u044B", CategoryId = cats[0].Id, Description = "\u0422\u0440\u0430\u0434\u0438\u0446\u0438\u043E\u043D\u043D\u044B\u0439 \u043C\u0430\u0441\u0441\u0430\u0436 \u0441\u043F\u0438\u043D\u044B \u0434\u043B\u044F \u0441\u043D\u044F\u0442\u0438\u044F \u043D\u0430\u043F\u0440\u044F\u0436\u0435\u043D\u0438\u044F \u0438 \u0431\u043E\u043B\u0438. \u0412\u043A\u043B\u044E\u0447\u0430\u0435\u0442 \u043F\u0440\u043E\u0440\u0430\u0431\u043E\u0442\u043A\u0443 \u043C\u044B\u0448\u0446 \u0441\u043F\u0438\u043D\u044B, \u0448\u0435\u0438 \u0438 \u043F\u043B\u0435\u0447\u0435\u0432\u043E\u0433\u043E \u043F\u043E\u044F\u0441\u0430.", Price = 45.00m, DurationMinutes = 60, ImagePath = "/images/services/\u043C\u0430\u0441\u0441\u0430\u0436.jfif" },
                new Service { Name = "\u041A\u043B\u0430\u0441\u0441\u0438\u0447\u0435\u0441\u043A\u0438\u0439 \u043C\u0430\u0441\u0441\u0430\u0436 \u0432\u0441\u0435\u0433\u043E \u0442\u0435\u043B\u0430", CategoryId = cats[0].Id, Description = "\u041F\u043E\u043B\u043D\u044B\u0439 \u043C\u0430\u0441\u0441\u0430\u0436 \u0442\u0435\u043B\u0430 \u043A\u043B\u0430\u0441\u0441\u0438\u0447\u0435\u0441\u043A\u043E\u0439 \u0442\u0435\u0445\u043D\u0438\u043A\u043E\u0439. \u041A\u043E\u043C\u043F\u043B\u0435\u043A\u0441\u043D\u0430\u044F \u043F\u0440\u043E\u0440\u0430\u0431\u043E\u0442\u043A\u0430 \u0432\u0441\u0435\u0445 \u0433\u0440\u0443\u043F\u043F \u043C\u044B\u0448\u0446.", Price = 70.00m, DurationMinutes = 90, ImagePath = "/images/services/\u043C\u0430\u0441\u0441\u0430\u0436.jfif" },
                new Service { Name = "\u0410\u043D\u0442\u0438\u0446\u0435\u043B\u043B\u044E\u043B\u0438\u0442\u043D\u044B\u0439 \u043C\u0430\u0441\u0441\u0430\u0436", CategoryId = cats[1].Id, Description = "\u0418\u043D\u0442\u0435\u043D\u0441\u0438\u0432\u043D\u044B\u0439 \u043C\u0430\u0441\u0441\u0430\u0436 \u0434\u043B\u044F \u0431\u043E\u0440\u044C\u0431\u044B \u0441 \u0446\u0435\u043B\u043B\u044E\u043B\u0438\u0442\u043E\u043C. \u0423\u043B\u0443\u0447\u0448\u0430\u0435\u0442 \u043A\u0440\u043E\u0432\u043E\u043E\u0431\u0440\u0430\u0449\u0435\u043D\u0438\u0435 \u0438 \u043E\u0431\u043C\u0435\u043D \u0432\u0435\u0449\u0435\u0441\u0442\u0432 \u0432 \u043F\u0440\u043E\u0431\u043B\u0435\u043C\u043D\u044B\u0445 \u0437\u043E\u043D\u0430\u0445.", Price = 55.00m, DurationMinutes = 45, ImagePath = "/images/services/\u043C\u0430\u0441\u0441\u0430\u0436.jfif" },
                new Service { Name = "\u0420\u0430\u0441\u0441\u043B\u0430\u0431\u043B\u044F\u044E\u0449\u0438\u0439 \u043C\u0430\u0441\u0441\u0430\u0436", CategoryId = cats[2].Id, Description = "\u041C\u044F\u0433\u043A\u0438\u0439 \u043C\u0430\u0441\u0441\u0430\u0436 \u0434\u043B\u044F \u043F\u043E\u043B\u043D\u043E\u0433\u043E \u0440\u0430\u0441\u0441\u043B\u0430\u0431\u043B\u0435\u043D\u0438\u044F \u0442\u0435\u043B\u0430 \u0438 \u0441\u043D\u044F\u0442\u0438\u044F \u0441\u0442\u0440\u0435\u0441\u0441\u0430. \u0418\u0441\u043F\u043E\u043B\u044C\u0437\u0443\u044E\u0442\u0441\u044F \u0430\u0440\u043E\u043C\u0430\u0442\u0438\u0447\u0435\u0441\u043A\u0438\u0435 \u043C\u0430\u0441\u043B\u0430.", Price = 60.00m, DurationMinutes = 60, ImagePath = "/images/services/\u043C\u0430\u0441\u0441\u0430\u0436.jfif" },
                new Service { Name = "\u0422\u043E\u0447\u0435\u0447\u043D\u044B\u0439 \u043C\u0430\u0441\u0441\u0430\u0436", CategoryId = cats[3].Id, Description = "\u041C\u0430\u0441\u0441\u0430\u0436 \u043F\u043E \u044D\u043D\u0435\u0440\u0433\u0435\u0442\u0438\u0447\u0435\u0441\u043A\u0438\u043C \u0442\u043E\u0447\u043A\u0430\u043C \u0442\u0435\u043B\u0430. \u0412\u043E\u0441\u0441\u0442\u0430\u043D\u0430\u0432\u043B\u0438\u0432\u0430\u0435\u0442 \u044D\u043D\u0435\u0440\u0433\u0435\u0442\u0438\u0447\u0435\u0441\u043A\u0438\u0439 \u0431\u0430\u043B\u0430\u043D\u0441 \u0438 \u0441\u043D\u0438\u043C\u0430\u0435\u0442 \u0445\u0440\u043E\u043D\u0438\u0447\u0435\u0441\u043A\u0443\u044E \u0443\u0441\u0442\u0430\u043B\u043E\u0441\u0442\u044C.", Price = 50.00m, DurationMinutes = 50, ImagePath = "/images/services/\u043C\u0430\u0441\u0441\u0430\u0436.jfif" },
                new Service { Name = "\u0411\u0430\u043D\u043E\u0447\u043D\u044B\u0439 \u043C\u0430\u0441\u0441\u0430\u0436 \u0441\u043F\u0438\u043D\u044B", CategoryId = cats[4].Id, Description = "\u0412\u0430\u043A\u0443\u0443\u043C\u043D\u044B\u0439 \u0431\u0430\u043D\u043E\u0447\u043D\u044B\u0439 \u043C\u0430\u0441\u0441\u0430\u0436 \u0434\u043B\u044F \u0443\u043B\u0443\u0447\u0448\u0435\u043D\u0438\u044F \u043A\u0440\u043E\u0432\u043E\u043E\u0431\u0440\u0430\u0449\u0435\u043D\u0438\u044F \u0438 \u0441\u043D\u044F\u0442\u0438\u044F \u043C\u044B\u0448\u0435\u0447\u043D\u044B\u0445 \u0437\u0430\u0436\u0438\u043C\u043E\u0432.", Price = 40.00m, DurationMinutes = 30, ImagePath = "/images/services/\u043C\u0430\u0441\u0441\u0430\u0436.jfif" },
                new Service { Name = "\u041C\u0430\u0441\u0441\u0430\u0436 \u0448\u0435\u0438 \u0438 \u043F\u043B\u0435\u0447", CategoryId = cats[0].Id, Description = "\u041C\u0430\u0441\u0441\u0430\u0436 \u043F\u0440\u043E\u0431\u043B\u0435\u043C\u043D\u043E\u0439 \u0437\u043E\u043D\u044B \u0448\u0435\u0438 \u0438 \u043F\u043B\u0435\u0447. \u0418\u0434\u0435\u0430\u043B\u044C\u043D\u043E \u043F\u0440\u0438 \u0441\u0438\u0434\u044F\u0447\u0435\u0439 \u0440\u0430\u0431\u043E\u0442\u0435.", Price = 35.00m, DurationMinutes = 30, ImagePath = "/images/services/\u043C\u0430\u0441\u0441\u0430\u0436.jfif" },
                new Service { Name = "SPA-\u043F\u0440\u043E\u0433\u0440\u0430\u043C\u043C\u0430 \u00AB\u0413\u0430\u0440\u043C\u043E\u043D\u0438\u044F\u00BB", CategoryId = cats[2].Id, Description = "\u041A\u043E\u043C\u043F\u043B\u0435\u043A\u0441\u043D\u0430\u044F SPA-\u043F\u0440\u043E\u0433\u0440\u0430\u043C\u043C\u0430: \u0441\u043A\u0440\u0430\u0431, \u043C\u0430\u0441\u043A\u0430, \u043C\u0430\u0441\u0441\u0430\u0436 \u0441 \u0430\u0440\u043E\u043C\u0430\u0442\u0438\u0447\u0435\u0441\u043A\u0438\u043C\u0438 \u043C\u0430\u0441\u043B\u0430\u043C\u0438 \u0438 \u0447\u0430\u0439.", Price = 95.00m, DurationMinutes = 120, ImagePath = "/images/services/\u043C\u0430\u0441\u0441\u0430\u0436.jfif" }
            };
            context.Services.AddRange(services);
            await context.SaveChangesAsync();

            context.MasterServices.AddRange(
                new MasterService { MasterId = masters[0].Id, ServiceId = services[0].Id },
                new MasterService { MasterId = masters[0].Id, ServiceId = services[1].Id },
                new MasterService { MasterId = masters[0].Id, ServiceId = services[3].Id },
                new MasterService { MasterId = masters[1].Id, ServiceId = services[0].Id },
                new MasterService { MasterId = masters[1].Id, ServiceId = services[1].Id },
                new MasterService { MasterId = masters[2].Id, ServiceId = services[2].Id },
                new MasterService { MasterId = masters[2].Id, ServiceId = services[5].Id },
                new MasterService { MasterId = masters[3].Id, ServiceId = services[4].Id },
                new MasterService { MasterId = masters[4].Id, ServiceId = services[3].Id },
                new MasterService { MasterId = masters[4].Id, ServiceId = services[7].Id },
                new MasterService { MasterId = masters[5].Id, ServiceId = services[2].Id },
                new MasterService { MasterId = masters[5].Id, ServiceId = services[5].Id },
                new MasterService { MasterId = masters[5].Id, ServiceId = services[6].Id },
                new MasterService { MasterId = masters[6].Id, ServiceId = services[0].Id },
                new MasterService { MasterId = masters[6].Id, ServiceId = services[1].Id },
                new MasterService { MasterId = masters[6].Id, ServiceId = services[6].Id },
                new MasterService { MasterId = masters[7].Id, ServiceId = services[4].Id },
                new MasterService { MasterId = masters[7].Id, ServiceId = services[7].Id }
            );

            foreach (var master in masters)
            {
                for (int day = 1; day <= 6; day++)
                {
                    context.MasterSchedules.Add(new MasterSchedule
                    {
                        MasterId = master.Id,
                        DayOfWeek = day,
                        StartTime = new TimeSpan(9, 0, 0),
                        EndTime = new TimeSpan(19, 0, 0),
                        IsWorking = true
                    });
                }
                context.MasterSchedules.Add(new MasterSchedule
                {
                    MasterId = master.Id,
                    DayOfWeek = 7,
                    StartTime = TimeSpan.Zero,
                    EndTime = TimeSpan.Zero,
                    IsWorking = false
                });
            }

            await context.SaveChangesAsync();
        }

        if (!context.Clients.Any())
        {
            context.Clients.AddRange(
                new Client { FirstName = "\u041C\u0430\u0440\u0438\u044F", LastName = "\u0418\u0432\u0430\u043D\u043E\u0432\u0430", Phone = "+375 (29) 111-22-33", Email = "maria.ivanova@mail.ru", DateOfBirth = new DateTime(1995, 3, 15) },
                new Client { FirstName = "\u0410\u043B\u0435\u043A\u0441\u0435\u0439", LastName = "\u0421\u043C\u0438\u0440\u043D\u043E\u0432", Phone = "+375 (33) 444-55-66", Email = "aleksey.smirnov@gmail.com", DateOfBirth = new DateTime(1988, 7, 22) },
                new Client { FirstName = "\u0415\u043A\u0430\u0442\u0435\u0440\u0438\u043D\u0430", LastName = "\u041F\u043E\u043F\u043E\u0432\u0430", Phone = "+375 (25) 777-88-99", Email = "ekaterina.popova@mail.ru", DateOfBirth = new DateTime(2001, 11, 8) },
                new Client { FirstName = "\u0414\u043C\u0438\u0442\u0440\u0438\u0439", LastName = "\u041A\u043E\u0437\u043B\u043E\u0432", Phone = "+375 (29) 000-11-22", Email = "dmitriy.kozlov@yandex.ru", DateOfBirth = new DateTime(1992, 1, 30) },
                new Client { FirstName = "\u0410\u043D\u043D\u0430", LastName = "\u041C\u043E\u0440\u043E\u0437\u043E\u0432\u0430", Phone = "+375 (44) 333-44-55", Email = "anna.morozova@gmail.com", DateOfBirth = new DateTime(1998, 5, 17) }
            );
            await context.SaveChangesAsync();
        }

        if (!context.Users.Any(u => u.Email != "admin@relaxmassage.by"))
        {
            var clientUsersData = new (string Email, string FirstName, string LastName)[]
            {
                ("maria@test.by", "\u041C\u0430\u0440\u0438\u044F", "\u0418\u0432\u0430\u043D\u043E\u0432\u0430"),
                ("aleksey@test.by", "\u0410\u043B\u0435\u043A\u0441\u0435\u0439", "\u0421\u043C\u0438\u0440\u043D\u043E\u0432"),
                ("ekaterina@test.by", "\u0415\u043A\u0430\u0442\u0435\u0440\u0438\u043D\u0430", "\u041F\u043E\u043F\u043E\u0432\u0430"),
                ("dmitriy@test.by", "\u0414\u043C\u0438\u0442\u0440\u0438\u0439", "\u041A\u043E\u0437\u043B\u043E\u0432"),
                ("anna@test.by", "\u0410\u043D\u043D\u0430", "\u041C\u043E\u0440\u043E\u0437\u043E\u0432\u0430")
            };

            var createdUsers = new List<ApplicationUser>();
            foreach (var cu in clientUsersData)
            {
                var user = new ApplicationUser
                {
                    UserName = cu.Email,
                    Email = cu.Email,
                    FirstName = cu.FirstName,
                    LastName = cu.LastName,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(user, "Client123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Client");
                    createdUsers.Add(user);
                }
            }

            if (createdUsers.Count >= 5 && !context.Appointments.Any())
            {
                var services = context.Services.ToList();
                var masters = context.Masters.ToList();

                context.Appointments.AddRange(
                    new Appointment { ClientId = createdUsers[0].Id, ServiceId = services[0].Id, MasterId = masters[0].Id, AppointmentDate = DateTime.Today.AddDays(1), AppointmentTime = new TimeSpan(10, 0, 0), Status = AppointmentStatus.New, Comment = "\u041F\u0435\u0440\u0432\u044B\u0439 \u0432\u0438\u0437\u0438\u0442" },
                    new Appointment { ClientId = createdUsers[1].Id, ServiceId = services[2].Id, MasterId = masters[2].Id, AppointmentDate = DateTime.Today.AddDays(2), AppointmentTime = new TimeSpan(14, 0, 0), Status = AppointmentStatus.Confirmed, Comment = "\u0425\u043E\u0447\u0443 \u0430\u043D\u0442\u0438\u0446\u0435\u043B\u043B\u044E\u043B\u0438\u0442\u043D\u044B\u0439" },
                    new Appointment { ClientId = createdUsers[2].Id, ServiceId = services[3].Id, MasterId = masters[4].Id, AppointmentDate = DateTime.Today.AddDays(3), AppointmentTime = new TimeSpan(11, 0, 0), Status = AppointmentStatus.New },
                    new Appointment { ClientId = createdUsers[3].Id, ServiceId = services[4].Id, MasterId = masters[3].Id, AppointmentDate = DateTime.Today.AddDays(-5), AppointmentTime = new TimeSpan(16, 0, 0), Status = AppointmentStatus.Completed, Comment = "\u0411\u043E\u043B\u044C \u0432 \u0441\u043F\u0438\u043D\u0435" },
                    new Appointment { ClientId = createdUsers[4].Id, ServiceId = services[7].Id, MasterId = masters[4].Id, AppointmentDate = DateTime.Today.AddDays(-2), AppointmentTime = new TimeSpan(13, 0, 0), Status = AppointmentStatus.Cancelled, Comment = "\u041D\u0435 \u0441\u043C\u043E\u0433 \u043F\u0440\u0438\u0439\u0442\u0438" }
                );
                await context.SaveChangesAsync();

                context.Reviews.AddRange(
                    new Review { ClientId = createdUsers[3].Id, MasterId = masters[0].Id, ServiceId = services[0].Id, Rating = 5, Comment = "\u041E\u0442\u043B\u0438\u0447\u043D\u044B\u0439 \u043C\u0430\u0441\u0441\u0430\u0436! \u0421\u043F\u0438\u043D\u0430 \u043F\u0435\u0440\u0435\u0441\u0442\u0430\u043B\u0430 \u0431\u043E\u043B\u0435\u0442\u044C \u0443\u0436\u0435 \u043F\u043E\u0441\u043B\u0435 \u043F\u0435\u0440\u0432\u043E\u0433\u043E \u0441\u0435\u0430\u043D\u0441\u0430.", IsApproved = true },
                    new Review { ClientId = createdUsers[0].Id, MasterId = masters[4].Id, ServiceId = services[3].Id, Rating = 4, Comment = "\u041E\u0447\u0435\u043D\u044C \u0440\u0430\u0441\u0441\u043B\u0430\u0431\u043B\u044F\u044E\u0449\u0430\u044F \u043F\u0440\u043E\u0446\u0435\u0434\u0443\u0440\u0430, \u043F\u0440\u0438\u044F\u0442\u043D\u0430\u044F \u0430\u0442\u043C\u043E\u0441\u0444\u0435\u0440\u0430 \u0432 \u0441\u0430\u043B\u043E\u043D\u0435.", IsApproved = true },
                    new Review { ClientId = createdUsers[1].Id, MasterId = masters[2].Id, ServiceId = services[2].Id, Rating = 5, Comment = "\u0410\u043D\u0442\u0438\u0446\u0435\u043B\u043B\u044E\u043B\u0438\u0442\u043D\u044B\u0439 \u043C\u0430\u0441\u0441\u0430\u0436 \u0434\u0430\u043B \u0437\u0430\u043C\u0435\u0442\u043D\u044B\u0439 \u0440\u0435\u0437\u0443\u043B\u044C\u0442\u0430\u0442. \u0420\u0435\u043A\u043E\u043C\u0435\u043D\u0434\u0443\u044E!", IsApproved = false },
                    new Review { ClientId = createdUsers[2].Id, MasterId = masters[3].Id, ServiceId = services[4].Id, Rating = 4, Comment = "\u0422\u043E\u0447\u0435\u0447\u043D\u044B\u0439 \u043C\u0430\u0441\u0441\u0430\u0436 \u043F\u043E\u043C\u043E\u0433 \u0441 \u0433\u043E\u043B\u043E\u0432\u043D\u043E\u0439 \u0431\u043E\u043B\u044C\u044E. \u041C\u0430\u0441\u0442\u0435\u0440 \u043E\u0447\u0435\u043D\u044C \u0432\u043D\u0438\u043C\u0430\u0442\u0435\u043B\u044C\u043D\u044B\u0439.", IsApproved = true },
                    new Review { ClientId = createdUsers[4].Id, MasterId = masters[4].Id, ServiceId = services[7].Id, Rating = 5, Comment = "SPA-\u043F\u0440\u043E\u0433\u0440\u0430\u043C\u043C\u0430 \u2014 \u043B\u0443\u0447\u0448\u0438\u0439 \u043F\u043E\u0434\u0430\u0440\u043E\u043A! \u041F\u043E\u043B\u043D\u043E\u0441\u0442\u044C\u044E \u0440\u0430\u0441\u0441\u043B\u0430\u0431\u0438\u043B\u0430\u0441\u044C.", IsApproved = true }
                );
                await context.SaveChangesAsync();
            }
        }

        var masterAccounts = new (string Email, string FirstName, string LastName)[]
        {
            ("ivanov@relaxmassage.by", "\u0418\u0432\u0430\u043D", "\u0418\u0432\u0430\u043D\u043E\u0432"),
            ("petrov@relaxmassage.by", "\u0414\u043C\u0438\u0442\u0440\u0438\u0439", "\u041F\u0435\u0442\u0440\u043E\u0432"),
            ("sidorova@relaxmassage.by", "\u0415\u043B\u0435\u043D\u0430", "\u0421\u0438\u0434\u043E\u0440\u043E\u0432\u0430"),
            ("kozlov@relaxmassage.by", "\u0421\u0435\u0440\u0433\u0435\u0439", "\u041A\u043E\u0437\u043B\u043E\u0432"),
            ("morozova@relaxmassage.by", "\u041E\u043B\u044C\u0433\u0430", "\u041C\u043E\u0440\u043E\u0437\u043E\u0432\u0430"),
            ("novikova@relaxmassage.by", "\u0422\u0430\u0442\u044C\u044F\u043D\u0430", "\u041D\u043E\u0432\u0438\u043A\u043E\u0432\u0430"),
            ("belov@relaxmassage.by", "\u0410\u043B\u0435\u043A\u0441\u0435\u0439", "\u0411\u0435\u043B\u043E\u0432"),
            ("kozlova@relaxmassage.by", "\u0414\u0430\u0440\u044C\u044F", "\u041A\u043E\u0437\u043B\u043E\u0432\u0430")
        };

        var mastersList = context.Masters.OrderBy(m => m.Id).ToList();
        foreach (var ma in masterAccounts)
        {
            if (await userManager.FindByEmailAsync(ma.Email) == null)
            {
                var user = new ApplicationUser
                {
                    UserName = ma.Email,
                    Email = ma.Email,
                    FirstName = ma.FirstName,
                    LastName = ma.LastName,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(user, "Master123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Master");
                }
            }
        }

        foreach (var ma in masterAccounts)
        {
            var user = await userManager.FindByEmailAsync(ma.Email);
            if (user != null)
            {
                var master = mastersList.FirstOrDefault(m => m.FullName.Contains(ma.FirstName) && m.FullName.Contains(ma.LastName));
                if (master != null && master.UserId == null)
                {
                    master.UserId = user.Id;
                }
            }
        }
        await context.SaveChangesAsync();

        // Fix old schedules that used DayOfWeek 0-6 instead of 1-7
        var oldSchedules = context.MasterSchedules.Where(s => s.DayOfWeek == 0).ToList();
        if (oldSchedules.Any())
        {
            foreach (var s in oldSchedules)
            {
                context.MasterSchedules.Remove(s);
            }
            await context.SaveChangesAsync();
        }
    }
}