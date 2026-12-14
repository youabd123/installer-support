using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using InstallerSupport.Application.DTOs;
using InstallerSupport.Application.Interfaces;

namespace InstallerSupport.API.Controllers;

[ApiController]
[Route("api/cases")]
[Authorize(Roles = "Elektriker")]
public class SupportCasesController : ControllerBase
{
    private readonly ISupportCaseService _supportCaseService;

    public SupportCasesController(
        ISupportCaseService supportCaseService)
    {
        _supportCaseService = supportCaseService;
    }

    [HttpPost]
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
    public async Task<IActionResult> GetCompanyCases()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out int userId))
            return Unauthorized();

        var cases = await _supportCaseService.GetCompanyCasesAsync(userId);

        return Ok(cases);
    }

    [HttpPost("{caseId}/comments")]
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