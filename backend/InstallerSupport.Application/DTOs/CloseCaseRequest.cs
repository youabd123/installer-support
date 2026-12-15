using System.ComponentModel.DataAnnotations;

namespace InstallerSupport.Application.DTOs;

public class CloseCaseRequest
{
    [Required(ErrorMessage = "Beskriv lösningen.")]
    public string Solution { get; set; } = string.Empty;

    [Required(ErrorMessage = "Välj ett utfall.")]
    [AllowedValues("Löst på distans", "Återbesök behövs", "Produktbyte",
        ErrorMessage = "Välj ett giltigt utfall.")]
    public string Outcome { get; set; } = string.Empty;
}