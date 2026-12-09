using Microsoft.EntityFrameworkCore;

namespace eShop.Catalog.Infrastructure.Data;

public class CatalogDBContext : DbContext
{
    public CatalogDBContext(DbContextOptions<CatalogDBContext> options) : base(options)
    {
    }

    public DbSet<CatalogItem> CatalogItems { get; set; }
    public DbSet<CatalogBrand> CatalogBrands { get; set; }
    public DbSet<CatalogType> CatalogTypes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<CatalogItem>().ToTable("Catalog");
        modelBuilder.Entity<CatalogBrand>().ToTable("CatalogBrand");
        modelBuilder.Entity<CatalogType>().ToTable("CatalogType");
        
        modelBuilder.Entity<CatalogItem>().Property(b => b.Price).HasColumnType("decimal(18,2)");
    }
}
