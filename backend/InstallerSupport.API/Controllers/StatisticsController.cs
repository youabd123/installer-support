using InstallerSupport.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InstallerSupport.API.Controllers;

[ApiController]
[Route("api/statistics")]
public class StatisticsController : ControllerBase
{
    private readonly ISupportCaseService _supportCaseService;

    public StatisticsController(ISupportCaseService supportCaseService)
    {
        _supportCaseService = supportCaseService;
    }

    [HttpGet("avoided-visits")]
    [Authorize(Roles = "Support")]
    public async Task<IActionResult> GetAvoidedVisits()
    {
        var count = await _supportCaseService.CountAvoidedVisitsAsync();
        return Ok(new { count });
    }
    [HttpGet("products")]
    [Authorize(Roles = "Kvalitet")]
    public async Task<IActionResult> GetProducts()
    {
        var statistics = await _supportCaseService.GetProductStatisticsAsync();
        return Ok(statistics);
    }

}