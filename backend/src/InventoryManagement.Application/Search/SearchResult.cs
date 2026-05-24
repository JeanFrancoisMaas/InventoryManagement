namespace InventoryManagement.Application.Search;

public sealed record SearchResult<T>(T Item, double Score) where T : class;
