using InventoryManagement.Application.DTOs;
using InventoryManagement.Application.Extensions;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.Search;
using InventoryManagement.Application.Validation;
using InventoryManagement.Domain.Common;
using InventoryManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Application.Services;

public sealed class ProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ProductSearchEngine<ProductSearchAdapter> _searchEngine;
    private readonly ISearchResultCache _searchCache;

    public ProductService(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        ProductSearchEngine<ProductSearchAdapter> searchEngine,
        ISearchResultCache searchCache)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _searchEngine = searchEngine;
        _searchCache = searchCache;
    }

    public async Task<PagedProductResponse> GetPagedAsync(ProductListQuery query, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var cacheKey = $"search:{query.Search}:{query.CategoryId}:{page}:{pageSize}";
            if (_searchCache.TryGet(cacheKey, out var cached) && cached is not null)
            {
                return new PagedProductResponse(cached, page, pageSize, cached.Count, 1);
            }

            var searchResults = await SearchProductsAsync(query.Search, query.CategoryId, cancellationToken);
            _searchCache.Set(cacheKey, searchResults);

            var paged = searchResults
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedProductResponse(paged, page, pageSize, searchResults.Count,
                (int)Math.Ceiling(searchResults.Count / (double)pageSize));
        }

        var dbQuery = _productRepository.Query()
            .Include(p => p.Category)
            .ApplyProductFilters(query.CategoryId, null, null)
            .SortProducts(query.SortBy, query.SortDescending);

        var totalCount = await dbQuery.CountAsync(cancellationToken);
        var items = await dbQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedProductResponse(
            items.Select(MapToDto).ToList(),
            page,
            pageSize,
            totalCount,
            (int)Math.Ceiling(totalCount / (double)pageSize));
    }

    public async Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.Query()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        return product is null ? null : MapToDto(product);
    }

    public async Task<(ProductDto? Product, string? Error)> CreateAsync(
        CreateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = RequestValidator.ValidateCreateProduct(request);
        if (!validation.IsValid)
        {
            return (null, validation.ErrorMessage);
        }

        if (!await _categoryRepository.ExistsAsync(request.CategoryId, cancellationToken))
        {
            return (null, "Category not found.");
        }

        var now = DateTime.UtcNow;
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            Sku = request.Sku.Trim(),
            Price = request.Price,
            Quantity = request.Quantity,
            CategoryId = request.CategoryId,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _productRepository.AddAsync(product, cancellationToken);
        _searchCache.InvalidateAll();

        var created = await GetByIdAsync(product.Id, cancellationToken);
        return (created, null);
    }

    public async Task<(ProductDto? Product, string? Error)> UpdateAsync(
        Guid id,
        UpdateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = RequestValidator.ValidateUpdateProduct(request);
        if (!validation.IsValid)
        {
            return (null, validation.ErrorMessage);
        }

        var product = await _productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return (null, "Product not found.");
        }

        if (!await _categoryRepository.ExistsAsync(request.CategoryId, cancellationToken))
        {
            return (null, "Category not found.");
        }

        product.Name = request.Name.Trim();
        product.Description = request.Description.Trim();
        product.Sku = request.Sku.Trim();
        product.Price = request.Price;
        product.Quantity = request.Quantity;
        product.CategoryId = request.CategoryId;
        product.UpdatedAt = DateTime.UtcNow;

        await _productRepository.UpdateAsync(product, cancellationToken);
        _searchCache.InvalidateAll();

        var updated = await GetByIdAsync(id, cancellationToken);
        return (updated, null);
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return (false, "Product not found.");
        }

        await _productRepository.DeleteAsync(product, cancellationToken);
        _searchCache.InvalidateAll();
        return (true, null);
    }

    public async Task<IReadOnlyList<ProductDto>> SearchProductsAsync(
        string searchTerm,
        Guid? categoryId = null,
        CancellationToken cancellationToken = default)
    {
        var products = await _productRepository.Query()
            .Include(p => p.Category)
            .Where(p => !categoryId.HasValue || p.CategoryId == categoryId.Value)
            .ToListAsync(cancellationToken);

        var adapters = products.Select(p => new ProductSearchAdapter(p)).ToList();
        var results = _searchEngine.Search(adapters, searchTerm);

        return results
            .Select(r => MapToDto(r.Item.Product))
            .ToList();
    }

    private static ProductDto MapToDto(Product product) =>
        new(
            product.Id,
            product.Name,
            product.Description,
            product.Sku,
            product.Price,
            product.Quantity,
            product.CategoryId,
            product.Category?.Name,
            product.CreatedAt,
            product.UpdatedAt);
}
