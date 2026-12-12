using Microsoft.AspNetCore.Identity;

namespace InstallerSupport.Infrastructure.Identity;

public static class RoleSeeder
{
    public static async Task SeedRolesAsync(
        RoleManager<IdentityRole<int>> roleManager)
    {
        string[] roles = { "Elektriker", "Support", "Kvalitet" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(
                    new IdentityRole<int>(role));

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Could not create role: {role}");
                }
            }
        }
    }
}