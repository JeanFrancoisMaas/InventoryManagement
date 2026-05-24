using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Infrastructure.Data;

public static class SeedData
{
    public static void Initialize(AppDbContext context)
    {
        if (context.Products.Any())
        {
            return;
        }

        var electronics = new Category
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111101"),
            Name = "Electronics",
            Description = "Electronic devices and accessories"
        };

        var computers = new Category
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111102"),
            Name = "Computers",
            Description = "Laptops, desktops, and peripherals",
            ParentCategoryId = electronics.Id
        };

        var office = new Category
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111103"),
            Name = "Office Supplies",
            Description = "General office items"
        };

        context.Categories.AddRange(electronics, computers, office);

        var now = DateTime.UtcNow;
        context.Products.AddRange(
            new Product
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222201"),
                Name = "Laptop Pro 15",
                Description = "High-performance laptop with 16GB RAM",
                Sku = "LAP-PRO-15",
                Price = 1299.99m,
                Quantity = 25,
                CategoryId = computers.Id,
                CreatedAt = now,
                UpdatedAt = now
            },
            new Product
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222202"),
                Name = "Wireless Mouse",
                Description = "Ergonomic wireless mouse",
                Sku = "MOU-WLS-01",
                Price = 29.99m,
                Quantity = 150,
                CategoryId = electronics.Id,
                CreatedAt = now,
                UpdatedAt = now
            },
            new Product
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222203"),
                Name = "Notebook A5",
                Description = "Ruled notebook, 200 pages",
                Sku = "NB-A5-200",
                Price = 4.99m,
                Quantity = 500,
                CategoryId = office.Id,
                CreatedAt = now,
                UpdatedAt = now
            });

        context.SaveChanges();
    }
}
