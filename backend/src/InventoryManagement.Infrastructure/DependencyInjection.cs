using InventoryManagement.Application.Interfaces;
using InventoryManagement.Application.Search;
using InventoryManagement.Application.Services;
using InventoryManagement.Infrastructure.Caching;
using InventoryManagement.Infrastructure.Data;
using InventoryManagement.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace InventoryManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseInMemoryDatabase("InventoryManagementDb"));

        services.AddSingleton<ProductSearchEngine<ProductSearchAdapter>>();
        services.AddSingleton<ISearchResultCache, DictionarySearchResultCache>();

        services.AddScoped<IProductRepository, EfProductRepository>();
        services.AddScoped<ICategoryRepository, EfCategoryRepository>();
        services.AddSingleton<IInventoryTransactionRepository, InMemoryInventoryTransactionRepository>();

        services.AddScoped<ProductService>();
        services.AddScoped<CategoryService>();
        services.AddScoped<InventoryService>();

        return services;
    }
}
