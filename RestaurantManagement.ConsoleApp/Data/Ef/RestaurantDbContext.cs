using Microsoft.EntityFrameworkCore;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using RestaurantManagement.ConsoleApp.Model; // add employee namespace

namespace RestaurantManagement.ConsoleApp.Data.Ef
{
    public class RestaurantDbContext : DbContext // changed to public for design-time factory
    {
        public RestaurantDbContext(DbContextOptions<RestaurantDbContext> options) : base(options) { }

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Table> Tables => Set<Table>();
        public DbSet<Reservation> Reservations => Set<Reservation>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Bill> Bills => Set<Bill>();
        public DbSet<MenuItem> MenuItems => Set<MenuItem>();
        public DbSet<MenuCategory> MenuCategories => Set<MenuCategory>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<HourlyEmployee> HourlyEmployees => Set<HourlyEmployee>();
        public DbSet<SalariedEmployee> SalariedEmployees => Set<SalariedEmployee>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="modelBuilder"></param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Keys
            modelBuilder.Entity<Customer>().HasKey(x => x.Id);
            modelBuilder.Entity<Table>().HasKey(x => x.Id);
            modelBuilder.Entity<Reservation>().HasKey(x => x.Id);
            modelBuilder.Entity<Order>().HasKey(x => x.Id);
            modelBuilder.Entity<OrderItem>().HasKey(x => x.Id);
            modelBuilder.Entity<Bill>().HasKey(x => x.Id);
            modelBuilder.Entity<MenuItem>().HasKey(x => x.Id);
            modelBuilder.Entity<MenuCategory>().HasKey(x => x.Id);
            modelBuilder.Entity<Employee>().HasKey(e => e.Id);

            // Table-Per-Type (TPT) mapping
            modelBuilder.Entity<Employee>().ToTable("Employees");
            modelBuilder.Entity<HourlyEmployee>().ToTable("HourlyEmployees");
            modelBuilder.Entity<SalariedEmployee>().ToTable("SalariedEmployees");

            // Order -> OrderItems
            modelBuilder.Entity<Order>()
                .HasMany(o => o.Items)
                .WithOne()
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Reservation status string
            modelBuilder.Entity<Reservation>()
                .Property(r => r.Status)
                .HasMaxLength(32);

            // Decimal precision
            modelBuilder.Entity<MenuItem>().Property(p => p.Price).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<OrderItem>().Property(p => p.UnitPrice).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Bill>().Property(p => p.Subtotal).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Bill>().Property(p => p.TaxAmount).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Bill>().Property(p => p.DiscountAmount).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Bill>().Property(p => p.TotalAmount).HasColumnType("decimal(18,2)");

            modelBuilder.Entity<HourlyEmployee>();
            modelBuilder.Entity<SalariedEmployee>();

            base.OnModelCreating(modelBuilder);
        }
    }
}
