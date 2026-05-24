using System.Linq.Expressions;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Repositories;
using InventoryManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Infrastructure.Repositories;

public sealed class EfCategoryRepository : Repository<Category>, ICategoryRepository
{
    private readonly AppDbContext _context;

    public EfCategoryRepository(AppDbContext context) => _context = context;

    public override async Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _context.Categories.FindAsync([id], cancellationToken);

    public override async Task<IReadOnlyList<Category>> FindAsync(
        Expression<Func<Category, bool>> predicate,
        CancellationToken cancellationToken = default) =>
        await _context.Categories.Where(predicate).ToListAsync(cancellationToken);

    public override async Task<Category> AddAsync(Category entity, CancellationToken cancellationToken = default)
    {
        _context.Categories.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public override async Task UpdateAsync(Category entity, CancellationToken cancellationToken = default)
    {
        _context.Categories.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public override async Task DeleteAsync(Category entity, CancellationToken cancellationToken = default)
    {
        _context.Categories.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> WouldCreateCycleAsync(
        Guid categoryId,
        Guid? newParentId,
        CancellationToken cancellationToken = default)
    {
        if (!newParentId.HasValue)
        {
            return false;
        }

        if (newParentId.Value == categoryId)
        {
            return true;
        }

        var categories = await _context.Categories.AsNoTracking().ToListAsync(cancellationToken);
        var current = newParentId;

        while (current.HasValue)
        {
            if (current.Value == categoryId)
            {
                return true;
            }

            current = categories.FirstOrDefault(c => c.Id == current.Value)?.ParentCategoryId;
        }

        return false;
    }
}
