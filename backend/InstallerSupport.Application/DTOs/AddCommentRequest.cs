using System.ComponentModel.DataAnnotations;

namespace InstallerSupport.Application.DTOs;

public class AddCommentRequest
{
    [Required]
    public string Message { get; set; } = string.Empty;
}