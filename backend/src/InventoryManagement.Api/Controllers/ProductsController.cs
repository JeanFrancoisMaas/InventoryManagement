using InventoryManagement.Application.DTOs;
using InventoryManagement.Application.Services;
using InventoryManagement.Api.ModelBinding;
using InventoryManagement.Api.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InventoryManagement.Application.Interfaces;

namespace InventoryManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductsController : ControllerBase
{
    private readonly ProductService _productService;
    private readonly IProductRepository _productRepository;

    public ProductsController(ProductService productService, IProductRepository productRepository)
    {
        _productService = productService;
        _productRepository = productRepository;
    }

    [HttpGet]
    public async Task<ActionResult<PagedProductResponse>> GetProducts(
        [FromQuery] ProductListQuery query,
        CancellationToken cancellationToken)
    {
        var result = await _productService.GetPagedAsync(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductDto>> GetProduct(Guid id, CancellationToken cancellationToken)
    {
        var product = await _productService.GetByIdAsync(id, cancellationToken);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> CreateProduct(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        var (product, error) = await _productService.CreateAsync(request, cancellationToken);
        if (error is not null)
        {
            return BadRequest(new { error });
        }

        return CreatedAtAction(nameof(GetProduct), new { id = product!.Id }, product);
    }

    /// <summary>
    /// POST /api/products/manual with form fields: name, description, sku, price, quantity, categoryId
    /// </summary>
    [HttpPost("manual")]
    public async Task<ActionResult<ProductDto>> CreateProductManual(CancellationToken cancellationToken)
    {
        var (request, bindError) = await ManualProductCreateBinder.BindFromFormAsync(Request);
        if (bindError is not null)
        {
            return BadRequest(new { error = bindError });
        }

        var (product, error) = await _productService.CreateAsync(request!, cancellationToken);
        if (error is not null)
        {
            return BadRequest(new { error });
        }

        return CreatedAtAction(nameof(GetProduct), new { id = product!.Id }, product);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProductDto>> UpdateProduct(
        Guid id,
        [FromBody] UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        var (product, error) = await _productService.UpdateAsync(id, request, cancellationToken);
        if (error is not null)
        {
            return error == "Product not found." ? NotFound(new { error }) : BadRequest(new { error });
        }

        return Ok(product);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteProduct(Guid id, CancellationToken cancellationToken)
    {
        var (success, error) = await _productService.DeleteAsync(id, cancellationToken);
        if (!success)
        {
            return NotFound(new { error });
        }

        return NoContent();
    }

    /// <summary>
    /// Custom JSON serialization (hand-built format, not System.Text.Json default output).
    /// </summary>
    [HttpGet("export")]
    public async Task<IActionResult> ExportProducts(CancellationToken cancellationToken)
    {
        var products = await _productRepository.Query()
            .Include(p => p.Category)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);

        var export = products.Select(p => new ProductExportDto(
            p.Id,
            p.Name,
            p.Sku,
            p.Price,
            p.Quantity,
            p.Category?.Name ?? "Uncategorized"));

        var json = ProductExportJsonSerializer.Serialize(export);
        return Content(json, "application/json");
    }
}
