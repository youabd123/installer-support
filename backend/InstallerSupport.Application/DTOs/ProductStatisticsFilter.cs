using System.ComponentModel.DataAnnotations;

namespace InstallerSupport.Application.DTOs;

public class ProductStatisticsFilter : IValidatableObject
{
    public string? Model { get; set; }
    public string? FirmwareVersion { get; set; }
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FromDate.HasValue && ToDate.HasValue && FromDate.Value > ToDate.Value)
        {
            yield return new ValidationResult(
                "Från-datum får inte vara senare än till-datum.",
                new[] { nameof(FromDate), nameof(ToDate) });
        }
    }
}