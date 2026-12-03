
using eCommerce.Domain;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.Dal;

public class ECommerceDbContext : DbContext
{
    public ECommerceDbContext()
    {
    }

    public ECommerceDbContext(
        DbContextOptions<ECommerceDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categorys { get; set; }

    public DbSet<Product> Products { get; set; }

    public DbSet<Customer> Customers { get; set; }

    public DbSet<CartItem> CartItems { get; set; }

    public DbSet<Cart> Carts { get; set; }

    // New order tables
    public DbSet<CustomerOrder> CustomerOrders { get; set; }

    public DbSet<CustomerOrderItem> CustomerOrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CustomerOrder>(entity =>
        {
            entity.HasIndex(o => o.OrderNumber)
                .IsUnique();

            entity.HasIndex(o => o.RazorpayOrderId)
                .IsUnique();

            entity.Property(o => o.Subtotal)
                .HasPrecision(18, 2);

            entity.Property(o => o.DiscountAmount)
                .HasPrecision(18, 2);

            entity.Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            entity.HasOne(o => o.Customer)
                .WithMany()
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(o => o.Items)
                .WithOne(i => i.CustomerOrder)
                .HasForeignKey(i => i.CustomerOrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CustomerOrderItem>(entity =>
        {
            entity.Property(i => i.UnitPrice)
                .HasPrecision(18, 2);

            entity.Property(i => i.LineSubtotal)
                .HasPrecision(18, 2);

            entity.Property(i => i.DiscountAmount)
                .HasPrecision(18, 2);

            entity.Property(i => i.LineTotal)
                .HasPrecision(18, 2);
        });
    }

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                @"Server=DESKTOP-UB8AP4D\SQLEXPRESS;Database=BajajEcomDbNov26Db;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
        }
    }
}
