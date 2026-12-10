namespace InstallerSupport.Domain.Entities;

public class SupportCase
{
    public int SupportCaseId { get; set; }
    public int CreatedByUserId { get; set; }
    public int? AssignedToUserId { get; set; }
    public int InstallationId { get; set; }
    public int? InstallationProductId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Symptom { get; set; } = string.Empty;
    public DateTime ProblemStartedAt { get; set; }
    public bool CustomerAffected { get; set; }
    public string Status { get; set; } = "Ny";
    public string? Outcome { get; set; }
    public string? Solution { get; set; }
    public bool ReopenRequest { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ClosedAt { get; set; }
}
