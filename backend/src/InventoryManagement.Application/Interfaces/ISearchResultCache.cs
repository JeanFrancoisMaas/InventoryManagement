using InventoryManagement.Application.DTOs;

namespace InventoryManagement.Application.Interfaces;

public interface ISearchResultCache
{
    bool TryGet(string cacheKey, out IReadOnlyList<ProductDto>? results);
    void Set(string cacheKey, IReadOnlyList<ProductDto> results);
    void InvalidateAll();
}
