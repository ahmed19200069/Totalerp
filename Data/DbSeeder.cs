using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TotalERP.Models;

namespace TotalERP.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        await context.Database.MigrateAsync();

        // Seed roles
        string[] roles = ["Admin", "Manager", "Employee"];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // Seed default admin user
        const string adminEmail = "admin@totalerp.com";
        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FirstName = "System",
                LastName = "Admin",
                EmailConfirmed = true,
                HireDate = DateTime.UtcNow,
                IsActive = true
            };
            var result = await userManager.CreateAsync(admin, "Admin@123456");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }

        // Seed a default Job if none exist
        if (!await context.Jobs.AnyAsync())
        {
            context.Jobs.Add(new Job { Name = "General", Description = "Default job position" });
            await context.SaveChangesAsync();
        }

        // Seed a default Department if none exist
        if (!await context.Departments.AnyAsync())
        {
            context.Departments.Add(new Department { Name = "General", Description = "Default department" });
            await context.SaveChangesAsync();
        }
    }
}
