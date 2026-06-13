using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyOnlineShop.Models;

namespace MyOnlineShop.Data;

public static class DbSeeder
{
    public static async Task SeedAdminAsync(IServiceProvider services)
    {
        var logger = services.GetRequiredService<ILogger<AppDbContext>>();

        // retry تا ۵ بار با فاصله ۲ ثانیه
        for (int attempt = 1; attempt <= 5; attempt++)
        {
            try
            {
                var db = services.GetRequiredService<AppDbContext>();
                await db.Database.MigrateAsync();

                var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = services.GetRequiredService<UserManager<AppUser>>();

                if (!await roleManager.RoleExistsAsync("Admin"))
                    await roleManager.CreateAsync(new IdentityRole("Admin"));

                if (!await roleManager.RoleExistsAsync("Customer"))
                    await roleManager.CreateAsync(new IdentityRole("Customer"));

                const string adminEmail = "admin@shop.com";
                const string adminPassword = "Admin@123";

                var admin = await userManager.FindByEmailAsync(adminEmail);
                if (admin == null)
                {
                    admin = new AppUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        FullName = "مدیر سیستم",
                        EmailConfirmed = true
                    };
                    await userManager.CreateAsync(admin, adminPassword);
                }

                if (!await userManager.IsInRoleAsync(admin, "Admin"))
                    await userManager.AddToRoleAsync(admin, "Admin");

                logger.LogInformation("Database seeded successfully.");
                return;
            }
            catch (Exception ex) when (attempt < 5)
            {
                logger.LogWarning("Seed attempt {Attempt} failed: {Message}. Retrying in 2s...", attempt, ex.Message);
                await Task.Delay(2000);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Database seeding failed after 5 attempts.");
            }
        }
    }
}
