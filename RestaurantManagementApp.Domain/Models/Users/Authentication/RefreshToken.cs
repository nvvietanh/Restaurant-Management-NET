using System;
using System.Collections.Generic;

namespace RestaurantManagementApp.Domain.Models.Users.Authentication
{
    /// <summary>
    /// Refresh token record for long-lived session management.
    /// Lưu trữ token (hash) cùng metadata để support rotation, revocation và auditing.
    /// </summary>
    public class RefreshToken : BaseModel
    {
        // Lưu hash của token (for security)
        public string TokenHash { get; set; } = null!;

        public DateTime ExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedByIp { get; set; }

        public DateTime? RevokedAt { get; set; }
        public string? RevokedByIp { get; set; }
        public string? RevokedReason { get; set; } // "replaced", "logout", "password_change", "security_breach"
        
        // For token rotation - hash của token thay thế
        public string? ReplacedByTokenHash { get; set; }
        
        // Để track nếu token bị tái sử dụng (reuse detection)
        public DateTime? ReusedAt { get; set; }
        public string? ReusedByIp { get; set; }

        // Để track lần cuối token được sử dụng (auditing)
        public DateTime? LastUsedAt { get; set; }
        public string? LastUsedByIp { get; set; }

        // FK -> UserAccount
        public Guid UserAccountId { get; set; }
        public UserAccount? UserAccount { get; set; }

        // Navigation property - các access token được tạo từ refresh token này
        public virtual ICollection<AccessToken> AccessTokens { get; set; } = new List<AccessToken>();

        // Helper properties
        public bool IsExpired => DateTime.UtcNow > ExpiresAt;
        public bool IsRevoked => RevokedAt.HasValue;
        public bool IsActive => !IsExpired && !IsRevoked;
        public bool WasReused => ReusedAt.HasValue;
    }
}
