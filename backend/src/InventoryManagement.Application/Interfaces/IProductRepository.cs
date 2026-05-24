using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Repositories;

namespace InventoryManagement.Application.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    IQueryable<Product> Query();
    Task<int> CountAsync(CancellationToken cancellationToken = default);
}
