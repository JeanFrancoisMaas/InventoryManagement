using InventoryManagement.Application.DTOs;
using InventoryManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class InventoryController : ControllerBase
{
    private readonly InventoryService _inventoryService;

    public InventoryController(InventoryService inventoryService) =>
        _inventoryService = inventoryService;

    [HttpPost("adjust")]
    public async Task<ActionResult<InventoryTransactionDto>> Adjust(
        [FromBody] InventoryAdjustmentRequest request,
        CancellationToken cancellationToken)
    {
        var (transaction, error) = await _inventoryService.AdjustAsync(request, cancellationToken);
        if (error is not null)
        {
            return error.Contains("not found", StringComparison.OrdinalIgnoreCase)
                ? NotFound(new { error })
                : BadRequest(new { error });
        }

        return Ok(transaction);
    }

    [HttpGet("{productId:guid}/history")]
    public async Task<ActionResult<IReadOnlyList<InventoryTransactionDto>>> GetHistory(
        Guid productId,
        CancellationToken cancellationToken)
    {
        var history = await _inventoryService.GetHistoryAsync(productId, cancellationToken);
        return Ok(history);
    }
}
