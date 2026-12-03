using Bajaj.corporate.Events.Domain;
using Microsoft.EntityFrameworkCore;
namespace Bajaj.corporate.Events.Dal;
public class PoDbContext : DbContext
{
    public PoDbContext(DbContextOptions<PoDbContext> options) : base(options) { }
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<EventCategory> EventCategories => Set<EventCategory>();
    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<EventSession> EventSessions => Set<EventSession>();
    public DbSet<EventRegistration> EventRegistrations => Set<EventRegistration>();
    public DbSet<EventFeedback> EventFeedbacks => Set<EventFeedback>();

    public PoDbContext()
    {
    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(@"Server=DESKTOP-UB8AP4D\SQLEXPRESS;Database=BajajEventsDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");
        }
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Organization>().HasIndex(x => x.Domain).IsUnique()
            .HasFilter("[Domain] IS NOT NULL");
        modelBuilder.Entity<Department>().HasIndex(x => new { x.OrganizationId, x.Name }).IsUnique();
        modelBuilder.Entity<Employee>().HasIndex(x => x.EmployeeCode).IsUnique();
        modelBuilder.Entity<Employee>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<Employee>().HasIndex(x => x.UserId).IsUnique();

        modelBuilder.Entity<User>().HasIndex(x => x.UserName).IsUnique();
        modelBuilder.Entity<Role>().HasIndex(x => x.RoleName).IsUnique();

        modelBuilder.Entity<Employee>()
            .HasOne(x => x.User).WithOne(x => x.Employee)
            .HasForeignKey<Employee>(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Employee>()
            .HasOne(x => x.Organization).WithMany(x => x.Employees)
            .HasForeignKey(x => x.OrganizationId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Employee>()
            .HasOne(x => x.Department).WithMany(x => x.Employees)
            .HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Department>()
            .HasOne(x => x.Organization).WithMany(x => x.Departments)
            .HasForeignKey(x => x.OrganizationId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<EventCategory>()
            .HasOne(x => x.Organization).WithMany(x => x.EventCategories)
            .HasForeignKey(x => x.OrganizationId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Venue>()
            .HasOne(x => x.Organization).WithMany(x => x.Venues)
            .HasForeignKey(x => x.OrganizationId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<User>()
            .HasOne(x => x.Role).WithMany(x => x.Users)
            .HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Event>()
            .HasOne(x => x.Organization).WithMany(x => x.Events)
            .HasForeignKey(x => x.OrganizationId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Event>()
            .HasOne(x => x.Category).WithMany(x => x.Events)
            .HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Event>()
            .HasOne(x => x.Venue).WithMany(x => x.Events)
            .HasForeignKey(x => x.VenueId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Event>()
            .HasOne(x => x.Organizer).WithMany(x => x.OrganizedEvents)
            .HasForeignKey(x => x.OrganizerId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EventSession>()
            .HasOne(x => x.Event).WithMany(x => x.Sessions)
            .HasForeignKey(x => x.EventId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<EventRegistration>()
            .HasOne(x => x.Event).WithMany(x => x.Registrations)
            .HasForeignKey(x => x.EventId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<EventRegistration>()
            .HasOne(x => x.Employee).WithMany(x => x.EventRegistrations)
            .HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<EventFeedback>()
            .HasOne(x => x.Event).WithMany(x => x.Feedbacks)
            .HasForeignKey(x => x.EventId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<EventFeedback>()
            .HasOne(x => x.Employee).WithMany(x => x.EventFeedbacks)
            .HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EventRegistration>().HasIndex(x => x.QrCodeToken).IsUnique();
        modelBuilder.Entity<EventRegistration>().HasIndex(x => new { x.EventId, x.EmployeeId }).IsUnique();
        modelBuilder.Entity<EventFeedback>().HasIndex(x => new { x.EventId, x.EmployeeId }).IsUnique();

        modelBuilder.Entity<Venue>().Property(x => x.LocationType).HasConversion<string>();
        modelBuilder.Entity<Event>().Property(x => x.Status).HasConversion<string>();
        modelBuilder.Entity<EventRegistration>().Property(x => x.Status).HasConversion<string>();
    }
}
