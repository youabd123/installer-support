namespace InstallerSupport.Application.DTOs;

public class ProductStatisticsResponse
{
    public string Model { get; set; } = string.Empty;
    public string FirmwareVersion { get; set; } = string.Empty;
    public int CaseCount { get; set; }
    public bool UnderInvestigation { get; set; }
}