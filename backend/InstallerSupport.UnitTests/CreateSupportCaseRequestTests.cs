using System.ComponentModel.DataAnnotations;
using InstallerSupport.Application.DTOs;

namespace InstallerSupport.UnitTests;

public class CreateSupportCaseRequestTests
{
    [Fact]
    public void MissingInstallation_IsRejected()
    {
        var request = new CreateSupportCaseRequest
        {
            InstallationId = 0,
            Title = "Belysningen i entrén svarar inte",
            Symptom = "Belysningen svarar inte",
            Description = "Problemet kvarstår efter omstart.",
            ProblemStartedAt = new DateTime(2026, 12, 16, 9, 0, 0, DateTimeKind.Utc),
            CustomerAffected = true
        };

        var errors = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(
            request, new ValidationContext(request), errors, validateAllProperties: true);

        Assert.False(isValid);
        var error = Assert.Single(errors);
        Assert.Contains(nameof(CreateSupportCaseRequest.InstallationId), error.MemberNames);
    }
    [Fact]
    public void MissingCustomerAffected_IsRejected()
    {
        var request = new CreateSupportCaseRequest
        {
            InstallationId = 1,
            Title = "Belysningen svarar inte",
            Symptom = "Belysningen svarar inte",
            Description = "Entrébelysningen reagerar inte när brytaren används.",
            ProblemStartedAt = new DateTime(2026, 12, 16, 9, 0, 0, DateTimeKind.Utc)
        };

        var errors = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            request, new ValidationContext(request), errors, validateAllProperties: true);

        Assert.False(isValid);
        Assert.Contains(errors, error =>
            error.MemberNames.Contains(nameof(CreateSupportCaseRequest.CustomerAffected)));
    }

    [Fact]
    public void CustomerUnaffected_IsAccepted()
    {
        var request = new CreateSupportCaseRequest
        {
            InstallationId = 1,
            Title = "Belysningen svarar inte",
            Symptom = "Belysningen svarar inte",
            Description = "Entrébelysningen reagerar inte när brytaren används.",
            ProblemStartedAt = new DateTime(2026, 12, 16, 9, 0, 0, DateTimeKind.Utc),
            CustomerAffected = false
        };

        var errors = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            request, new ValidationContext(request), errors, validateAllProperties: true);

        Assert.True(isValid);
        Assert.Empty(errors);
    }
}