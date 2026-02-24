using System;
using System.Collections.Generic;
using RestaurantManagementApp.Domain.Models.Users.Employees;

namespace RestaurantManagementApp.Domain.Models.Users.Authentication
{
    /// <summary>
    /// Tài khoản người dùng dùng cho authentication (username/password + liên kết tới Employee nếu có)
    /// </summary>
    public class UserAccount : BaseModel
    {
        // Tên đăng nhập (unique)
        public string Username { get; set; } = null!;

        // Email liên hệ
        public string? Email { get; set; }

        // Password hash + salt
        public byte[] PasswordHash { get; set; } = Array.Empty<byte>();
        public byte[] PasswordSalt { get; set; } = Array.Empty<byte>();

        public bool IsActive { get; set; } = true;

        // Roles (N-N via UserRole)
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

        // Direct permissions (N-N via UserPermission)
        public ICollection<UserPermission> UserPermissions { get; set; } = new List<UserPermission>();
        
        // Refresh tokens
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}
