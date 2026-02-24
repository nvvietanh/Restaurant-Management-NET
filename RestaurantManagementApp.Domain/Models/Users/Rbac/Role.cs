namespace RestaurantManagementApp.Domain.Models.Users.Rbac
{
    /// <summary>
    /// Lớp đại diện cho vai trò người dùng trong hệ thống, xác định tập hợp các quyền và có thể có các vai trò con để hỗ trợ phân cấp.
    /// </summary>
    public class Role : BaseModel
    {
        public string RoleName { get; set; } = null!;
        public string? Description { get; set; }

        // Role attributes
        public bool IsAdmin { get; set; }
        public bool IsImmutable { get; set; }

        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
        
        // Navigation cho user role.
        public ICollection<Authentication.UserRole> UserRoles { get; set; } = new List<Authentication.UserRole>();

        public ICollection<RoleHierarchy> ParentRoles { get; set; } = new List<RoleHierarchy>();
        public ICollection<RoleHierarchy> ChildRoles { get; set; } = new List<RoleHierarchy>();
        
        // SoD rule navigation
        public ICollection<SoDRule> SoDRulesAsA { get; set; } = new List<SoDRule>();
        public ICollection<SoDRule> SoDRulesAsB { get; set; } = new List<SoDRule>();
    }
}
