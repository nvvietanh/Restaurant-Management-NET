using RestaurantManagementApp.Domain.Models.Users.Rbac;

namespace RestaurantManagementApp.Domain.Models.Users.Authentication
{
    /// <summary>
    /// Direct user permission assignment (bypassing roles)
    /// </summary>
    public class UserPermission
    {
        public Guid UserAccountId { get; set; }
        public UserAccount UserAccount { get; set; } = null!;

        public Guid PermissionId { get; set; }
        public Permission Permission { get; set; } = null!;

        // Metadata for assignment
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
        public Guid AssignedBy { get; set; } // User ID who assigned this permission
    }
}