namespace InstallerSupport.Domain.Entities;

public class Installation
{
    public int InstallationId { get; set; }
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime InstallDate { get; set; }
}
