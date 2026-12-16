using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using InstallerSupport.Application.Interfaces;
using InstallerSupport.Domain.Entities;
using InstallerSupport.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace InstallerSupport.IntegrationTests;

public class CaseAuthorizationTests
{
    [Fact]
    public async Task Electrician_CannotReadOrCommentOnAnotherCompanysCase()
    {
        await using var factory = new TestApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        db.AddRange(
            new Company { CompanyId = 1, Name = "Företag A" },
            new Company { CompanyId = 2, Name = "Företag B" },
            new User { UserId = 1, CompanyId = 1, Role = "Elektriker" },
            new User { UserId = 2, CompanyId = 2, Role = "Elektriker" },
            new Installation { InstallationId = 1, CompanyId = 1 },
            new Installation { InstallationId = 2, CompanyId = 2 },
            new SupportCase { SupportCaseId = 1, InstallationId = 1, CreatedByUserId = 1 },
            new SupportCase { SupportCaseId = 2, InstallationId = 2, CreatedByUserId = 2 });
        await db.SaveChangesAsync();

        var tokenService = scope.ServiceProvider.GetRequiredService<ITokenService>();
        var token = tokenService.GenerateToken(1, "electrician@example.test", ["Elektriker"]);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var ownCase = await client.GetAsync("/api/cases/1");
        using var otherCase = await client.GetAsync("/api/cases/2");
        using var comment = await client.PostAsJsonAsync(
            "/api/cases/2/comments",
            new { message = "Testkommentar från företag A." });

        Assert.Equal(HttpStatusCode.OK, ownCase.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherCase.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, comment.StatusCode);
        Assert.False(await db.Comments.AnyAsync(row => row.SupportCaseId == 2));
    }
    [Fact]
    public async Task Electrician_CannotChangeCaseStatus()
    {
        await using var factory = new TestApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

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
                Status = "Ny"
            });
        await db.SaveChangesAsync();

        var tokenService = scope.ServiceProvider.GetRequiredService<ITokenService>();
        var token = tokenService.GenerateToken(1, "electrician@example.test", ["Elektriker"]);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await client.PatchAsJsonAsync(
            "/api/cases/1/status",
            new { status = "Hanteras" });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);

        var savedCase = await db.SupportCases.AsNoTracking()
            .SingleAsync(row => row.SupportCaseId == 1);
        Assert.Equal("Ny", savedCase.Status);
    }
}