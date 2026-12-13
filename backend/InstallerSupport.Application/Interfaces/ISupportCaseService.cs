using InstallerSupport.Application.DTOs;

namespace InstallerSupport.Application.Interfaces;

public interface ISupportCaseService
{
    Task<CreateSupportCaseResponse?> CreateAsync(
        int userId,
        CreateSupportCaseRequest request);
    Task<List<SupportCaseResponse>> GetCompanyCasesAsync(int userId);
}