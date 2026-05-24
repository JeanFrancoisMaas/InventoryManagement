using InventoryManagement.Application.DTOs;
using InventoryManagement.Application.Interfaces;

namespace InventoryManagement.Infrastructure.Caching;

public sealed class DictionarySearchResultCache : ISearchResultCache
{
    private readonly Dictionary<string, IReadOnlyList<ProductDto>> _cache = new(StringComparer.Ordinal);
    private readonly object _lock = new();

    public bool TryGet(string cacheKey, out IReadOnlyList<ProductDto>? results)
    {
        lock (_lock)
        {
            return _cache.TryGetValue(cacheKey, out results);
        }
    }

    public void Set(string cacheKey, IReadOnlyList<ProductDto> results)
    {
        lock (_lock)
        {
            _cache[cacheKey] = results;
        }
    }

    public void InvalidateAll()
    {
        lock (_lock)
        {
            _cache.Clear();
        }
    }
}
