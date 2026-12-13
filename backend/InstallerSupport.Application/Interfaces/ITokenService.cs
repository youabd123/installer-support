namespace InstallerSupport.Application.Interfaces;

public interface ITokenService
{
    string GenerateToken(int userId, string email, IList<string> roles);
}