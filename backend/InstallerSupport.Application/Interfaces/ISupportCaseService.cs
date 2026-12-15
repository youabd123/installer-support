using InstallerSupport.Application.DTOs;

namespace InstallerSupport.Application.Interfaces;

public interface ISupportCaseService
{
    Task<CreateSupportCaseResponse?> CreateAsync(
        int userId,
        CreateSupportCaseRequest request);

    Task<List<SupportCaseResponse>> GetCompanyCasesAsync(
        int userId);

    Task<AddCommentResponse?> AddCommentAsync(
        int userId,
        int caseId,
        AddCommentRequest request);

    Task<List<SupportCaseResponse>> GetIncomingCasesAsync();
    Task<SupportCaseDetailsResponse?> GetCaseDetailsAsync(int userId, int caseId, bool isSupport);
    Task<UpdateCaseStatusResult> UpdateStatusAsync(int caseId, UpdateCaseStatusRequest request);
}
public enum UpdateCaseStatusResult
{
    Updated,
    NotFound,
    Closed
}