using System.ComponentModel.DataAnnotations;

namespace InstallerSupport.Application.DTOs;

public class UpdateCaseStatusRequest
{
    [Required]
    [AllowedValues("Hanteras", "Väntar på elektriker",
        ErrorMessage = "Välj Hanteras eller Väntar på elektriker.")]
    public string Status { get; set; } = string.Empty;
}