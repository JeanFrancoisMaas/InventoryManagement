namespace InventoryManagement.Domain.Entities;

public class Product : IComparable<Product>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public Guid CategoryId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Category? Category { get; set; }

    public int CompareTo(Product? other)
    {
        if (other is null)
        {
            return 1;
        }

        var nameCompare = string.Compare(Name, other.Name, StringComparison.OrdinalIgnoreCase);
        if (nameCompare != 0)
        {
            return nameCompare;
        }

        var priceCompare = Price.CompareTo(other.Price);
        if (priceCompare != 0)
        {
            return priceCompare;
        }

        return string.Compare(Sku, other.Sku, StringComparison.OrdinalIgnoreCase);
    }
}
