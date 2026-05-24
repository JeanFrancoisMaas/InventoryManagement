using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Repositories;

namespace InventoryManagement.Application.Interfaces;

public interface ICategoryRepository : IRepository<Category>
{
    Task<bool> WouldCreateCycleAsync(Guid categoryId, Guid? newParentId, CancellationToken cancellationToken = default);
}
