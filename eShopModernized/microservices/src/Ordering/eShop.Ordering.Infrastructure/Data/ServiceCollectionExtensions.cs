using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace eShop.Ordering.Infrastructure.Data;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddOrderingDbContext(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<OrderingDBContext>(options =>
            options.UseSqlServer(connectionString));
        
        services.TryAddTransient<IOrderingRepository, OrderingRepository>();
        
        return services;
    }
}
