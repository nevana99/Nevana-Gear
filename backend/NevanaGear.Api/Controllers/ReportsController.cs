using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NevanaGear.Application.Services;

namespace NevanaGear.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/reports")]
public sealed class ReportsController(ReportService service) : ControllerBase
{
    [HttpGet("inventory")]
    public async Task<IActionResult> GetInventory(CancellationToken cancellationToken)
    {
        return Ok(await service.GetInventoryAsync(cancellationToken));
    }

    [HttpGet("inventory/export")]
    public async Task<IActionResult> ExportInventory(CancellationToken cancellationToken)
    {
        var file = await service.ExportInventoryAsync(cancellationToken);
        return File(file.Content, file.ContentType, file.FileName);
    }

    [HttpGet("movements")]
    public async Task<IActionResult> GetMovements(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        CancellationToken cancellationToken)
    {
        var range = NormalizeRange(startDate, endDate);
        return Ok(await service.GetMovementsAsync(range.Start, range.End, cancellationToken));
    }

    [HttpGet("movements/export")]
    public async Task<IActionResult> ExportMovements(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        CancellationToken cancellationToken)
    {
        var range = NormalizeRange(startDate, endDate);
        var file = await service.ExportMovementsAsync(range.Start, range.End, cancellationToken);
        return File(file.Content, file.ContentType, file.FileName);
    }

    private static (DateTime Start, DateTime End) NormalizeRange(DateTime startDate, DateTime endDate)
    {
        var start = startDate.Date;
        var end = endDate.Date.AddDays(1).AddTicks(-1);
        return start <= end ? (start, end) : (endDate.Date, startDate.Date.AddDays(1).AddTicks(-1));
    }
}
