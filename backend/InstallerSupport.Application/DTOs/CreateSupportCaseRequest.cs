using System.ComponentModel.DataAnnotations;

namespace InstallerSupport.Application.DTOs;

public class CreateSupportCaseRequest
{
    [Range(1, int.MaxValue)]
    public int InstallationId { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Symptom { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateTime? ProblemStartedAt { get; set; }

    [Required]
    public bool? CustomerAffected { get; set; }
}