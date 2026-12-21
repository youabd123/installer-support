using System.Net;
using System.Net.Http.Json;
using InstallerSupport.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace InstallerSupport.IntegrationTests;

public class LockoutTests
{
    private const string CorrectPassword = "Test1234!Aa";

    [Fact]
    public async Task Account_IsLockedAfterFiveFailedLogins_EvenWithCorrectPassword()
    {
        await using var factory = new TestApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });
        await using var scope = factory.Services.CreateAsyncScope();
        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        await CreateUserAsync(userManager, "last@example.test");
        await CreateUserAsync(userManager, "other@example.test");

        for (var attempt = 1; attempt <= 5; attempt++)
        {
            using var wrong = await client.PostAsJsonAsync("/api/auth/login",
                new { email = "last@example.test", password = "FelLosenord1!" });
            Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);
        }

        using var lockedOut = await client.PostAsJsonAsync("/api/auth/login",
            new { email = "last@example.test", password = CorrectPassword });
        using var otherUser = await client.PostAsJsonAsync("/api/auth/login",
            new { email = "other@example.test", password = CorrectPassword });

        Assert.Equal(HttpStatusCode.Unauthorized, lockedOut.StatusCode);
        Assert.Equal(HttpStatusCode.OK, otherUser.StatusCode);
    }

    private static async Task CreateUserAsync(
        UserManager<ApplicationUser> userManager, string email)
    {
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            UserId = 1
        };

        var result = await userManager.CreateAsync(user, CorrectPassword);
        Assert.True(result.Succeeded);
    }
}