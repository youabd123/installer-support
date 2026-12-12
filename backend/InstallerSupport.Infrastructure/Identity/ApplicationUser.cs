using Microsoft.AspNetCore.Identity;

namespace InstallerSupport.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<int>
{
    public int UserId { get; set; }
}