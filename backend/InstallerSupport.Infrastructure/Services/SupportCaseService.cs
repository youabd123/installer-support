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
            ProblemStartedAt = request.ProblemStartedAt!.Value,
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
}