using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NevanaGear.Application.Services;

namespace NevanaGear.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/dashboard")]
public sealed class DashboardController(DashboardService service) : ControllerBase
{
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats(CancellationToken cancellationToken)
    {
        return Ok(await service.GetStatsAsync(cancellationToken));
    }
}
