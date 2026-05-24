using InventoryManagement.Application.DTOs;
using InventoryManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CategoriesController : ControllerBase
{
    private readonly CategoryService _categoryService;

    public CategoriesController(CategoryService categoryService) =>
        _categoryService = categoryService;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetCategories(CancellationToken cancellationToken)
    {
        var categories = await _categoryService.GetAllAsync(cancellationToken);
        return Ok(categories);
    }

    [HttpGet("tree")]
    public async Task<ActionResult<IReadOnlyList<CategoryTreeNodeDto>>> GetCategoryTree(
        CancellationToken cancellationToken)
    {
        var tree = await _categoryService.GetTreeAsync(cancellationToken);
        return Ok(tree);
    }

    [HttpPost]
    public async Task<ActionResult<CategoryDto>> CreateCategory(
        [FromBody] CreateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var (category, error) = await _categoryService.CreateAsync(request, cancellationToken);
        if (error is not null)
        {
            return BadRequest(new { error });
        }

        return CreatedAtAction(nameof(GetCategories), new { id = category!.Id }, category);
    }
}
