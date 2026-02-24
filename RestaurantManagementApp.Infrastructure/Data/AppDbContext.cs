using Microsoft.EntityFrameworkCore;
using System;
using Models = RestaurantManagementApp.Domain.Models;
using Users = RestaurantManagementApp.Domain.Models.Users;
using Roles = RestaurantManagementApp.Domain.Models.Users.Rbac;
using Employees = RestaurantManagementApp.Domain.Models.Users.Employees;
using Contracts = RestaurantManagementApp.Domain.Models.Users.Contracts;
using Inventory = RestaurantManagementApp.Domain.Models.Inventory;
using Catalog = RestaurantManagementApp.Domain.Models.Catalog;
using Modifiers = RestaurantManagementApp.Domain.Models.Catalog.Modifiers;
using Orders = RestaurantManagementApp.Domain.Models.Orders;
using Payments = RestaurantManagementApp.Domain.Models.Payments;
using Authentication = RestaurantManagementApp.Domain.Models.Users.Authentication;
using RestaurantManagementApp.Infrastructure.Data.Configurations;

namespace RestaurantManagementApp.Infrastructure.Data
{
    public class AppDbContext : DbContext // kế thừa lớp DbContext của EF Core
    {

        /* === Khai báo các DbSet<T> tương ứng với các bảng trong database ===
        DbSet<T> là tập hợp các thực thể của kiểu T, tương ứng với một bảng trong database
        Các thao tác có thể thực hiện với DbSet<T>:
        - Truy vấn dữ liệu: sử dụng LINQ để truy vấn các thực thể trong DbSet<T>
        - Thêm mới: thêm các thực thể mới vào DbSet<T> và gọi SaveChanges() để lưu vào database
        - Cập nhật: sửa đổi các thực thể trong DbSet<T> và gọi SaveChanges() để lưu vào database
        - Xoá: xoá các thực thể khỏi DbSet<T> và gọi SaveChanges() để xoá khỏi database
        - Lưu thay đổi: gọi SaveChanges() để lưu tất cả các thay đổi (thêm, sửa, xoá) vào database
        - Các DbSet<T> được khai báo dưới dạng thuộc tính công khai (public) để có thể truy cập từ bên ngoài lớp AppDbContext
        - Các DbSet<T> được khởi tạo với null! để tránh cảnh báo về giá trị null (null-forgiving operator)
        - Convention: Tên của DbSet<T> thường là số nhiều của tên thực thể (entity) để dễ nhận biết
        - Để sử dụng DbSet<T> trong code, cần có một instance của AppDbContext (thường được tạo và quản lý bởi Dependency Injection)
        */

        // ========================================
        // CATALOG BOUNDED CONTEXT
        // ========================================
        public DbSet<Catalog.Item> Items { get; set; } = null!;
        public DbSet<Catalog.ItemPrice> ItemPrices { get; set; } = null!;
        public DbSet<Catalog.ItemCategory> ItemCategories { get; set; } = null!;

        // ========================================
        // ORDERS BOUNDED CONTEXT
        // ========================================
        public DbSet<Orders.Table> Tables { get; set; } = null!;
        public DbSet<Orders.ReservationHold> ReservationHolds { get; set; } = null!;
        public DbSet<Orders.Order> Orders { get; set; } = null!;
        public DbSet<Orders.OrderItem> OrderItems { get; set; } = null!;

        // ========================================
        // PAYMENTS BOUNDED CONTEXT
        // ========================================
        // public DbSet<Payments.PaymentMethod> PaymentMethods { get; set; } = null!;
        // public DbSet<Payments.Payment> Payments { get; set; } = null!;

        // ========================================
        // USERS BOUNDED CONTEXT
        // ========================================
        public DbSet<Users.Employees.Employee> Employees { get; set; } = null!;
        public DbSet<Roles.Role> Roles { get; set; } = null!;
        public DbSet<Roles.Permission> Permissions { get; set; } = null!;
        public DbSet<Roles.RolePermission> RolePermissions { get; set; } = null!;
        public DbSet<Authentication.UserAccount> UserAccounts { get; set; } = null!;
        public DbSet<Authentication.UserRole> UserRoles { get; set; } = null!;
        public DbSet<Authentication.UserPermission> UserPermissions { get; set; } = null!;
        public DbSet<Authentication.AccessToken> AccessTokens { get; set; } = null!;
        public DbSet<Authentication.RefreshToken> RefreshTokens { get; set; } = null!;

