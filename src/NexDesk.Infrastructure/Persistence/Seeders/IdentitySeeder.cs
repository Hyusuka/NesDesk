namespace NexDesk.Infrastructure.Persistence.Seeders;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NexDesk.Contracts.Constants;
using NexDesk.Domain.Identity.Entities;

/// <summary>
/// Seeds default roles and the initial SystemAdmin user.
/// </summary>
public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var logger = serviceProvider.GetRequiredService<ILogger<NexDeskDbContext>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // Seed Roles
        var roles = new[]
        {
            (Name: Roles.SystemAdmin,  Description: "Full system administrator"),
            (Name: Roles.TenantAdmin,  Description: "Tenant administrator"),
            (Name: Roles.Manager,      Description: "Department manager"),
            (Name: Roles.Agent,        Description: "Support agent / employee"),
            (Name: Roles.Employee,     Description: "Standard employee"),
        };

        foreach (var (name, description) in roles)
        {
            if (!await roleManager.RoleExistsAsync(name))
            {
                var role = new ApplicationRole
                {
                    Name = name,
                    Description = description,
                    IsSystemRole = true,
                    CreatedAt = DateTime.UtcNow
                };
                var result = await roleManager.CreateAsync(role);
                if (result.Succeeded)
                {
                    logger.LogInformation("Seeded role: {RoleName}", name);
                }
                else
                {
                    logger.LogWarning("Failed to seed role {RoleName}: {Errors}", name,
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }

        // Seed Default Admin User
        const string adminEmail = "admin@nexdesk.com";
        const string adminUsername = "admin";
        const string adminPassword = "Admin@123456"; // Should be changed on first login

        if (await userManager.FindByNameAsync(adminUsername) is null)
        {
            var adminUser = new ApplicationUser
            {
                FirstName = "System",
                LastName = "Admin",
                Email = adminEmail,
                UserName = adminUsername,
                EmailConfirmed = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(adminUser, adminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, Roles.SystemAdmin);
                logger.LogInformation("Seeded default admin user: {AdminUsername}", adminUsername);
            }
            else
            {
                logger.LogWarning("Failed to seed admin user: {Errors}",
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }
    }
}
