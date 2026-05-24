namespace InventoryManagement.Application.DTOs;

public sealed record ProductDto(
    Guid Id,
    string Name,
    string Description,
    string Sku,
    decimal Price,
    int Quantity,
    Guid CategoryId,
    string? CategoryName,
    DateTime CreatedAt,
    DateTime UpdatedAt);

public sealed record CreateProductRequest(
    string Name,
    string Description,
    string Sku,
    decimal Price,
    int Quantity,
    Guid CategoryId);

public sealed record UpdateProductRequest(
    string Name,
    string Description,
    string Sku,
    decimal Price,
    int Quantity,
    Guid CategoryId);

public sealed record ProductListQuery(
    int Page = 1,
    int PageSize = 10,
    Guid? CategoryId = null,
    string? Search = null,
    string? SortBy = null,
    bool SortDescending = false);

public sealed record PagedProductResponse(
    IReadOnlyList<ProductDto> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);

public sealed record ProductExportDto(
    Guid Id,
    string Name,
    string Sku,
    decimal Price,
    int Quantity,
    string CategoryName);
