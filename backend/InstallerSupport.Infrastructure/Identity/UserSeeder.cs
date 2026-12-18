using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using InstallerSupport.Domain.Entities;
using InstallerSupport.Infrastructure.Data;

namespace InstallerSupport.Infrastructure.Identity;

public static class UserSeeder
{
    public static async Task SeedUsersAsync(
        AppDbContext context,
        UserManager<ApplicationUser> userManager,
        string password)
    {
        if (!await context.Companies.AnyAsync())
        {
            context.Companies.AddRange(
                new Company { Name = "Elinstallation AB" },
                new Company { Name = "Nordic El AB" }
            );

            await context.SaveChangesAsync();
        }

        var company1 = await context.Companies
            .FirstAsync(c => c.Name == "Elinstallation AB");

        var company2 = await context.Companies
            .FirstAsync(c => c.Name == "Nordic El AB");

        var users = new[]
        {
            new User
            {
                FullName = "Elektriker 1",
                Email = "elektriker@example.com",
                Role = "Elektriker",
                CompanyId = company1.CompanyId
            },
            new User
            {
                FullName = "Elektriker 2",
                Email = "elektriker2@example.com",
                Role = "Elektriker",
                CompanyId = company2.CompanyId
            },
            new User
            {
                FullName = "Support",
                Email = "support@example.com",
                Role = "Support"
            },
                        new User
            {
                FullName = "Support 2",
                Email = "support2@example.com",
                Role = "Support"
            },
            new User
            {
                FullName = "Kvalitet",
                Email = "kvalitet@example.com",
                Role = "Kvalitet"
            }
        };

        foreach (var user in users)
        {
            var domainUser = await context.DomainUsers
                .FirstOrDefaultAsync(u => u.Email == user.Email);

            if (domainUser == null)
            {
                context.DomainUsers.Add(user);
                await context.SaveChangesAsync();
                domainUser = user;
            }

            var identityUser = await userManager
                .FindByEmailAsync(user.Email);

            if (identityUser == null)
            {
                identityUser = new ApplicationUser
                {
                    UserName = user.Email,
                    Email = user.Email,
                    UserId = domainUser.UserId,
                    EmailConfirmed = true
                };

                var result = await userManager
                    .CreateAsync(identityUser, password);

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Could not create user: {user.Email}");
                }
            }

            if (!await userManager.IsInRoleAsync(
                identityUser, user.Role))
            {
                var result = await userManager
                    .AddToRoleAsync(identityUser, user.Role);

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Could not assign role: {user.Role}");
                }
            }
        }
    }
}