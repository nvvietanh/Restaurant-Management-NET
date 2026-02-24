using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RestaurantManagementApp.Application.Services.Implementations.Catalogs;
using RestaurantManagementApp.Application.Services.Interfaces.Catalogs;
using RestaurantManagementApp.Application.Services.Implementations.Orders;
using RestaurantManagementApp.Application.Services.Interfaces.Orders;
using RestaurantManagementApp.Application.Services.Interfaces.Auths;
using RestaurantManagementApp.Application.Services.Implementations.Auths;

namespace RestaurantManagementApp.Application.DependencyInjection
{
    public static class ApplicationServiceCollectionExtensions
    {
        /// <summary>
        /// Extension method để register các application services vào DI container
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        /// <returns></returns>
        public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
        {

            // catalog services
            services.AddScoped<IItemCategoryService, ItemCategoryService>();
            services.AddScoped<IItemService, ItemService>();
            services.AddScoped<IItemPriceService, ItemPriceService>();

            // reservation service (scaffold)
            services.AddScoped<IReservationService, ReservationService>();

            // authentication
            services.AddScoped<IAuthService, AuthService>();

            // RBAC services
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IPermissionService, PermissionService>();

            return services;
        }
    }
}
