using System.Linq.Expressions;

namespace InventoryManagement.Domain.Repositories;

public abstract class Repository<T> : IRepository<T> where T : class
{
    public abstract Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    public virtual async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await FindAsync(_ => true, cancellationToken);
    }

    public abstract Task<IReadOnlyList<T>> FindAsync(
        Expression<Func<T, bool>> predicate,
        CancellationToken cancellationToken = default);

    public abstract Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);

    public abstract Task UpdateAsync(T entity, CancellationToken cancellationToken = default);

    public abstract Task DeleteAsync(T entity, CancellationToken cancellationToken = default);

    public virtual async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await GetByIdAsync(id, cancellationToken);
        return entity is not null;
    }

    protected static Guid GetEntityId(T entity) =>
        entity switch
        {
            Entities.Product p => p.Id,
            Entities.Category c => c.Id,
            Entities.InventoryTransaction t => t.Id,
            _ => throw new InvalidOperationException($"Unsupported entity type: {typeof(T).Name}")
        };
}
