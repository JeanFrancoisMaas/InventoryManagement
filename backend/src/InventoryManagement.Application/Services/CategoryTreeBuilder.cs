using InventoryManagement.Application.DTOs;
using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Services;

public static class CategoryTreeBuilder
{
    public static IReadOnlyList<CategoryTreeNodeDto> BuildTree(IEnumerable<Category> categories)
    {
        var categoryList = categories.ToList();
        var childrenByParent = categoryList
            .Where(c => c.ParentCategoryId.HasValue)
            .GroupBy(c => c.ParentCategoryId!.Value)
            .ToDictionary(g => g.Key, g => g.ToList());

        CategoryTreeNodeDto BuildNode(Category category)
        {
            var children = childrenByParent.TryGetValue(category.Id, out var childList)
                ? childList
                : new List<Category>();

            return new CategoryTreeNodeDto(
                category.Id,
                category.Name,
                category.Description,
                children
                    .OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
                    .Select(BuildNode)
                    .ToList());
        }

        return categoryList
            .Where(c => c.ParentCategoryId is null)
            .OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
            .Select(BuildNode)
            .ToList();
    }
}
