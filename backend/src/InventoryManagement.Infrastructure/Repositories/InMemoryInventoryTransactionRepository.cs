using System.Linq.Expressions;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Repositories;

namespace InventoryManagement.Infrastructure.Repositories;

/// <summary>
/// Pure in-memory repository using List and Dictionary — no Entity Framework.
/// </summary>
public sealed class InMemoryInventoryTransactionRepository
    : Repository<InventoryTransaction>, IInventoryTransactionRepository
{
    private readonly List<InventoryTransaction> _transactions = new();
    private readonly Dictionary<Guid, InventoryTransaction> _byId = new();
    private readonly Dictionary<Guid, List<Guid>> _byProductId = new();
    private readonly object _lock = new();

    public override Task<InventoryTransaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            _byId.TryGetValue(id, out var entity);
            return Task.FromResult(entity);
        }
    }

    public override Task<IReadOnlyList<InventoryTransaction>> FindAsync(
        Expression<Func<InventoryTransaction, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var compiled = predicate.Compile();
            IReadOnlyList<InventoryTransaction> results = _transactions.Where(compiled).ToList();
            return Task.FromResult(results);
        }
    }

    public override Task<InventoryTransaction> AddAsync(
        InventoryTransaction entity,
        CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            _transactions.Add(entity);
            _byId[entity.Id] = entity;

            if (!_byProductId.TryGetValue(entity.ProductId, out var list))
            {
                list = new List<Guid>();
                _byProductId[entity.ProductId] = list;
            }

            list.Add(entity.Id);
        }

        return Task.FromResult(entity);
    }

    public override Task UpdateAsync(InventoryTransaction entity, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            if (!_byId.ContainsKey(entity.Id))
            {
                throw new KeyNotFoundException($"Transaction {entity.Id} not found.");
            }

            _byId[entity.Id] = entity;
            var index = _transactions.FindIndex(t => t.Id == entity.Id);
            if (index >= 0)
            {
                _transactions[index] = entity;
            }
        }

        return Task.CompletedTask;
    }

    public override Task DeleteAsync(InventoryTransaction entity, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            _transactions.RemoveAll(t => t.Id == entity.Id);
            _byId.Remove(entity.Id);

            if (_byProductId.TryGetValue(entity.ProductId, out var list))
            {
                list.Remove(entity.Id);
            }
        }

        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<InventoryTransaction>> GetByProductIdAsync(
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            if (!_byProductId.TryGetValue(productId, out var ids))
            {
                return Task.FromResult<IReadOnlyList<InventoryTransaction>>(Array.Empty<InventoryTransaction>());
            }

            var items = ids
                .Select(id => _byId[id])
                .OrderByDescending(t => t.OccurredAt)
                .ToList();

            return Task.FromResult<IReadOnlyList<InventoryTransaction>>(items);
        }
    }
}
