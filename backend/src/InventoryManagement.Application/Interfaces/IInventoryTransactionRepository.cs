using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Repositories;

namespace InventoryManagement.Application.Interfaces;

public interface IInventoryTransactionRepository : IRepository<InventoryTransaction>
{
    Task<IReadOnlyList<InventoryTransaction>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default);
}
