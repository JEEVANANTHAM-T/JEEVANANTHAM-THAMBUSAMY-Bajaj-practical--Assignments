using Microsoft.EntityFrameworkCore;
using PO.Entities;

namespace PO.DAL;

public class PoDbContext : DbContext
{
    public PoDbContext()
    {

    }

    public PoDbContext(DbContextOptions<PoDbContext> options) : base(options)
    {

    }

    public DbSet<Category> Categories { get; set; }

    public DbSet<Product> Products { get; set; }

    public DbSet<Customer> Customers { get; set; }

    public DbSet<Supplier> Suppliers { get; set; }

    public DbSet<Shipper> Shippers { get; set; }

    public DbSet<Employee> Employees { get; set; }

    public DbSet<Order> Orders { get; set; }

    public DbSet<OrderDetail> OrderDetails { get; set; }

    public DbSet<Invoice> Invoices { get; set; }


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(@"Server=DESKTOP-UB8AP4D\SQLEXPRESS;Database=EfCorePoDb3;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
        }
    }
}
