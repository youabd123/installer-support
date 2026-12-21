using System.Net;
using System.Net.Http.Headers;
using InstallerSupport.Application.Interfaces;
using InstallerSupport.Domain.Entities;
using InstallerSupport.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace InstallerSupport.IntegrationTests;

public class CaseWorkflowTests
{
    [Fact]
    public async Task Electrician_CannotTransferCase()
    {
        await using var factory = new TestApiFactory();
        using var client = CreateClient(factory);
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        db.AddRange(
            new Company { CompanyId = 1, Name = "Testbolag" },
            new User { UserId = 1, CompanyId = 1, Role = "Elektriker" },
            new User { UserId = 2, Role = "Support" },
            new Installation { InstallationId = 1, CompanyId = 1 },
            new SupportCase
            {
                SupportCaseId = 1,
                InstallationId = 1,
                CreatedByUserId = 1,
                Status = "Hanteras"
            });
        await db.SaveChangesAsync();
        Authenticate(client, scope.ServiceProvider, 1, "Elektriker");

        using var response = await client.PatchAsync(
            "/api/cases/1/transfer?assignedToUserId=2", null);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var savedCase = await db.SupportCases.AsNoTracking()
            .SingleAsync(c => c.SupportCaseId == 1);
        Assert.Null(savedCase.AssignedToUserId);
    }

    [Fact]
    public async Task Support_CannotTransferCaseToNonSupportUser()
    {
        await using var factory = new TestApiFactory();
        using var client = CreateClient(factory);
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        db.AddRange(
            new Company { CompanyId = 1, Name = "Testbolag" },
            new User { UserId = 1, CompanyId = 1, Role = "Elektriker" },
            new User { UserId = 2, Role = "Support" },
            new Installation { InstallationId = 1, CompanyId = 1 },
            new SupportCase
            {
                SupportCaseId = 1,
                InstallationId = 1,
                CreatedByUserId = 1,
                Status = "Hanteras"
            });
        await db.SaveChangesAsync();
        Authenticate(client, scope.ServiceProvider, 2, "Support");

        using var response = await client.PatchAsync(
            "/api/cases/1/transfer?assignedToUserId=1", null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var savedCase = await db.SupportCases.AsNoTracking()
            .SingleAsync(c => c.SupportCaseId == 1);
        Assert.Null(savedCase.AssignedToUserId);
    }

    [Fact]
    public async Task Support_CanTransferOpenCaseToColleague()
    {
        await using var factory = new TestApiFactory();
        using var client = CreateClient(factory);
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        db.AddRange(
            new Company { CompanyId = 1, Name = "Testbolag" },
            new User { UserId = 1, CompanyId = 1, Role = "Elektriker" },
            new User { UserId = 2, Role = "Support" },
            new User { UserId = 3, Role = "Support" },
            new Installation { InstallationId = 1, CompanyId = 1 },
            new SupportCase
            {
                SupportCaseId = 1,
                InstallationId = 1,
                CreatedByUserId = 1,
                Status = "Hanteras"
            });
        await db.SaveChangesAsync();
        Authenticate(client, scope.ServiceProvider, 2, "Support");

        using var response = await client.PatchAsync(
            "/api/cases/1/transfer?assignedToUserId=3", null);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var savedCase = await db.SupportCases.AsNoTracking()
            .SingleAsync(c => c.SupportCaseId == 1);
        Assert.Equal(3, savedCase.AssignedToUserId);
    }

    [Fact]
    public async Task Electrician_CannotRequestReopen_WhenClosedMoreThan30DaysAgo()
    {
        await using var factory = new TestApiFactory();
        using var client = CreateClient(factory);
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        db.AddRange(
            new Company { CompanyId = 1, Name = "Testbolag" },
            new User { UserId = 1, CompanyId = 1, Role = "Elektriker" },
            new Installation { InstallationId = 1, CompanyId = 1 },
            new SupportCase
            {
                SupportCaseId = 1,
                InstallationId = 1,
                CreatedByUserId = 1,
                Status = "Avslutad",
                ClosedAt = DateTime.UtcNow.AddDays(-40)
            });
        await db.SaveChangesAsync();
        Authenticate(client, scope.ServiceProvider, 1, "Elektriker");

        using var response = await client.PostAsync(
            "/api/cases/1/reopen-request", null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var savedCase = await db.SupportCases.AsNoTracking()
            .SingleAsync(c => c.SupportCaseId == 1);
        Assert.False(savedCase.ReopenRequest);
    }

    [Fact]
    public async Task Electrician_CannotRequestReopen_ForOtherCompanysCase()
    {
        await using var factory = new TestApiFactory();
        using var client = CreateClient(factory);
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        db.AddRange(
            new Company { CompanyId = 1, Name = "Företag A" },
            new Company { CompanyId = 2, Name = "Företag B" },
            new User { UserId = 1, CompanyId = 1, Role = "Elektriker" },
            new User { UserId = 2, CompanyId = 2, Role = "Elektriker" },
            new Installation { InstallationId = 2, CompanyId = 2 },
            new SupportCase
            {
                SupportCaseId = 1,
                InstallationId = 2,
                CreatedByUserId = 2,
                Status = "Avslutad",
                ClosedAt = DateTime.UtcNow.AddDays(-8)
            });
        await db.SaveChangesAsync();
        Authenticate(client, scope.ServiceProvider, 1, "Elektriker");

        using var response = await client.PostAsync(
            "/api/cases/1/reopen-request", null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var savedCase = await db.SupportCases.AsNoTracking()
            .SingleAsync(c => c.SupportCaseId == 1);
        Assert.False(savedCase.ReopenRequest);
    }

    [Fact]
    public async Task ReopenFlow_WithinThirtyDays_ReopensCase()
    {
        await using var factory = new TestApiFactory();
        using var client = CreateClient(factory);
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        db.AddRange(
            new Company { CompanyId = 1, Name = "Testbolag" },
            new User { UserId = 1, CompanyId = 1, Role = "Elektriker" },
            new User { UserId = 2, Role = "Support" },
            new Installation { InstallationId = 1, CompanyId = 1 },
            new SupportCase
            {
                SupportCaseId = 1,
                InstallationId = 1,
                CreatedByUserId = 1,
                Status = "Avslutad",
                ClosedAt = DateTime.UtcNow.AddDays(-8)
            });
        await db.SaveChangesAsync();

        Authenticate(client, scope.ServiceProvider, 1, "Elektriker");
        using var requestResponse = await client.PostAsync(
            "/api/cases/1/reopen-request", null);

        Authenticate(client, scope.ServiceProvider, 2, "Support");
        using var reopenResponse = await client.PostAsync(
            "/api/cases/1/reopen", null);

        Assert.Equal(HttpStatusCode.NoContent, requestResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, reopenResponse.StatusCode);
        var savedCase = await db.SupportCases.AsNoTracking()
            .SingleAsync(c => c.SupportCaseId == 1);
        Assert.Equal("Hanteras", savedCase.Status);
        Assert.False(savedCase.ReopenRequest);
        Assert.Null(savedCase.ClosedAt);
    }

    private static HttpClient CreateClient(TestApiFactory factory) =>
        factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

    private static void Authenticate(
        HttpClient client, IServiceProvider services, int userId, string role)
    {
        var tokenService = services.GetRequiredService<ITokenService>();
        var token = tokenService.GenerateToken(
            userId, $"user{userId}@example.test", [role]);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }
}