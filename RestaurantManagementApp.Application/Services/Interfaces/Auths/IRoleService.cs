using RestaurantManagementApp.Application.DTOs.Roles;
using RestaurantManagementApp.Application.DTOs.Permissions;

namespace RestaurantManagementApp.Application.Services.Interfaces.Auths
{
    public interface IRoleService
    {
        // Role CRUD
        Task<IEnumerable<RoleDto>> GetAllRolesAsync();
        Task<RoleDto?> GetRoleByIdAsync(Guid Id);
        Task<RoleDto> CreateRoleAsync(CreateRoleDto dto);
        Task<RoleDto> UpdateRoleAsync(Guid Id, UpdateRoleDto dto);
        Task<bool> DeleteRoleAsync(Guid Id);

        // Role-Permission assignments
        Task<bool> AssignPermissionToRoleAsync(Guid roleId, Guid permissionId);
        Task<bool> RemovePermissionFromRoleAsync(Guid roleId, Guid permissionId);
        Task<IEnumerable<PermissionDto>> GetRolePermissionsAsync(Guid roleId);

        // Employee Role assignments
        Task<bool> AssignRoleToEmployeeAsync(Guid employeeId, Guid roleId);
        Task<bool> RemoveRoleFromEmployeeAsync(Guid employeeId, Guid roleId);
        Task<IEnumerable<RoleDto>> GetEmployeeRolesAsync(Guid employeeId);

        // User roles via UserRoles table
        Task<IEnumerable<RoleDto>> GetUserRolesAsync(Guid userAccountId);
    }
}
