using System;

namespace RestaurantManagementApp.Domain.Models.Users.Authentication
{
    /// <summary>
    /// Access token record for tracking and blacklisting capability.
    /// Lưu trữ access token để có thể revoke/blacklist khi cần thiết.
    /// </summary>
    public class AccessToken : BaseModel
    {
        // Lưu JTI (JWT ID) claim từ token để xác định
        public string Jti { get; set; } = null!;

        // Lưu trữ hash của token để bảo mật.
        // có thể lưu toàn bộ token nếu cần thiết để thu hồi ngay lập tức
        public string TokenHash { get; set; } = null!;

        public DateTime ExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedByIp { get; set; }

        public DateTime? RevokedAt { get; set; }
        public string? RevokedByIp { get; set; }
        public string? RevokedReason { get; set; } // "logout", "password_change", "security_breach", etc.

        // FK -> UserAccount
        public Guid UserAccountId { get; set; }
        public UserAccount? UserAccount { get; set; }

        // FK -> RefreshToken đã tạo ra access token này
        public Guid? RefreshTokenId { get; set; }
        public RefreshToken? RefreshToken { get; set; }

        // Helper properties
        public bool IsExpired => DateTime.UtcNow > ExpiresAt;
        public bool IsRevoked => RevokedAt.HasValue;
        public bool IsActive => !IsExpired && !IsRevoked;
    }
}