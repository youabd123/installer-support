namespace InstallerSupport.Application.DTOs;

public class CreateSupportCaseResponse
{
    public int SupportCaseId { get; set; }
    public int InstallationId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}