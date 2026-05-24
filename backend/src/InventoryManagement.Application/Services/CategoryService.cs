using InventoryManagement.Application.DTOs;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.Validation;
using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Services;

public sealed class CategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository) =>
        _categoryRepository = categoryRepository;

    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _categoryRepository.GetAllAsync(cancellationToken);
        return categories
            .Select(c => new CategoryDto(c.Id, c.Name, c.Description, c.ParentCategoryId))
            .OrderBy(c => c.Name)
            .ToList();
    }

    public async Task<IReadOnlyList<CategoryTreeNodeDto>> GetTreeAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _categoryRepository.GetAllAsync(cancellationToken);
        return CategoryTreeBuilder.BuildTree(categories);
    }

    public async Task<(CategoryDto? Category, string? Error)> CreateAsync(
        CreateCategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = RequestValidator.ValidateCreateCategory(request);
        if (!validation.IsValid)
        {
            return (null, validation.ErrorMessage);
        }

        if (request.ParentCategoryId.HasValue &&
            !await _categoryRepository.ExistsAsync(request.ParentCategoryId.Value, cancellationToken))
        {
            return (null, "Parent category not found.");
        }

        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            ParentCategoryId = request.ParentCategoryId
        };

        await _categoryRepository.AddAsync(category, cancellationToken);

        return (new CategoryDto(category.Id, category.Name, category.Description, category.ParentCategoryId), null);
    }
}
