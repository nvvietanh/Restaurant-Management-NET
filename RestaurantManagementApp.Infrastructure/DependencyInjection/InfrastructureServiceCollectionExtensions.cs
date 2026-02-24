using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using RestaurantManagementApp.Infrastructure.Data;
// using RestaurantManagementApp.Infrastructure.Services;
using RestaurantManagementApp.Infrastructure.Repositories.EfRepositories;
using RestaurantManagementApp.Domain.Repositories.Interfaces;
using RestaurantManagementApp.Application.Services.Interfaces.Catalogs;
using RestaurantManagementApp.Application.Services.Implementations.Catalogs;

namespace RestaurantManagementApp.Infrastructure.DependencyInjection
{
    public static class InfrastructureServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Đăng ký AppDbContext
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // Đăng ký Repository Pattern
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            
            // User repositories (commented out - có lỗi, sẽ sửa sau)
            // services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            // services.AddScoped<IRoleRepository, RoleRepository>();
            // services.AddScoped<IPermissionRepository, PermissionRepository>();
            // services.AddScoped<IUserAccountRepository, UserAccountRepository>();
            // services.AddScoped<IUserRoleRepository, UserRoleRepository>();
            // services.AddScoped<IUserPermissionRepository, UserPermissionRepository>();
            // services.AddScoped<IUserManagementUnitOfWork, UserManagementUnitOfWork>();
            
            // Catalog repositories
            services.AddScoped<IItemRepository, ItemRepository>();
            services.AddScoped<IItemCategoryRepository, ItemCategoryRepository>();
            services.AddScoped<IItemPriceRepository, ItemPriceRepository>();

            // Đăng ký các implementation cụ thể được sử dụng bởi application layer
            // User services (commented out - có lỗi, sẽ sửa sau)
            // services.AddScoped<IEmployeeService, EmployeeService>();
            // services.AddScoped<IRoleService, RoleService>();
            // services.AddScoped<IPermissionService, PermissionService>();
            // services.AddScoped<ICurrentUserService, CurrentUserService>();
            // services.AddScoped<IAuthService, AuthService>();
            
            // UnitOfWork (provide repositories via DI)
            services.AddScoped<IUnitOfWork, Repositories.UnitOfWork.UnitOfWork>();
            
            // Payment services (commented out - có lỗi)
            // services.AddScoped<IPaymentMethodService, PaymentMethodService>();
            
            // Seed service (commented out - có lỗi)
            // services.AddScoped<SeedService>();

            // Đăng ký các service xác thực (ràng buộc thủ công, ko phụ thuộc vào extension)
            var jwtSection = configuration.GetSection("Jwt");
            // Note: nếu Jwt section ko tồn tại trong appsettings.json thì vẫn tạo JwtOptions với các giá trị mặc định
            // Note: lấy các key-value trong appsettings.json của WebAPI project, ko lấy được các giá trị trong appsettings.json của Application project, Infrastructure project

            // var jwtOptions = new Auth.JwtOptions
            // {
            //     Issuer = jwtSection["Issuer"] ?? "RMA",
            //     Audience = jwtSection["Audience"] ?? "RMAUsers",
            //     Secret = jwtSection["Secret"] ?? "yaba-kono-shiikuretto-kii-kekkou-tsuyosou-da-ne",
            //     AccessTokenMinutes = int.TryParse(jwtSection["AccessTokenMinutes"], out var m) ? m : 15,
            //     RefreshTokenDays = int.TryParse(jwtSection["RefreshTokenDays"], out var d) ? d : 30
            // };
            
            // // Options.Create<T> tạo một instance của IOptions<T> với giá trị T được cung cấp, dùng để inject configuration vào các service
            // // Kiểu T ở đây là Auth.JwtOptions
            // services.AddSingleton(Options.Create(jwtOptions)); // Microsoft.Extensions.Options.Options.Create<T>

            // Bind Jwt configuration section vào Auth.JwtOptions để các service có thể được inject IOptions<Auth.JwtOptions> hoặc IOptionsMonitor<Auth.JwtOptions>
            // Cách này phù hợp hơn so với cách trên, khi nó tích hợp với hệ thống options của .NET và hỗ trợ IOptionsMonitor
            services.Configure<Auth.JwtOptions>(jwtSection);
            
            // Register password hasher (PBKDF2) for secure password storage and verification
            // Lớp helper stateless, dùng để hash mật khẩu -> khai báo singleton
            services.AddSingleton<Security.IPasswordHasher>(sp => new Security.Pbkdf2PasswordHasher());

            // Register JwtService for token generation/validation
            services.AddSingleton<Application.Services.Interfaces.Auths.IJwtService, Auth.JwtService>();

            // Register user repository implementation so auth services can resolve it
            services.AddScoped<Domain.Repositories.Interfaces.Users.IUserAccountRepository, Repositories.EfRepositories.Users.UserAccountRepository>();

            return services;
        }
    }
}
