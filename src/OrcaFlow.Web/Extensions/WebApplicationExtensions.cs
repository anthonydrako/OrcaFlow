using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OrcaFlow.Domain.Enums;
using OrcaFlow.Infrastructure.Data;
using OrcaFlow.Infrastructure.Identity;

namespace OrcaFlow.Web.Extensions;

public static class WebApplicationExtensions
{
    public static async Task MigrateAndSeedAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await db.Database.MigrateAsync();

        // Seed roles
        foreach (var role in Enum.GetNames<UserRole>())
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // Seed admin user
        const string adminEmail = "admin@orcaflow.com";
        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new AppUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "Administrador",
                Role = UserRole.Admin,
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(admin, "Admin@123456");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, UserRole.Admin.ToString());
        }

        // Seed demo seller
        const string sellerEmail = "vendedor@orcaflow.com";
        if (await userManager.FindByEmailAsync(sellerEmail) is null)
        {
            var seller = new AppUser
            {
                UserName = sellerEmail,
                Email = sellerEmail,
                FullName = "Vendedor Demo",
                Role = UserRole.Seller,
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(seller, "Seller@123456");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(seller, UserRole.Seller.ToString());
        }
    }
}