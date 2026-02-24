namespace RestaurantManagementApp.Domain.Models.Users.Rbac
{
    /// <summary>
    /// Lớp thực thể liên kết đại diện cho quan hệ nhiều-nhiều giữa Role và Permission
    /// </summary>
    public class RolePermission
    {
        public Guid RoleId { get; set; }
        public Role Role { get; set; } = null!;

        public Guid PermissionId { get; set; }
        public Permission Permission { get; set; } = null!;
    }
}
