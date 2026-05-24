namespace InventoryManagement.Application.DTOs;

public sealed record InventoryAdjustmentRequest(
    Guid ProductId,
    int Delta,
    string Reason);

public sealed record InventoryTransactionDto(
    Guid Id,
    Guid ProductId,
    int Delta,
    string Reason,
    DateTime OccurredAt);
