using Microsoft.AspNetCore.Authorization;

namespace RestaurantManagementApp.WebAPI.Auth
{
    /// <summary>
    /// Sử dụng trong hệ thống ủy quyền để kiểm tra xem người dùng có quyền truy cập vào một tài nguyên cụ thể hay không.
    /// </summary>
    public class PermissionRequirement : IAuthorizationRequirement
    {
        public string Permission { get; }
        public PermissionRequirement(string permission) => Permission = permission;
    }
}
