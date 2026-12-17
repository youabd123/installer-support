using System.ComponentModel.DataAnnotations;
using InstallerSupport.Application.DTOs;

namespace InstallerSupport.UnitTests;

public class CloseCaseRequestTests
{
    [Fact]
    public void MissingOutcome_IsRejected()
    {
        var request = new CloseCaseRequest
        {
            Solution = "Återställde reläets inställningar."
        };

        var errors = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            request, new ValidationContext(request), errors, validateAllProperties: true);

        Assert.False(isValid);
        Assert.Contains(errors, error =>
            error.MemberNames.Contains(nameof(CloseCaseRequest.Outcome)));
    }
    [Fact]
    public void InvalidOutcome_IsRejected()
    {
        var request = new CloseCaseRequest
        {
            Solution = "Återställde reläets inställningar.",
            Outcome = "Pausad"
        };

        var errors = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            request, new ValidationContext(request), errors, validateAllProperties: true);

        Assert.False(isValid);
        Assert.Contains(errors, error =>
            error.MemberNames.Contains(nameof(CloseCaseRequest.Outcome)));
    }
    [Fact]
    public void ValidOutcome_IsAccepted()
    {
        var request = new CloseCaseRequest
        {
            Solution = "Återställde reläets inställningar.",
            Outcome = "Löst på distans"
        };

        var errors = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            request, new ValidationContext(request), errors, validateAllProperties: true);

        Assert.True(isValid);
        Assert.Empty(errors);
    }
}