using System.ComponentModel.DataAnnotations;

namespace InstallerSupport.Application.DTOs;

public class LinkCaseProductRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Välj en produkt från installationen.")]
    public int InstallationProductId { get; set; }
}