using System.Reflection;
using Microsoft.EntityFrameworkCore;
using eShopModernized.Domain.Entities;

namespace eShopModernized.Infrastructure.Data;

public class CatalogDBContext : DbContext
{
    public CatalogDBContext(DbContextOptions<CatalogDBContext> options) : base(options)
    {
    }

    public DbSet<CatalogItem> CatalogItems { get; set; } = default!;
    public DbSet<CatalogBrand> CatalogBrands { get; set; } = default!;
    public DbSet<CatalogType> CatalogTypes { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
