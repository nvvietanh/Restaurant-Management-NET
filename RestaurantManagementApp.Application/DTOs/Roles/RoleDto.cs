using RestaurantManagementApp.Application.DTOs.Permissions;

namespace RestaurantManagementApp.Application.DTOs.Roles
{
    public class RoleDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<PermissionDto> Permissions { get; set; } = new();
    }

    public class CreateRoleDto
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public List<Guid> PermissionIds { get; set; } = new();
    }

    public class UpdateRoleDto
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public List<Guid> PermissionIds { get; set; } = new();
    }

    public class UserRoleDto
    {
        public Guid UserAccountId { get; set; }
        public Guid RoleId { get; set; }
        public string? RoleName { get; set; }
        public DateTime AssignedAt { get; set; }
        public string? AssignedBy { get; set; }
    }

    public class AssignRoleDto
    {
        public Guid UserAccountId { get; set; }
        public List<Guid> RoleIds { get; set; } = new();
    }
}