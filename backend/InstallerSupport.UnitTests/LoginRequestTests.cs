using System.ComponentModel.DataAnnotations;
using InstallerSupport.Application.DTOs;

namespace InstallerSupport.UnitTests;

public class LoginRequestTests
{
    [Fact]
    public void LoginRequest_WithValidCredentials_IsValid()
    {
        var request = new LoginRequest
        {
            Email = "elektriker@example.com",
            Password = "TestPassword123!"
        };

        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            request,
            new ValidationContext(request),
            results,
            true);

        Assert.True(isValid);
    }

    [Fact]
    public void LoginRequest_WithInvalidEmail_IsInvalid()
    {
        var request = new LoginRequest
        {
            Email = "felaktig-email",
            Password = "TestPassword123!"
        };

        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            request,
            new ValidationContext(request),
            results,
            true);

        Assert.False(isValid);
    }
    [Fact]
    public void LoginRequest_WithoutPassword_IsInvalid()
    {
        var request = new LoginRequest
        {
            Email = "elektriker@example.com",
            Password = ""
        };

        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            request,
            new ValidationContext(request),
            results,
            true);

        Assert.False(isValid);
    }
}