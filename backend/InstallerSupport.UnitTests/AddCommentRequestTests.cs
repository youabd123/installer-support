using System.ComponentModel.DataAnnotations;
using InstallerSupport.Application.DTOs;

namespace InstallerSupport.UnitTests;

public class AddCommentRequestTests
{
    [Fact]
    public void WhitespaceOnlyComment_IsRejected()
    {
        var request = new AddCommentRequest { Message = "   " };
        var errors = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            request, new ValidationContext(request), errors, validateAllProperties: true);

        Assert.False(isValid);
        var error = Assert.Single(errors);
        Assert.Contains(nameof(AddCommentRequest.Message), error.MemberNames);
    }
}