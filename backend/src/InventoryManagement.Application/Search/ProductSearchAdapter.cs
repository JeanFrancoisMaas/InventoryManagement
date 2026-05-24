using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Search;

public sealed class ProductSearchAdapter : ISearchable
{
    public Product Product { get; }

    public ProductSearchAdapter(Product product) => Product = product;

    public IReadOnlyDictionary<string, string> GetSearchableFields() =>
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["name"] = Product.Name,
            ["description"] = Product.Description,
            ["sku"] = Product.Sku
        };
}
