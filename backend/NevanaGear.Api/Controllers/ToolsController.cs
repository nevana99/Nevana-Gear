using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NevanaGear.Application.DTOs.Tools;
using NevanaGear.Application.Services;
using NevanaGear.Domain.Enums;

namespace NevanaGear.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/tools")]
public sealed class ToolsController(ToolService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? search,
        [FromQuery] ToolStatus? status,
        [FromQuery] int? storageLocationId,
        CancellationToken cancellationToken)
    {
        return Ok(await service.SearchAsync(new ToolFilter(search, status, storageLocationId), cancellationToken));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateToolRequest request, CancellationToken cancellationToken)
    {
        var result = await service.CreateAsync(request, cancellationToken);
        return result.IsSuccess
            ? Created($"api/tools/{result.Value!.Id}", result.Value)
            : BadRequest(new { message = result.Error });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateToolRequest request, CancellationToken cancellationToken)
    {
        var result = await service.UpdateAsync(id, request, cancellationToken);
        return result.IsSuccess ? NoContent() : BadRequest(new { message = result.Error });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await service.DeleteAsync(id, cancellationToken);
        return result.IsSuccess ? NoContent() : BadRequest(new { message = result.Error });
    }

    [HttpPost("{id:int}/checkout")]
    public async Task<IActionResult> Checkout(int id, CheckoutToolRequest request, CancellationToken cancellationToken)
    {
        var result = await service.CheckoutAsync(id, request, cancellationToken);
        return result.IsSuccess ? NoContent() : BadRequest(new { message = result.Error });
    }

    [HttpPost("{id:int}/return")]
    public async Task<IActionResult> Return(int id, ReturnToolRequest request, CancellationToken cancellationToken)
    {
        var result = await service.ReturnAsync(id, request, cancellationToken);
        return result.IsSuccess ? NoContent() : BadRequest(new { message = result.Error });
    }

    [HttpPost("{id:int}/lost")]
    public async Task<IActionResult> MarkLost(int id, MarkToolLostRequest request, CancellationToken cancellationToken)
    {
        var result = await service.MarkLostAsync(id, request, cancellationToken);
        return result.IsSuccess ? NoContent() : BadRequest(new { message = result.Error });
    }
}
