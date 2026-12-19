using InstallerSupport.Application.DTOs;
using InstallerSupport.Application.Interfaces;
using InstallerSupport.Domain.Entities;
using InstallerSupport.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace InstallerSupport.Infrastructure.Services;

public class SupportCaseService : ISupportCaseService
{
    private readonly AppDbContext _context;

    public SupportCaseService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<CreateSupportCaseResponse?> CreateAsync(
        int userId, CreateSupportCaseRequest request)
    {
        var user = await _context.DomainUsers
            .FirstOrDefaultAsync(u => u.UserId == userId);

        if (user == null || user.CompanyId == null)
            return null;

        var installation = await _context.Installations
            .FirstOrDefaultAsync(i =>
                i.InstallationId == request.InstallationId &&
                i.CompanyId == user.CompanyId);

        if (installation == null)
            return null;

        var supportCase = new SupportCase
        {
            CreatedByUserId = userId,
            InstallationId = request.InstallationId,
            Title = request.Title,
            Description = request.Description,
            Symptom = request.Symptom,
            ProblemStartedAt = request.ProblemStartedAt!.Value.ToUniversalTime(),
            CustomerAffected = request.CustomerAffected!.Value,
            Status = "Ny",
            CreatedAt = DateTime.UtcNow
        };

        _context.SupportCases.Add(supportCase);
        await _context.SaveChangesAsync();

        return new CreateSupportCaseResponse
        {
            SupportCaseId = supportCase.SupportCaseId,
            InstallationId = supportCase.InstallationId,
            Title = supportCase.Title,
            Status = supportCase.Status,
            CreatedAt = supportCase.CreatedAt
        };

    }

