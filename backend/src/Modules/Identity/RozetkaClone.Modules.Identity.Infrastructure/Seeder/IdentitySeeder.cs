using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RozetkaClone.Modules.Identity.Domain.Entities;
using RozetkaClone.Modules.Identity.Domain.Enums;
using RozetkaClone.Modules.Identity.Infrastructure.Persistence;
using RozetkaClone.Modules.Identity.Infrastructure.Identity;

namespace RozetkaClone.Modules.Identity.Infrastructure.Seeder;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        await dbContext.Database.MigrateAsync();

        foreach (var roleName in Enum.GetNames<UserRole>())
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
            }
        }

        const string adminEmail = "admin@rozetka.local";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser is null)
        {
            adminUser = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                CreatedAt = DateTime.UtcNow
            };

            var createResult = await userManager.CreateAsync(adminUser, "Admin123!");
            if (createResult.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, nameof(UserRole.SuperAdmin));

                var adminProfile = new UserProfile
                {
                    Id = Guid.NewGuid(),
                    IdentityUserId = adminUser.Id,
                    FirstName = "Super",
                    LastName = "Admin",
                    IsStaff = true,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                await dbContext.UserProfiles.AddAsync(adminProfile);
                await dbContext.SaveChangesAsync();
            }
        }
    }
}
