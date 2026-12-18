namespace InstallerSupport.Application.DTOs;

public class SupportCaseDetailsResponse
{
    public int SupportCaseId { get; set; }
    public int InstallationId { get; set; }
    public int? InstallationProductId { get; set; }
    public string InstallationAlias { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public bool ReopenRequest { get; set; }
    public List<AddCommentResponse> Comments { get; set; } = new();
}