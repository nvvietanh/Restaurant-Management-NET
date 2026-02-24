using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using RestaurantManagementApp.Infrastructure.Data;

namespace RestaurantManagementApp.WebAPI.Auth
{
    public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly AppDbContext _db;
        public PermissionAuthorizationHandler(AppDbContext db) => _db = db;

        /// <summary>
        /// thực hiện kiểm tra quyền ủy quyền
        /// </summary>
        /// <param name="context"></param>
        /// <param name="requirement"></param>
        /// <returns></returns>
        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            // nếu user chưa xác thực -> return
            if (context.User == null || !context.User.Identity?.IsAuthenticated == true) return;

            // lấy id người dùng
            var sub = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(sub) || !int.TryParse(sub, out var userId)) return;

            var required = requirement.Permission;

            // Fast-path: if the token already contains permission claims, check them first to avoid DB lookup.
            var permClaims = context.User.FindAll("permission").Select(c => c.Value).ToList();
            if (permClaims.Any())
            {
                if (permClaims.Contains(required) || permClaims.Any(pc => pc == required))
                {
                    context.Succeed(requirement);
                    return;
                }
            }

            // Fallback: check DB via roles -> rolepermissions
            // trả về true nếu người dùng có ít nhất một vai trò với quyền phù hợp
            // var has = await _db.UserRoles
            //     .Where(ur => ur.UserAccountId == userId && ur.Role != null)
            //     .SelectMany(ur => ur.Role!.RolePermissions.Where(rp => rp.Permission != null))
            //     .AnyAsync(rp => (rp.Permission!.Resource + "." + rp.Permission.Action) == required || rp.Permission.Resource == required || rp.Permission.Action == required);

            // if (has) context.Succeed(requirement);
        }
    }
}

/*

Khi request đến endpoint có [Authorize(Policy = "Permission:Order.Create")] :

1. PermissionPolicyProvider.GetPolicyAsync()
    - Nhận "Permission:Order.Create"
    - Tạo AuthorizationPolicy với PermissionRequirement("Order.Create")

2. PermissionAuthorizationHandler.HandleRequirementAsync()
    - Kiểm tra user đã authenticate chưa
    - Lấy userId từ claims
    - Fast-path: Tìm claims "permission" trong token
        - Nếu có "Order.Create" → Succeed ngay lập tức
    - Fallback: Query DB
        - UserRoles → RolePermissions → Permissions
        - Kiểm tra có permission "Order.Create" không

-> Policy dựa vào permission string "Resource.Action"

*/