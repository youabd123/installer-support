namespace InstallerSupport.Application.DTOs;

public class InstallationListItemResponse
{
    public int InstallationId { get; set; }
    public string Alias { get; set; } = string.Empty;
    public string ReferenceNumber { get; set; } = string.Empty;
}