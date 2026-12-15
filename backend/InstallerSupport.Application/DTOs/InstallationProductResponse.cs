namespace InstallerSupport.Application.DTOs;

public class InstallationProductResponse
{
    public int InstallationProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string FirmwareVersion { get; set; } = string.Empty;
}