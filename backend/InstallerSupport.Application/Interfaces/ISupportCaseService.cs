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
    Task<LinkCaseProductResult> LinkCaseProductAsync(int caseId, LinkCaseProductRequest request);
    Task<List<InstallationProductResponse>?> GetInstallationProductsAsync(int installationId);
    Task<List<SupportColleagueResponse>> GetSupportColleaguesAsync(int currentUserId);
    Task<bool> TransferCaseAsync(int caseId, int assignedToUserId);
    Task<bool> RequestCaseReopenAsync(int caseId, int userId);
    Task<bool> ReopenCaseAsync(int caseId);
    Task<CloseCaseResult> CloseCaseAsync(int caseId, CloseCaseRequest request);
    Task<int> CountAvoidedVisitsAsync();
    Task<List<ProductStatisticsResponse>> GetProductStatisticsAsync(ProductStatisticsFilter filter);
    Task<bool> FlagProductForInvestigationAsync(string model, string firmwareVersion);
    Task<List<InstallationListItemResponse>> GetCompanyInstallationsAsync(int userId);
}
public enum UpdateCaseStatusResult
{
    Updated,
    NotFound,
    Closed
}
public enum LinkCaseProductResult
{
    Linked,
    CaseNotFound,
    ProductNotInInstallation
}

public enum CloseCaseResult
{
    Closed,
    NotFound,
    AlreadyClosed
}