using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Extensions;

public static class ProductQueryExtensions
{
    public static IQueryable<Product> FilterByCategory(
        this IQueryable<Product> query,
        Guid? categoryId) =>
        categoryId.HasValue
            ? query.Where(p => p.CategoryId == categoryId.Value)
            : query;

    public static IQueryable<Product> FilterByNameContains(
        this IQueryable<Product> query,
        string? name) =>
        string.IsNullOrWhiteSpace(name)
            ? query
            : query.Where(p => p.Name.Contains(name));

    public static IQueryable<Product> FilterByMinimumQuantity(
        this IQueryable<Product> query,
        int? minimumQuantity) =>
        minimumQuantity.HasValue
            ? query.Where(p => p.Quantity >= minimumQuantity.Value)
            : query;

    public static IQueryable<Product> ApplyProductFilters(
        this IQueryable<Product> query,
        Guid? categoryId,
        string? name,
        int? minimumQuantity) =>
        query
            .FilterByCategory(categoryId)
            .FilterByNameContains(name)
            .FilterByMinimumQuantity(minimumQuantity);

    public static IOrderedQueryable<Product> SortProducts(
        this IQueryable<Product> query,
        string? sortBy,
        bool descending = false)
    {
        return sortBy?.ToLowerInvariant() switch
        {
            "price" => descending
                ? query.OrderByDescending(p => p.Price)
                : query.OrderBy(p => p.Price),
            "quantity" => descending
                ? query.OrderByDescending(p => p.Quantity)
                : query.OrderBy(p => p.Quantity),
            "sku" => descending
                ? query.OrderByDescending(p => p.Sku)
                : query.OrderBy(p => p.Sku),
            "created" => descending
                ? query.OrderByDescending(p => p.CreatedAt)
                : query.OrderBy(p => p.CreatedAt),
            _ => descending
                ? query.OrderByDescending(p => p.Name)
                : query.OrderBy(p => p.Name)
        };
    }
}
