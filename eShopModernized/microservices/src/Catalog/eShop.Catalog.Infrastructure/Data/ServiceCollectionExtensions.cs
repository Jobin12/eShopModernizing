using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace eShop.Catalog.Infrastructure.Data;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCatalogDbContext(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<CatalogDBContext>(options =>
            options.UseSqlServer(connectionString));
        
        services.TryAddTransient<ICatalogRepository, CatalogRepository>();
        
        return services;
    }
}
