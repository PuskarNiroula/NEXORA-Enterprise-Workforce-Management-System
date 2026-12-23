
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NEXORA.Domain.Entities;
using NEXORA.Infrastructure.Models;

namespace NEXORA.Infrastructure.Data.Seeder;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        await context.Database.MigrateAsync();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<User>>();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<RoleDbModel>>();

        const string roleName = "SuperAdmin";
        const string username = "SuperAdmin";
        const string password = "Super@Admin.123";

        if (!await roleManager.RoleExistsAsync(roleName))
        {
            await roleManager.CreateAsync(
                new RoleDbModel
                {
                    Name = roleName
                }
            );
        }

        var user = await userManager.FindByNameAsync(username);

        if (user == null)
        {
            user = new User
            {
                UserName = username,
                FullName = "Super Administrator",
                Email = "superadmin@nexora.local",
                EmailConfirmed = true,
                IsActive = true,
                MustChangePassword = true,
                CreatedAt = DateTimeOffset.UtcNow
            };

            var result = await userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                throw new Exception(
                    string.Join(", ", result.Errors.Select(x => x.Description))
                );
            }
        }

        if (!await userManager.IsInRoleAsync(user, roleName))
        {
            await userManager.AddToRoleAsync(user, roleName);
        }

        await SeedUsersAsync(userManager);

        await DepartmentSeeder.SeedAsync(context);
    }

    private static async Task SeedUsersAsync(UserManager<User> userManager)
    {
        var users = new List<User>
        {
            new()
            {
                UserName = "john.doe",
                FullName = "John Doe",
                Email = "john.doe@nexora.local",
                EmailConfirmed = true,
                IsActive = true,
                MustChangePassword = true,
                CreatedAt = DateTimeOffset.UtcNow
            },
            new()
            {
                UserName = "jane.smith",
                FullName = "Jane Smith",
                Email = "jane.smith@nexora.local",
                EmailConfirmed = true,
                IsActive = true,
                MustChangePassword = true,
                CreatedAt = DateTimeOffset.UtcNow
            },
            new()
            {
                UserName = "alex.wilson",
                FullName = "Alex Wilson",
                Email = "alex.wilson@nexora.local",
                EmailConfirmed = true,
                IsActive = true,
                MustChangePassword = true,
                CreatedAt = DateTimeOffset.UtcNow
            },
            new()
            {
                UserName = "sarah.johnson",
                FullName = "Sarah Johnson",
                Email = "sarah.johnson@nexora.local",
                EmailConfirmed = true,
                IsActive = true,
                MustChangePassword = true,
                CreatedAt = DateTimeOffset.UtcNow
            },
            new()
            {
                UserName = "david.brown",
                FullName = "David Brown",
                Email = "david.brown@nexora.local",
                EmailConfirmed = true,
                IsActive = true,
                MustChangePassword = true,
                CreatedAt = DateTimeOffset.UtcNow
            },
            new()
            {
                UserName = "emma.davis",
                FullName = "Emma Davis",
                Email = "emma.davis@nexora.local",
                EmailConfirmed = true,
                IsActive = true,
                MustChangePassword = true,
                CreatedAt = DateTimeOffset.UtcNow
            },
            new()
            {
                UserName = "michael.clark",
                FullName = "Michael Clark",
                Email = "michael.clark@nexora.local",
                EmailConfirmed = true,
                IsActive = true,
                MustChangePassword = true,
                CreatedAt = DateTimeOffset.UtcNow
            },
            new()
            {
                UserName = "olivia.miller",
                FullName = "Olivia Miller",
                Email = "olivia.miller@nexora.local",
                EmailConfirmed = true,
                IsActive = true,
                MustChangePassword = true,
                CreatedAt = DateTimeOffset.UtcNow
            },
            new()
            {
                UserName = "daniel.moore",
                FullName = "Daniel Moore",
                Email = "daniel.moore@nexora.local",
                EmailConfirmed = true,
                IsActive = true,
                MustChangePassword = true,
                CreatedAt = DateTimeOffset.UtcNow
            },
            new()
            {
                UserName = "sophia.taylor",
                FullName = "Sophia Taylor",
                Email = "sophia.taylor@nexora.local",
                EmailConfirmed = true,
                IsActive = true,
                MustChangePassword = true,
                CreatedAt = DateTimeOffset.UtcNow
            }
        };

        foreach (var sampleUser in users)
        {
            var existingUser = await userManager.FindByNameAsync(
                sampleUser.UserName!
            );

            if (existingUser != null)
                continue;

            var result = await userManager.CreateAsync(
                sampleUser,
                "User@12345"
            );

            if (!result.Succeeded)
            {
                throw new Exception(
                    string.Join(", ", result.Errors.Select(x => x.Description))
                );
            }
        }
    }
}
