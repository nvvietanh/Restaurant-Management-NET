using System;
using RestaurantManagementApp.Domain.Models.Users.Rbac;

namespace RestaurantManagementApp.Domain.Models.Users.Authentication
{
    /// <summary>
    /// Liên kết N-N giữa UserAccount và Role (của hệ thống RBAC đã có)
    /// </summary>
    public class UserRole
    {
        // Composite key is configured via Fluent API in AppDbContext
        public Guid UserAccountId { get; set; }
        public Guid RoleId { get; set; }

        // Navigation properties; FK pairing is configured in AppDbContext
        public UserAccount? UserAccount { get; set; }
        public Role? Role { get; set; }

        public DateTime AssignedAt { get; set; }
        public string? AssignedBy { get; set; }
    }
}