        // Constructor required when using AddDbContext in DI so the provided DbContextOptions are used
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// Cấu hình DbContext nếu không sử dụng DI và AddDbContext
        /// </summary>
        /// <param name="optionsBuilder"></param>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //base.OnConfiguring(optionsBuilder);

            // wrap trong if để tránh ghi đè cấu hình đã thiết lập trong DI
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=.\\FINTERN;Database=RestaurantMgmtDbWF1;Trusted_Connection=True;TrustServerCertificate=True");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ========================================
            // PHASE 1: CATALOG + ORDERS (MVP)
            // ========================================
            modelBuilder.ApplyCatalogConfigurations();
            modelBuilder.ApplyOrdersConfigurations();

            // ========================================
            // Enable Users / RBAC / Security configurations
            // ========================================
            modelBuilder.ApplyUsersConfigurations();
            modelBuilder.ApplyRbacConfigurations();
            modelBuilder.ApplySecurityConfigurations();
            modelBuilder.ApplyInventoryConfigurations();
            modelBuilder.ApplyPaymentsConfigurations();
        }
        /// <summary>
        /// Override SaveChanges để tự động cập nhật audit fields
        /// </summary>
        public override int SaveChanges()
        {
            UpdateAuditFields();
            return base.SaveChanges();
        }

        /// <summary>
        /// Override SaveChangesAsync để tự động cập nhật audit fields
        /// </summary>
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateAuditFields();
            return await base.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// Tự động cập nhật CreatedDate, CreatedBy, ModifiedDate, ModifiedBy cho các entities kế thừa BaseModel
        /// Phase 1: Sử dụng SYSTEM_USER (-1) cho CreatedBy/ModifiedBy
        /// TODO Phase 3: Thay thế bằng actual user ID từ authentication context
        /// </summary>
        private void UpdateAuditFields()
        {
            // Guid SYSTEM_USER_ID = Guid.Parse("00000000-0000-0000-0000-000000000000"); // Temporary system user until Users context is implemented

            var entries = ChangeTracker.Entries<Models.BaseModel>();

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedDate = DateTime.UtcNow;
                    entry.Entity.CreatedBy = entry.Entity.CreatedBy ?? Guid.Parse("00000000-0000-0000-0000-000000000000");
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.ModifiedDate = DateTime.UtcNow;
                    entry.Entity.ModifiedBy = entry.Entity.ModifiedBy ?? Guid.Parse("00000000-0000-0000-0000-000000000000");
                }
            }
        }

    }
}

/*
Lệnh tạo migration:
dotnet ef migrations add InitialCreate -p "d:\proj\Cs\RestaurantManagementApp\RestaurantManagementApp.Infrastructure\RestaurantManagementApp.Infrastructure.csproj" -s "d:\proj\Cs\RestaurantManagementApp\RestaurantManagementApp.ConsoleApp\RestaurantManagementApp.ConsoleApp.csproj" -o "Data/Migrations"

Lệnh update migration:
dotnet ef database update -p "d:\proj\Cs\RestaurantManagementApp\RestaurantManagementApp.Infrastructure\RestaurantManagementApp.Infrastructure.csproj" -s "d:\proj\Cs\RestaurantManagementApp\RestaurantManagementApp.ConsoleApp\RestaurantManagementApp.ConsoleApp.csproj"

Lệnh tạo migration (flag tường minh):
dotnet ef migrations add ConfigureSchemas --project "RestaurantManagementApp.Infrastructure" --startup-project "RestaurantManagementApp.ConsoleApp" --verbose

Lệnh update migration (flag tường minh):
dotnet ef database update --project "RestaurantManagementApp.Infrastructure" --startup-project "RestaurantManagementApp.ConsoleApp" --verbose

 */
