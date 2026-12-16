using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using InstallerSupport.Application.DTOs;
using InstallerSupport.Application.Interfaces;
using InstallerSupport.Domain.Entities;
using InstallerSupport.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace InstallerSupport.IntegrationTests;

public class ProductStatisticsTests
{
    [Fact]
    public async Task GetProducts_GroupsCasesByModelAndFirmware()
    {
        await using var factory = new TestApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        db.AddRange(
            new Company { CompanyId = 1, Name = "Testbolag" },
            new User { UserId = 1, CompanyId = 1, Role = "Elektriker" },
            new Installation { InstallationId = 1, CompanyId = 1, Alias = "Installation A" },
            new Installation { InstallationId = 2, CompanyId = 1, Alias = "Installation B" },
            new Product { ProductId = 1, Model = "TEST-DIM", FirmwareVersion = "1.0.0" },
            new InstallationProduct { InstallationProductId = 1, InstallationId = 1, ProductId = 1 },
            new InstallationProduct { InstallationProductId = 2, InstallationId = 2, ProductId = 1 },
            new SupportCase { CreatedByUserId = 1, InstallationId = 1, InstallationProductId = 1 },
            new SupportCase { CreatedByUserId = 1, InstallationId = 2, InstallationProductId = 2 });
        await db.SaveChangesAsync();

        var tokenService = scope.ServiceProvider.GetRequiredService<ITokenService>();
        var token = tokenService.GenerateToken(2, "quality@example.test", ["Kvalitet"]);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await client.GetAsync("/api/statistics/products");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var statistics = await response.Content.ReadFromJsonAsync<List<ProductStatisticsResponse>>();
        var row = Assert.Single(Assert.IsType<List<ProductStatisticsResponse>>(statistics));
        Assert.Equal("TEST-DIM", row.Model);
        Assert.Equal("1.0.0", row.FirmwareVersion);
        Assert.Equal(2, row.CaseCount);
    }
    [Fact]
    public async Task GetProducts_WithoutLogin_ReturnsUnauthorized()
    {
        await using var factory = new TestApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

        using var response = await client.GetAsync("/api/statistics/products");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    [Fact]
    public async Task GetProducts_AsElectrician_ReturnsForbidden()
    {
        await using var factory = new TestApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

        using var scope = factory.Services.CreateScope();
        var tokenService = scope.ServiceProvider.GetRequiredService<ITokenService>();
        var token = tokenService.GenerateToken(3, "electrician@example.test", ["Elektriker"]);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await client.GetAsync("/api/statistics/products");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}

internal sealed class TestApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    protected override IHost CreateHost(IHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureHostConfiguration(config => config.AddInMemoryCollection(
            new Dictionary<string, string?>
            {
                ["Jwt:Key"] = Convert.ToHexString(RandomNumberGenerator.GetBytes(32))
            }));

        return base.CreateHost(builder);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        _connection.Open();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        using var db = new AppDbContext(options);
        db.Database.EnsureCreated();

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.AddDbContext<AppDbContext>(options => options.UseSqlite(_connection));
        });
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _connection.DisposeAsync();
    }
}