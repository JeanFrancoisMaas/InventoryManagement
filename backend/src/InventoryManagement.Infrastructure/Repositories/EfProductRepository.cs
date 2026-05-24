using System.Linq.Expressions;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Repositories;
using InventoryManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Infrastructure.Repositories;

public sealed class EfProductRepository : Repository<Product>, IProductRepository
{
    private readonly AppDbContext _context;

    public EfProductRepository(AppDbContext context) => _context = context;

    public IQueryable<Product> Query() => _context.Products.AsQueryable();

    public override async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _context.Products.FindAsync([id], cancellationToken);

    public override async Task<IReadOnlyList<Product>> FindAsync(
        Expression<Func<Product, bool>> predicate,
        CancellationToken cancellationToken = default) =>
        await _context.Products.Where(predicate).ToListAsync(cancellationToken);

    public override async Task<Product> AddAsync(Product entity, CancellationToken cancellationToken = default)
    {
        _context.Products.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public override async Task UpdateAsync(Product entity, CancellationToken cancellationToken = default)
    {
        _context.Products.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public override async Task DeleteAsync(Product entity, CancellationToken cancellationToken = default)
    {
        _context.Products.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default) =>
        _context.Products.CountAsync(cancellationToken);
}
