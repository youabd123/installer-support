using InstallerSupport.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InstallerSupport.API.Controllers;

[ApiController]
[Route("api/installations")]
[Authorize]
public class InstallationsController : ControllerBase
{
    private readonly ISupportCaseService _supportCaseService;

    public InstallationsController(ISupportCaseService supportCaseService)
    {
        _supportCaseService = supportCaseService;
    }

    [HttpGet("{installationId:int}/products")]
    [Authorize(Roles = "Support")]
    public async Task<IActionResult> GetProducts(int installationId)
    {
        var products = await _supportCaseService
            .GetInstallationProductsAsync(installationId);

        if (products is null)
            return NotFound("Installationen hittades inte.");

        return Ok(products);
    }
}