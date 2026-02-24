using RestaurantManagementApp.Application.DTOs.Permissions;

namespace RestaurantManagementApp.Application.Services.Interfaces.Auths
{
    public interface IPermissionService
    {
        // Basic CRUD operations
        Task<IEnumerable<PermissionDto>> GetAllPermissionsAsync();
        Task<PermissionDto?> GetPermissionByIdAsync(Guid Id);
        Task<PermissionDto> CreatePermissionAsync(CreatePermissionDto dto);
        Task<PermissionDto> UpdatePermissionAsync(UpdatePermissionDto dto);
        Task<bool> DeletePermissionAsync(Guid Id);

        // Role-Permission operations
        Task<IEnumerable<RolePermissionDto>> GetRolePermissionsAsync(Guid roleId);
        Task<bool> AssignPermissionsToRoleAsync(AssignPermissionDto dto);
        Task<bool> RemovePermissionFromRoleAsync(Guid roleId, Guid permissionId);
        Task<bool> RemoveAllPermissionsFromRoleAsync(Guid roleId);

        // User permissions via roles
        Task<IEnumerable<PermissionDto>> GetUserPermissionsAsync(Guid userAccountId);
    }
}