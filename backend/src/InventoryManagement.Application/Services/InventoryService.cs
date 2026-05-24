using InventoryManagement.Application.DTOs;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.Validation;
using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Services;

public sealed class InventoryService
{
    private readonly IProductRepository _productRepository;
    private readonly IInventoryTransactionRepository _transactionRepository;

    public InventoryService(
        IProductRepository productRepository,
        IInventoryTransactionRepository transactionRepository)
    {
        _productRepository = productRepository;
        _transactionRepository = transactionRepository;
    }

    public async Task<(InventoryTransactionDto? Transaction, string? Error)> AdjustAsync(
        InventoryAdjustmentRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = RequestValidator.ValidateInventoryAdjustment(request);
        if (!validation.IsValid)
        {
            return (null, validation.ErrorMessage);
        }

        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
        if (product is null)
        {
            return (null, "Product not found.");
        }

        var newQuantity = product.Quantity + request.Delta;
        if (newQuantity < 0)
        {
            return (null, "Insufficient inventory for this adjustment.");
        }

        product.Quantity = newQuantity;
        product.UpdatedAt = DateTime.UtcNow;
        await _productRepository.UpdateAsync(product, cancellationToken);

        var transaction = new InventoryTransaction
        {
            Id = Guid.NewGuid(),
            ProductId = request.ProductId,
            Delta = request.Delta,
            Reason = request.Reason.Trim(),
            OccurredAt = DateTime.UtcNow
        };

        await _transactionRepository.AddAsync(transaction, cancellationToken);

        return (new InventoryTransactionDto(
            transaction.Id,
            transaction.ProductId,
            transaction.Delta,
            transaction.Reason,
            transaction.OccurredAt), null);
    }

    public async Task<IReadOnlyList<InventoryTransactionDto>> GetHistoryAsync(
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        var transactions = await _transactionRepository.GetByProductIdAsync(productId, cancellationToken);
        return transactions
            .Select(t => new InventoryTransactionDto(t.Id, t.ProductId, t.Delta, t.Reason, t.OccurredAt))
            .ToList();
    }
}
