using InventoryManagement.Application.DTOs;

namespace InventoryManagement.Application.Validation;

public static class RequestValidator
{
    public static ValidationResult ValidateCreateProduct(CreateProductRequest request) =>
        request switch
        {
            { Name: null or "" } => ValidationResult.Fail("Name is required."),
            { Sku: null or "" } => ValidationResult.Fail("SKU is required."),
            { Price: < 0 } => ValidationResult.Fail("Price cannot be negative."),
            { Quantity: < 0 } => ValidationResult.Fail("Quantity cannot be negative."),
            { CategoryId: var id } when id == Guid.Empty => ValidationResult.Fail("CategoryId is required."),
            _ => ValidationResult.Ok()
        };

    public static ValidationResult ValidateUpdateProduct(UpdateProductRequest request) =>
        request switch
        {
            { Name: null or "" } => ValidationResult.Fail("Name is required."),
            { Sku: null or "" } => ValidationResult.Fail("SKU is required."),
            { Price: < 0 } => ValidationResult.Fail("Price cannot be negative."),
            { Quantity: < 0 } => ValidationResult.Fail("Quantity cannot be negative."),
            { CategoryId: var id } when id == Guid.Empty => ValidationResult.Fail("CategoryId is required."),
            _ => ValidationResult.Ok()
        };

    public static ValidationResult ValidateCreateCategory(CreateCategoryRequest request) =>
        request switch
        {
            { Name: null or "" } => ValidationResult.Fail("Name is required."),
            _ => ValidationResult.Ok()
        };

    public static ValidationResult ValidateInventoryAdjustment(InventoryAdjustmentRequest request) =>
        request switch
        {
            { ProductId: var id } when id == Guid.Empty => ValidationResult.Fail("ProductId is required."),
            { Delta: 0 } => ValidationResult.Fail("Delta must be non-zero."),
            { Reason: null or "" } => ValidationResult.Fail("Reason is required."),
            _ => ValidationResult.Ok()
        };
}

public sealed record ValidationResult(bool IsValid, string? ErrorMessage)
{
    public static ValidationResult Ok() => new(true, null);
    public static ValidationResult Fail(string message) => new(false, message);
}