    public Task<List<InstallationListItemResponse>> GetCompanyInstallationsAsync(int userId)
    {
        return _context.Installations
            .Where(installation => _context.DomainUsers.Any(user =>
                user.UserId == userId && user.CompanyId == installation.CompanyId))
            .OrderBy(installation => installation.Alias)
            .ThenBy(installation => installation.InstallationId)
            .Select(installation => new InstallationListItemResponse
            {
                InstallationId = installation.InstallationId,
                Alias = installation.Alias,
                ReferenceNumber = installation.ReferenceNumber
            })
            .ToListAsync();
    }

   
    public async Task<List<SupportCaseResponse>> GetCompanyCasesAsync(int userId)
    {
        var user = await _context.DomainUsers
            .FirstOrDefaultAsync(u => u.UserId == userId);

        if (user == null || user.CompanyId == null)
            return new List<SupportCaseResponse>();

        return await _context.SupportCases
            .Where(c => _context.Installations.Any(i =>
                i.InstallationId == c.InstallationId &&
                i.CompanyId == user.CompanyId))
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new SupportCaseResponse
            {
                SupportCaseId = c.SupportCaseId,
                InstallationId = c.InstallationId,
                Title = c.Title,
                Status = c.Status,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync();
    }
    public async Task<AddCommentResponse?> AddCommentAsync(
    int userId, int caseId, AddCommentRequest request)
    {
        var user = await _context.DomainUsers
            .FirstOrDefaultAsync(u => u.UserId == userId);

        if (user == null || user.CompanyId == null)
            return null;

        var supportCase = await _context.SupportCases
            .FirstOrDefaultAsync(c =>
                c.SupportCaseId == caseId &&
                _context.Installations.Any(i =>
                    i.InstallationId == c.InstallationId &&
                    i.CompanyId == user.CompanyId));

        if (supportCase == null)
            return null;

        var comment = new Comment
        {
            SupportCaseId = caseId,
            UserId = userId,
            Message = request.Message,
            CreatedAt = DateTime.UtcNow
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        return new AddCommentResponse
        {
            CommentId = comment.CommentId,
            SupportCaseId = comment.SupportCaseId,
            UserId = comment.UserId,
            Message = comment.Message,
            CreatedAt = comment.CreatedAt
        };
    }

    public async Task<List<SupportCaseResponse>> GetIncomingCasesAsync()
    {
        return await _context.SupportCases
            .Where(c => c.Status != "Avslutad" || c.ReopenRequest)
            .OrderBy(c => c.CreatedAt)
            .Select(c => new SupportCaseResponse
            {
                SupportCaseId = c.SupportCaseId,
                InstallationId = c.InstallationId,
                Title = c.Title,
                Status = c.Status,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync();
    }
    public async Task<SupportCaseDetailsResponse?> GetCaseDetailsAsync(
    int userId, int caseId, bool isSupport)
    {
        var details = await (
            from supportCase in _context.SupportCases
            join installation in _context.Installations
                on supportCase.InstallationId equals installation.InstallationId
            where supportCase.SupportCaseId == caseId
                && (isSupport || _context.DomainUsers.Any(user =>
                    user.UserId == userId && user.CompanyId == installation.CompanyId))
            select new SupportCaseDetailsResponse
            {
                SupportCaseId = supportCase.SupportCaseId,
                InstallationId = installation.InstallationId,
                InstallationProductId = isSupport ? supportCase.InstallationProductId : null,
                InstallationAlias = installation.Alias,
                Title = supportCase.Title,
                Description = supportCase.Description,
                Status = supportCase.Status,
                ReopenRequest = supportCase.ReopenRequest
            }).SingleOrDefaultAsync();

        if (details == null)
            return null;

        details.Comments = await _context.Comments
            .Where(comment => comment.SupportCaseId == details.SupportCaseId)
            .OrderBy(comment => comment.CreatedAt)
            .ThenBy(comment => comment.CommentId)
            .Select(comment => new AddCommentResponse
            {
                CommentId = comment.CommentId,
                SupportCaseId = comment.SupportCaseId,
                UserId = comment.UserId,
                Message = comment.Message,
                CreatedAt = comment.CreatedAt
            })
            .ToListAsync();

        return details;
    }

    public async Task<UpdateCaseStatusResult> UpdateStatusAsync(
    int caseId, UpdateCaseStatusRequest request)
    {
        var updatedRows = await _context.SupportCases
            .Where(c => c.SupportCaseId == caseId && c.Status != "Avslutad")
            .ExecuteUpdateAsync(setters =>
                setters.SetProperty(c => c.Status, request.Status));

        if (updatedRows > 0)
            return UpdateCaseStatusResult.Updated;

        var caseExists = await _context.SupportCases
            .AnyAsync(c => c.SupportCaseId == caseId);

        return caseExists
            ? UpdateCaseStatusResult.Closed
            : UpdateCaseStatusResult.NotFound;
    }
    public Task<List<SupportColleagueResponse>> GetSupportColleaguesAsync(int currentUserId)
    {
        return _context.DomainUsers
            .Where(user => user.Role == "Support" && user.UserId != currentUserId)
            .OrderBy(user => user.FullName)
            .Select(user => new SupportColleagueResponse(user.UserId, user.FullName))
            .ToListAsync();
    }
    public async Task<bool> TransferCaseAsync(int caseId, int assignedToUserId)
    {
        var updatedRows = await _context.SupportCases
            .Where(supportCase =>
                supportCase.SupportCaseId == caseId
                && supportCase.Status != "Avslutad"
                && _context.DomainUsers.Any(user =>
                    user.UserId == assignedToUserId && user.Role == "Support"))
            .ExecuteUpdateAsync(setters => setters.SetProperty(
                supportCase => supportCase.AssignedToUserId,
                (int?)assignedToUserId));

        return updatedRows > 0;
    }
    public async Task<bool> RequestCaseReopenAsync(int caseId, int userId)
    {
        var now = DateTime.UtcNow;
        var earliestClosedAt = now.AddDays(-30);

        var updatedRows = await _context.SupportCases
            .Where(supportCase =>
                supportCase.SupportCaseId == caseId
                && supportCase.Status == "Avslutad"
                && supportCase.ClosedAt >= earliestClosedAt
                && supportCase.ClosedAt <= now
                && _context.DomainUsers.Any(user =>
                    user.UserId == userId
                    && user.Role == "Elektriker"
                    && user.CompanyId != null
                    && _context.Installations.Any(installation =>
                        installation.InstallationId == supportCase.InstallationId
                        && installation.CompanyId == user.CompanyId)))
            .ExecuteUpdateAsync(setters => setters.SetProperty(
                supportCase => supportCase.ReopenRequest,
                true));

        return updatedRows > 0;
    }
    public async Task<bool> ReopenCaseAsync(int caseId)
    {
        var updatedRows = await _context.SupportCases
            .Where(supportCase =>
                supportCase.SupportCaseId == caseId
                && supportCase.Status == "Avslutad"
                && supportCase.ReopenRequest)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(supportCase => supportCase.Status, "Hanteras")
                .SetProperty(supportCase => supportCase.ReopenRequest, false)
                .SetProperty(supportCase => supportCase.ClosedAt, (DateTime?)null));

        return updatedRows > 0;
    }
    public async Task<CloseCaseResult> CloseCaseAsync(int caseId, CloseCaseRequest request)
    {
        var closedAt = DateTime.UtcNow;
        var updatedRows = await _context.SupportCases
            .Where(c => c.SupportCaseId == caseId && c.Status != "Avslutad")
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(c => c.Status, "Avslutad")
                .SetProperty(c => c.Solution, request.Solution)
                .SetProperty(c => c.Outcome, request.Outcome)
                .SetProperty(c => c.ClosedAt, (DateTime?)closedAt));

        if (updatedRows > 0)
            return CloseCaseResult.Closed;

        var caseExists = await _context.SupportCases
            .AnyAsync(c => c.SupportCaseId == caseId);

        return caseExists
            ? CloseCaseResult.AlreadyClosed
            : CloseCaseResult.NotFound;
    }
    public Task<int> CountAvoidedVisitsAsync()
    {
        return _context.SupportCases.CountAsync(supportCase =>
            supportCase.Status == "Avslutad" &&
            supportCase.Outcome == "Löst på distans");
    }
    public Task<List<ProductStatisticsResponse>> GetProductStatisticsAsync(
     ProductStatisticsFilter filter)
    {
        var model = filter.Model?.Trim();
        var firmwareVersion = filter.FirmwareVersion?.Trim();
        var fromUtc = filter.FromDate?.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var toUtc = filter.ToDate?.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

        return (
            from supportCase in _context.SupportCases
            join installationProduct in _context.InstallationProducts
                on supportCase.InstallationProductId equals (int?)installationProduct.InstallationProductId
            join product in _context.Products
                on installationProduct.ProductId equals product.ProductId
            where (string.IsNullOrEmpty(model) || product.Model == model)
                && (string.IsNullOrEmpty(firmwareVersion) || product.FirmwareVersion == firmwareVersion)
                && (fromUtc == null || supportCase.CreatedAt >= fromUtc)
                && (toUtc == null || supportCase.CreatedAt <= toUtc)
            group product by new { product.Model, product.FirmwareVersion } into productGroup
            orderby productGroup.Key.Model, productGroup.Key.FirmwareVersion
            select new ProductStatisticsResponse
            {
                Model = productGroup.Key.Model,
                FirmwareVersion = productGroup.Key.FirmwareVersion,
                CaseCount = productGroup.Count(),
                UnderInvestigation = productGroup.Max(product =>
                    product.UnderInvestigation ? 1 : 0) == 1
            })
            .ToListAsync();
    }
    public async Task<bool> FlagProductForInvestigationAsync(
    string model, string firmwareVersion)
    {
        var updatedRows = await _context.Products
            .Where(product => product.Model == model
                && product.FirmwareVersion == firmwareVersion)
            .ExecuteUpdateAsync(setters => setters.SetProperty(
                product => product.UnderInvestigation, true));

        return updatedRows > 0;
    }
    public async Task<LinkCaseProductResult> LinkCaseProductAsync(
    int caseId, LinkCaseProductRequest request)
    {
        var updatedRows = await _context.SupportCases
            .Where(supportCase => supportCase.SupportCaseId == caseId
                && _context.InstallationProducts.Any(product =>
                    product.InstallationProductId == request.InstallationProductId
                    && product.InstallationId == supportCase.InstallationId))
            .ExecuteUpdateAsync(setters => setters.SetProperty(
                supportCase => supportCase.InstallationProductId,
                (int?)request.InstallationProductId));

        if (updatedRows > 0)
            return LinkCaseProductResult.Linked;

        var caseExists = await _context.SupportCases
            .AnyAsync(supportCase => supportCase.SupportCaseId == caseId);

        return caseExists
            ? LinkCaseProductResult.ProductNotInInstallation
            : LinkCaseProductResult.CaseNotFound;
    }

    public async Task<List<InstallationProductResponse>?> GetInstallationProductsAsync(
    int installationId)
    {
        var installationExists = await _context.Installations
            .AnyAsync(installation => installation.InstallationId == installationId);

        if (!installationExists)
            return null;

        return await (
            from link in _context.InstallationProducts
            join product in _context.Products on link.ProductId equals product.ProductId
            where link.InstallationId == installationId
            orderby product.Model, product.Name, link.InstallationProductId
            select new InstallationProductResponse
            {
                InstallationProductId = link.InstallationProductId,
                Name = product.Name,
                Model = product.Model,
                FirmwareVersion = product.FirmwareVersion
            }).ToListAsync();
    }
}