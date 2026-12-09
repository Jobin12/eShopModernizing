using eShopModernized.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace eShopModernized.Infrastructure;

public class CatalogDBContextFactory
{
    private readonly DbContextOptions<CatalogDBContext> _options;

    public CatalogDBContextFactory(IOptions<DbContextOptions<CatalogDBContext>> options)
    {
        _options = options.Value;
    }

    public CatalogDBContext CreateDbContext()
    {
        return new CatalogDBContext(_options);
    }
}
