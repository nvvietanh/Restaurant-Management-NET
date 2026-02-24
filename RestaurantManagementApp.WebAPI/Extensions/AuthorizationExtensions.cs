using Microsoft.AspNetCore.Authorization;

namespace RestaurantManagementApp.WebAPI.Extensions
{
    /// <summary>
    /// Extension methods để cấu hình Authorization và RBAC
    /// </summary>
    public static class AuthorizationExtensions
    {
        /// <summary>
        /// Cấu hình RBAC với dynamic permission policy provider và authorization handler
        /// </summary>
        /// <param name="services">Service collection</param>
        /// <returns>Service collection để method chaining</returns>
        public static IServiceCollection AddPermissionBasedAuthorization(this IServiceCollection services)
        {
            // RBAC: dynamic permission policy provider + handler
            // Sử dụng pattern "Permission:Resource.Action" cho policy names
            // Eg: [Authorize(Policy = "Permission:Order.Create")]
            services.AddSingleton<IAuthorizationPolicyProvider, Auth.PermissionPolicyProvider>();
            services.AddScoped<IAuthorizationHandler, Auth.PermissionAuthorizationHandler>();

            return services;
        }
    }
}