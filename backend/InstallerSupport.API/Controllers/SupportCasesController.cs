using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using InstallerSupport.Application.DTOs;
using InstallerSupport.Application.Interfaces;

namespace InstallerSupport.API.Controllers;

[ApiController]
[Route("api/cases")]
[Authorize]
public class SupportCasesController : ControllerBase
{
    private readonly ISupportCaseService _supportCaseService;

    public SupportCasesController(
        ISupportCaseService supportCaseService)
    {
        _supportCaseService = supportCaseService;
    }

    [HttpPost]
    [Authorize(Roles = "Elektriker")]
    public async Task<IActionResult> Create(
        CreateSupportCaseRequest request)
    {
        var userIdClaim = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var result = await _supportCaseService
            .CreateAsync(userId, request);

        if (result == null)
            return NotFound("Installationen hittades inte.");

        return StatusCode(201, result);
    }
    [HttpGet]
    [Authorize(Roles = "Elektriker,Support")]
    public async Task<IActionResult> GetCompanyCases()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        if (User.IsInRole("Support"))
        {
            var incomingCases = await _supportCaseService.GetIncomingCasesAsync();
            return Ok(incomingCases);
        }

        var companyCases = await _supportCaseService.GetCompanyCasesAsync(userId);
        return Ok(companyCases);
    }
    [HttpGet("{caseId:int}")]
    [Authorize(Roles = "Elektriker,Support")]
    public async Task<IActionResult> GetCaseDetails(int caseId)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var details = await _supportCaseService.GetCaseDetailsAsync(
            userId, caseId, User.IsInRole("Support"));

        if (details == null)
            return NotFound("Ärendet hittades inte.");

        return Ok(details);
    }

    [HttpPost("{caseId}/comments")]
    [Authorize(Roles = "Elektriker")]
    public async Task<IActionResult> AddComment(
    int caseId, AddCommentRequest request)
    {
        var userIdClaim = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var result = await _supportCaseService
            .AddCommentAsync(userId, caseId, request);

        if (result == null)
            return NotFound("Ärendet hittades inte.");

        return StatusCode(201, result);
    }
}