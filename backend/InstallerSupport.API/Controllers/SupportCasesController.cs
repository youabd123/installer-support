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

    [HttpPatch("{caseId:int}/status")]
    [Authorize(Roles = "Support")]
    public async Task<IActionResult> UpdateStatus(
    int caseId, UpdateCaseStatusRequest request)
    {
        var result = await _supportCaseService.UpdateStatusAsync(caseId, request);

        return result switch
        {
            UpdateCaseStatusResult.Updated => NoContent(),
            UpdateCaseStatusResult.NotFound => NotFound("Ärendet hittades inte."),
            UpdateCaseStatusResult.Closed => Conflict("Ärendet är redan avslutat."),
            _ => StatusCode(500)
        };


    }
    [HttpPatch("{caseId:int}/product")]
    [Authorize(Roles = "Support")]
    public async Task<IActionResult> LinkCaseProduct(
    int caseId, LinkCaseProductRequest request)
    {
        var result = await _supportCaseService.LinkCaseProductAsync(caseId, request);

        return result switch
        {
            LinkCaseProductResult.Linked => NoContent(),
            LinkCaseProductResult.CaseNotFound => NotFound("Ärendet hittades inte."),
            LinkCaseProductResult.ProductNotInInstallation =>
                BadRequest("Produkten tillhör inte ärendets installation."),
            _ => StatusCode(500)
        };

    }
    [HttpGet("support-colleagues")]
    [Authorize(Roles = "Support")]
    public async Task<IActionResult> GetSupportColleagues()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out var currentUserId))
        {
            return Forbid();
        }

        var colleagues = await _supportCaseService.GetSupportColleaguesAsync(currentUserId);
        return Ok(colleagues);
    }
    [HttpPatch("{caseId:int}/transfer")]
    [Authorize(Roles = "Support")]
    public async Task<IActionResult> TransferCase(
    int caseId,
    [FromQuery] int assignedToUserId)
    {
        if (caseId <= 0 || assignedToUserId <= 0)
        {
            return BadRequest("Ange ett giltigt ärende och en supportmedarbetare.");
        }

        var userIdClaim = User.FindFirst(
            System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out var currentUserId))
        {
            return Forbid();
        }

        if (assignedToUserId == currentUserId)
        {
            return BadRequest("Välj en annan supportmedarbetare.");
        }

        var transferred = await _supportCaseService
            .TransferCaseAsync(caseId, assignedToUserId);

        if (!transferred)
        {
            return BadRequest(
                "Överlämningen kräver ett öppet ärende och en giltig supportmedarbetare.");
        }

        return NoContent();
    }
    [HttpPost("{caseId:int}/reopen-request")]
    [Authorize(Roles = "Elektriker")]
    public async Task<IActionResult> RequestCaseReopen(int caseId)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out var userId))
        {
            return Forbid();
        }

        var requested = await _supportCaseService.RequestCaseReopenAsync(caseId, userId);

        if (!requested)
        {
            return BadRequest(
                "Begäran kunde inte registreras. Om det har gått mer än 30 dagar sedan ärendet avslutades behöver du skapa ett nytt ärende.");
        }

        return NoContent();
    }
    [HttpPost("{caseId:int}/reopen")]
    [Authorize(Roles = "Support")]
    public async Task<IActionResult> ReopenCase(int caseId)
    {
        var reopened = await _supportCaseService.ReopenCaseAsync(caseId);

        if (!reopened)
        {
            return Conflict("För att öppna ärendet igen krävs en väntande begäran på ett avslutat ärende.");
        }

        return NoContent();
    }
    [HttpPost("{caseId:int}/close")]
    [Authorize(Roles = "Support")]
    public async Task<IActionResult> CloseCase(int caseId, CloseCaseRequest request)
    {
        var result = await _supportCaseService.CloseCaseAsync(caseId, request);

        return result switch
        {
            CloseCaseResult.Closed => NoContent(),
            CloseCaseResult.NotFound => NotFound("Ärendet hittades inte."),
            CloseCaseResult.AlreadyClosed => Conflict("Ärendet är redan avslutat."),
            _ => StatusCode(500)
        };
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