namespace InstallerSupport.Domain.Entities;

public class Installation
{
    public int InstallationId { get; set; }
    public int CompanyId { get; set; }
    public string Alias { get; set; } = string.Empty;
    public string ReferenceNumber { get; set; } = string.Empty;
    public string BuildingType { get; set; } = string.Empty;
    public decimal Area { get; set; }
    public DateTime InstallDate { get; set; }
}