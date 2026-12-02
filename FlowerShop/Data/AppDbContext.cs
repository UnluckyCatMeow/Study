using FlowerShop.Models;
using Microsoft.EntityFrameworkCore;

namespace FlowerShop.Data;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductCategory> ProductCategories { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(c => c.Name).HasMaxLength(50).IsRequired();
            entity.Property(c => c.Description).HasMaxLength(255);
            entity.HasIndex(c => c.Name).IsUnique();
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(p => p.Name).HasMaxLength(100).IsRequired();
            entity.Property(p => p.Price).HasPrecision(10, 2);
            entity.Property(p => p.ImageUrl).HasMaxLength(255);
            entity.HasIndex(p => p.Name).IsUnique();

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("ck_products_price", "price > 0");
                t.HasCheckConstraint("ck_products_stock", "stock_quantity >= 0");
                t.HasCheckConstraint("ck_products_discount", "discount_percent BETWEEN 0 AND 90");
            });
        });

        modelBuilder.Entity<ProductCategory>(entity =>
        {
            entity.HasKey(pc => new { pc.ProductId, pc.CategoryId });

            entity.HasOne(pc => pc.Product)
                  .WithMany(p => p.ProductCategories)
                  .HasForeignKey(pc => pc.ProductId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(pc => pc.Category)
                  .WithMany(c => c.ProductCategories)
                  .HasForeignKey(pc => pc.CategoryId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.Property(c => c.LastName).HasMaxLength(50).IsRequired();
            entity.Property(c => c.FirstName).HasMaxLength(50).IsRequired();
            entity.Property(c => c.Phone).HasMaxLength(13).IsRequired();
            entity.Property(c => c.Email).HasMaxLength(100);
            entity.HasIndex(c => c.Phone).IsUnique();
            entity.HasIndex(c => c.Email).IsUnique();

            entity.ToTable(t =>
                t.HasCheckConstraint("ck_customers_phone", @"phone ~ '^\+380[0-9]{9}$'"));
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.Property(o => o.DeliveryAddress).HasMaxLength(255);
            entity.Property(o => o.CardText).HasMaxLength(255);
            entity.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);

            entity.HasOne(o => o.Customer)
                  .WithMany(c => c.Orders)
                  .HasForeignKey(o => o.CustomerId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("ck_orders_status",
                    "status IN ('New', 'InProgress', 'Delivered', 'Cancelled')");
                t.HasCheckConstraint("ck_orders_delivery_date",
                    "delivery_date IS NULL OR delivery_date::date >= created_at::date");
            });
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(oi => new { oi.OrderId, oi.ProductId });
            entity.Property(oi => oi.UnitPrice).HasPrecision(10, 2);

            entity.HasOne(oi => oi.Order)
                  .WithMany(o => o.OrderItems)
                  .HasForeignKey(oi => oi.OrderId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(oi => oi.Product)
                  .WithMany(p => p.OrderItems)
                  .HasForeignKey(oi => oi.ProductId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("ck_order_items_quantity", "quantity > 0");
                t.HasCheckConstraint("ck_order_items_unit_price", "unit_price >= 0");
            });
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(u => u.Username).HasMaxLength(50).IsRequired();
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.HasIndex(u => u.Username).IsUnique();
        });
    }
}