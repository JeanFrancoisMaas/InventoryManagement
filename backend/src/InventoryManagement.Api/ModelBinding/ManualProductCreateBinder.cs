using InventoryManagement.Application.DTOs;

namespace InventoryManagement.Api.ModelBinding;

public static class ManualProductCreateBinder
{
  public static async Task<(CreateProductRequest? Request, string? Error)> BindFromFormAsync(HttpRequest request)
    {
        if (!request.HasFormContentType)
        {
            return (null, "Content-Type must be multipart/form-data or application/x-www-form-urlencoded.");
        }

        var form = await request.ReadFormAsync();

        var name = form["name"].ToString();
        var description = form["description"].ToString();
        var sku = form["sku"].ToString();
        var priceText = form["price"].ToString();
        var quantityText = form["quantity"].ToString();
        var categoryIdText = form["categoryId"].ToString();

        if (string.IsNullOrWhiteSpace(name))
        {
            return (null, "Field 'name' is required.");
        }

        if (string.IsNullOrWhiteSpace(sku))
        {
            return (null, "Field 'sku' is required.");
        }

        if (!decimal.TryParse(priceText, out var price))
        {
            return (null, "Field 'price' must be a valid decimal.");
        }

        if (!int.TryParse(quantityText, out var quantity))
        {
            return (null, "Field 'quantity' must be a valid integer.");
        }

        if (!Guid.TryParse(categoryIdText, out var categoryId))
        {
            return (null, "Field 'categoryId' must be a valid GUID.");
        }

        return (new CreateProductRequest(
            name,
            description ?? string.Empty,
            sku,
            price,
            quantity,
            categoryId), null);
    }
}
