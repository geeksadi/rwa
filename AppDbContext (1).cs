using Microsoft.EntityFrameworkCore;
using ShopApi.Domain.Entities;

namespace ShopApi.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Customer>  Customers  => Set<Customer>();
    public DbSet<Category>  Categories => Set<Category>();
    public DbSet<Product>   Products   => Set<Product>();
    public DbSet<Order>     Orders     => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Review>    Reviews    => Set<Review>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Customer>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.FirstName).IsRequired().HasMaxLength(100);
            e.Property(x => x.LastName).IsRequired().HasMaxLength(100);
            e.Property(x => x.Email).IsRequired().HasMaxLength(200);
            e.HasIndex(x => x.Email).IsUnique();
        });

        mb.Entity<Category>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(100);
        });

        mb.Entity<Product>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(200);
            e.Property(x => x.Price).HasColumnType("TEXT");
            e.HasOne(x => x.Category)
             .WithMany(c => c.Products)
             .HasForeignKey(x => x.CategoryId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<Order>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.TotalAmount).HasColumnType("TEXT");
            e.Property(x => x.Status).HasConversion<string>();
            e.HasOne(x => x.Customer)
             .WithMany(c => c.Orders)
             .HasForeignKey(x => x.CustomerId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        mb.Entity<OrderItem>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.UnitPrice).HasColumnType("TEXT");
            e.HasOne(x => x.Order)
             .WithMany(o => o.OrderItems)
             .HasForeignKey(x => x.OrderId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Product)
             .WithMany(p => p.OrderItems)
             .HasForeignKey(x => x.ProductId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<Review>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Comment).HasMaxLength(1000);
            e.HasOne(x => x.Product)
             .WithMany(p => p.Reviews)
             .HasForeignKey(x => x.ProductId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Customer)
             .WithMany(c => c.Reviews)
             .HasForeignKey(x => x.CustomerId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        mb.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Electronics",  Description = "Gadgets and devices" },
            new Category { Id = 2, Name = "Clothing",     Description = "Apparel and accessories" },
            new Category { Id = 3, Name = "Books",        Description = "Printed and digital books" }
        );

        mb.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Laptop Pro 15",  Description = "High-performance laptop", Price = 1299.99m, Stock = 50,  CategoryId = 1, CreatedAt = new DateTime(2024,1,1,0,0,0,DateTimeKind.Utc) },
            new Product { Id = 2, Name = "Wireless Mouse", Description = "Ergonomic mouse",         Price = 29.99m,   Stock = 200, CategoryId = 1, CreatedAt = new DateTime(2024,1,1,0,0,0,DateTimeKind.Utc) },
            new Product { Id = 3, Name = "C# in Depth",    Description = "Advanced C# book",        Price = 49.99m,   Stock = 100, CategoryId = 3, CreatedAt = new DateTime(2024,1,1,0,0,0,DateTimeKind.Utc) }
        );
    }
}
