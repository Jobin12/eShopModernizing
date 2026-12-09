using Microsoft.EntityFrameworkCore;

namespace eShop.Ordering.Infrastructure.Data;

public class OrderingDBContext : DbContext
{
    public OrderingDBContext(DbContextOptions<OrderingDBContext> options) : base(options)
    {
    }

    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Order>().ToTable("Orders");
        modelBuilder.Entity<OrderItem>().ToTable("OrderItems");
        
        modelBuilder.Entity<OrderItem>().Property(b => b.UnitPrice).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<Order>().Property(b => b.TotalPrice).HasColumnType("decimal(18,2)");
    }
}
