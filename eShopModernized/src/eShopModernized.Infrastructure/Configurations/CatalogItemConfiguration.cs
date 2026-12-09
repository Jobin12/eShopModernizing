using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using eShopModernized.Domain.Entities;

namespace eShopModernized.Infrastructure.Configurations;

public class CatalogItemConfiguration : IEntityTypeConfiguration<CatalogItem>
{
    public void Configure(EntityTypeBuilder<CatalogItem> builder)
    {
        builder.ToTable("Catalog");

        builder.Property(e => e.Id)
            .ValueGeneratedOnAdd();

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Description)
            .HasMaxLength(500);

        builder.Property(e => e.Price)
            .HasColumnType("decimal(18,2)");

        builder.Property(e => e.PictureFileName)
            .HasMaxLength(100);

        builder.HasOne(e => e.CatalogType)
            .WithMany()
            .HasForeignKey(e => e.CatalogTypeId);

        builder.HasOne(e => e.CatalogBrand)
            .WithMany()
            .HasForeignKey(e => e.CatalogBrandId);

        builder.Property(e => e.AvailableStock).HasDefaultValue(0);
        builder.Property(e => e.RestockThreshold).HasDefaultValue(10);
        builder.Property(e => e.MaxStockThreshold).HasDefaultValue(100);
        builder.Property(e => e.OnReorder).HasDefaultValue(false);
    }
}
