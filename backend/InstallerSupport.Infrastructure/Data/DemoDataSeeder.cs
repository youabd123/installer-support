using InstallerSupport.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InstallerSupport.Infrastructure.Data;

public static class DemoDataSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Installations.AnyAsync())
            return;

        var company1 = await context.Companies.FirstAsync(c => c.Name == "Elinstallation AB");
        var company2 = await context.Companies.FirstAsync(c => c.Name == "Nordic El AB");
        var electrician1 = await context.DomainUsers.FirstAsync(u => u.Email == "elektriker@example.com");
        var electrician2 = await context.DomainUsers.FirstAsync(u => u.Email == "elektriker2@example.com");
        var support1 = await context.DomainUsers.FirstAsync(u => u.Email == "support@example.com");

        var installations = new[]
        {
            new Installation { CompanyId = company1.CompanyId, Alias = "Villa Björkhagen", ReferenceNumber = "INST-1001", BuildingType = "Villa", Area = 160, InstallDate = Utc(2025, 3, 14) },
            new Installation { CompanyId = company1.CompanyId, Alias = "Lägenhet Södermalm", ReferenceNumber = "INST-1002", BuildingType = "Lägenhet", Area = 72, InstallDate = Utc(2025, 6, 2) },
            new Installation { CompanyId = company1.CompanyId, Alias = "Radhus Solbacken", ReferenceNumber = "INST-1003", BuildingType = "Radhus", Area = 120, InstallDate = Utc(2025, 9, 20) },
            new Installation { CompanyId = company2.CompanyId, Alias = "Kontor Hamnen", ReferenceNumber = "INST-2001", BuildingType = "Kontor", Area = 340, InstallDate = Utc(2025, 4, 8) },
            new Installation { CompanyId = company2.CompanyId, Alias = "Villa Strandvägen", ReferenceNumber = "INST-2002", BuildingType = "Villa", Area = 210, InstallDate = Utc(2025, 11, 5) }
        };
        context.Installations.AddRange(installations);

        var products = new[]
        {
            new Product { Name = "Dimmer", Model = "DIM-01", FirmwareVersion = "1.0.0" },
            new Product { Name = "Dimmer", Model = "DIM-01", FirmwareVersion = "1.2.0" },
            new Product { Name = "Strömbrytare", Model = "SW-02", FirmwareVersion = "2.0.1" },
            new Product { Name = "Gateway", Model = "GW-01", FirmwareVersion = "3.1.0" },
            new Product { Name = "Rörelsesensor", Model = "SEN-03", FirmwareVersion = "1.4.0" }
        };
        context.Products.AddRange(products);
        await context.SaveChangesAsync();

        var links = new[]
        {
            Link(installations[0], products[0]),
            Link(installations[0], products[3]),
            Link(installations[1], products[2]),
            Link(installations[1], products[4]),
            Link(installations[2], products[1]),
            Link(installations[3], products[1]),
            Link(installations[3], products[3]),
            Link(installations[4], products[2])
        };
        context.InstallationProducts.AddRange(links);
        await context.SaveChangesAsync();

        var now = DateTime.UtcNow;
        var cases = new[]
        {
            new SupportCase { CreatedByUserId = electrician1.UserId, InstallationId = installations[0].InstallationId,
                Title = "Dimmern reagerar inte", Description = "Lampan i vardagsrummet går inte att tända från appen.",
                Symptom = "Belysningen svarar inte", ProblemStartedAt = now.AddDays(-3), CustomerAffected = true,
                Status = "Ny", CreatedAt = now.AddDays(-2) },
            new SupportCase { CreatedByUserId = electrician1.UserId, InstallationId = installations[0].InstallationId,
                InstallationProductId = links[1].InstallationProductId, AssignedToUserId = support1.UserId,
                Title = "Gatewayen tappar anslutningen", Description = "Enheterna kopplas bort flera gånger per dag.",
                Symptom = "Problem med anslutningen", ProblemStartedAt = now.AddDays(-6), CustomerAffected = true,
                Status = "Hanteras", CreatedAt = now.AddDays(-5) },
            new SupportCase { CreatedByUserId = electrician1.UserId, InstallationId = installations[1].InstallationId,
                Title = "Strömbrytaren flimrar", Description = "Lampan flimrar när brytaren används.",
                Symptom = "Belysningen svarar inte", ProblemStartedAt = now.AddDays(-4), CustomerAffected = false,
                Status = "Väntar på elektriker", AssignedToUserId = support1.UserId, CreatedAt = now.AddDays(-3) },
            new SupportCase { CreatedByUserId = electrician1.UserId, InstallationId = installations[1].InstallationId,
                InstallationProductId = links[3].InstallationProductId, AssignedToUserId = support1.UserId,
                Title = "Rörelsesensorn löser inte ut", Description = "Sensorn i hallen tänder inte lampan.",
                Symptom = "Problem med appen", ProblemStartedAt = now.AddDays(-11), CustomerAffected = false,
                Status = "Avslutad", Outcome = "Löst på distans", Solution = "Firmware uppdaterades via appen.",
                CreatedAt = now.AddDays(-10), ClosedAt = now.AddDays(-8) },
            new SupportCase { CreatedByUserId = electrician1.UserId, InstallationId = installations[2].InstallationId,
                InstallationProductId = links[4].InstallationProductId, AssignedToUserId = support1.UserId,
                Title = "Dimmern går inte att styra", Description = "Dimmern svarar inte alls.",
                Symptom = "Belysningen svarar inte", ProblemStartedAt = now.AddDays(-45), CustomerAffected = true,
                Status = "Avslutad", Outcome = "Produktbyte", Solution = "Dimmern byttes ut.",
                CreatedAt = now.AddDays(-44), ClosedAt = now.AddDays(-40) },
            new SupportCase { CreatedByUserId = electrician2.UserId, InstallationId = installations[3].InstallationId,
                Title = "Dimmern flimrar", Description = "Flimmer i kontorslokalens belysning.",
                Symptom = "Belysningen svarar inte", ProblemStartedAt = now.AddDays(-2), CustomerAffected = true,
                Status = "Ny", CreatedAt = now.AddDays(-1) },
            new SupportCase { CreatedByUserId = electrician2.UserId, InstallationId = installations[3].InstallationId,
                InstallationProductId = links[5].InstallationProductId, AssignedToUserId = support1.UserId,
                Title = "Appen hittar inte dimmern", Description = "Dimmern syns inte i appen.",
                Symptom = "Problem med appen", ProblemStartedAt = now.AddDays(-13), CustomerAffected = false,
                Status = "Avslutad", Outcome = "Löst på distans", Solution = "Dimmern parades om i appen.",
                CreatedAt = now.AddDays(-12), ClosedAt = now.AddDays(-11) },
            new SupportCase { CreatedByUserId = electrician2.UserId, InstallationId = installations[4].InstallationId,
                InstallationProductId = links[7].InstallationProductId, AssignedToUserId = support1.UserId,
                Title = "Strömbrytaren tappar kontakt", Description = "Brytaren tappar anslutningen till gatewayen.",
                Symptom = "Problem med anslutningen", ProblemStartedAt = now.AddDays(-21), CustomerAffected = true,
                Status = "Avslutad", Outcome = "Återbesök behövs", Solution = "Brytaren måste kontrolleras på plats.",
                CreatedAt = now.AddDays(-20), ClosedAt = now.AddDays(-18) }
        };
        context.SupportCases.AddRange(cases);
        await context.SaveChangesAsync();

        context.Comments.AddRange(
            new Comment
            {
                SupportCaseId = cases[1].SupportCaseId,
                UserId = electrician1.UserId,
                Message = "Problemet kvarstår efter omstart av gatewayen.",
                CreatedAt = now.AddDays(-4)
            },
            new Comment
            {
                SupportCaseId = cases[2].SupportCaseId,
                UserId = electrician1.UserId,
                Message = "Kunden har bytt batteri, men flimret är kvar.",
                CreatedAt = now.AddDays(-1)
            });
        await context.SaveChangesAsync();
    }

    private static DateTime Utc(int year, int month, int day) =>
        new(year, month, day, 0, 0, 0, DateTimeKind.Utc);

    private static InstallationProduct Link(Installation installation, Product product) =>
        new() { InstallationId = installation.InstallationId, ProductId = product.ProductId };
}