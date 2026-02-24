using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Authentication = RestaurantManagementApp.Domain.Models.Users.Authentication;
using Rbac = RestaurantManagementApp.Domain.Models.Users.Rbac;

namespace RestaurantManagementApp.Infrastructure.Data.Configurations
{
    public static class SecurityModelBuilderExtensions
    {
        public static void ApplySecurityConfigurations(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Authentication.UserAccount>(entity =>
            {
                entity.ToTable("UserAccounts", "Security", t => t.HasComment("Bảng chứa thông tin tài khoản người dùng để đăng nhập hệ thống"));
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Username)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasComment("Tên đăng nhập (unique)");

                entity.HasIndex(u => u.Username).HasDatabaseName("IX_UserAccounts_Username").IsUnique();

                entity.Property(u => u.Email).HasMaxLength(200).HasComment("Email (nullable)");

                entity.Property(u => u.PasswordHash).IsRequired().HasColumnType("varbinary(max)").HasComment("Password hash (PBKDF2/Argon2)");
                entity.Property(u => u.PasswordSalt).IsRequired().HasColumnType("varbinary(max)").HasComment("Password salt");

                entity.Property(u => u.IsActive).HasDefaultValue(true).HasComment("Active flag");

                entity.Property(u => u.CreatedDate).IsRequired().HasComment("Ngày tạo");
                entity.Property(u => u.CreatedBy).HasComment("Người tạo (nullable)");
                entity.Property(u => u.ModifiedDate).IsRequired(false).HasComment("Ngày sửa cuối (nullable)");
                entity.Property(u => u.ModifiedBy).IsRequired(false).HasComment("Người sửa cuối (nullable)");
            });

            modelBuilder.Entity<Authentication.UserRole>(entity =>
            {
                entity.ToTable("UserRoles", "Security", t => t.HasComment("Bảng liên kết UserAccount và Role (N-N)"));
                entity.HasKey(ur => new { ur.UserAccountId, ur.RoleId });

                entity.HasOne(ur => ur.UserAccount)
                    .WithMany(u => u.UserRoles)
                    .HasForeignKey(ur => ur.UserAccountId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ur => ur.Role)
                    .WithMany(r => r.UserRoles)
                    .HasForeignKey(ur => ur.RoleId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(ur => ur.AssignedAt).IsRequired().HasComment("Thời điểm gán role");
                entity.Property(ur => ur.AssignedBy).HasMaxLength(200).HasComment("Người gán role (nullable)");
            });

            modelBuilder.Entity<Authentication.UserPermission>(entity =>
            {
                entity.ToTable("UserPermissions", "Security", t => t.HasComment("Bảng liên kết UserAccount và Permission trực tiếp (N-N)"));
                entity.HasKey(up => new { up.UserAccountId, up.PermissionId });

                entity.HasOne(up => up.UserAccount)
                    .WithMany(u => u.UserPermissions)
                    .HasForeignKey(up => up.UserAccountId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(up => up.Permission)
                    .WithMany()
                    .HasForeignKey(up => up.PermissionId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(up => up.AssignedAt).IsRequired().HasComment("Thời điểm gán permission");
                entity.Property(up => up.AssignedBy).IsRequired().HasComment("ID người gán permission");
            });

            modelBuilder.Entity<Authentication.RefreshToken>(entity =>
            {
                entity.ToTable("RefreshTokens", "Security", t => t.HasComment("Bảng chứa các refresh token dùng để cấp mới access token mà không cần đăng nhập lại"));
                entity.HasKey(rt => rt.Id);

                entity.Property(rt => rt.TokenHash).IsRequired().HasMaxLength(512).HasComment("Hash của refresh token (không lưu raw token)");
                entity.Property(rt => rt.ExpiresAt).IsRequired().HasComment("Hết hạn của refresh token");
                entity.Property(rt => rt.CreatedAt).IsRequired().HasComment("Thời điểm phát hành");
                entity.Property(rt => rt.CreatedByIp).HasMaxLength(100).HasComment("IP khi phát hành (nullable)");

                entity.Property(rt => rt.RevokedAt).IsRequired(false).HasComment("Thời điểm thu hồi (nullable)");
                entity.Property(rt => rt.RevokedByIp).HasMaxLength(100).HasComment("IP thu hồi (nullable)");
                entity.Property(rt => rt.RevokedReason).HasMaxLength(200).HasComment("Lý do thu hồi (nullable)");
                entity.Property(rt => rt.ReplacedByTokenHash).HasMaxLength(512).HasComment("Hash của token thay thế (nullable)");
                entity.Property(rt => rt.ReusedAt).IsRequired(false).HasComment("Thời điểm bị tái sử dụng - phát hiện tấn công (nullable)");
                entity.Property(rt => rt.ReusedByIp).HasMaxLength(100).HasComment("IP tái sử dụng (nullable)");
                entity.Property(rt => rt.LastUsedAt).IsRequired(false).HasComment("Lần sử dụng cuối cùng (nullable)");
                entity.Property(rt => rt.LastUsedByIp).HasMaxLength(100).HasComment("IP sử dụng cuối (nullable)");

                entity.HasOne(rt => rt.UserAccount)
                    .WithMany(u => u.RefreshTokens)
                    .HasForeignKey(rt => rt.UserAccountId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(rt => rt.TokenHash).IsUnique();
                entity.HasIndex(rt => rt.UserAccountId);
                entity.HasIndex(rt => rt.ExpiresAt);
            });

            modelBuilder.Entity<Authentication.AccessToken>(entity =>
            {
                entity.ToTable("AccessTokens", "Security", t => t.HasComment("Bảng chứa các access token để có thể blacklist/revoke khi cần"));
                entity.HasKey(at => at.Id);

                entity.Property(at => at.Jti).IsRequired().HasMaxLength(100).HasComment("JWT ID claim - unique identifier");
                entity.Property(at => at.TokenHash).IsRequired().HasMaxLength(512).HasComment("Hash của access token");
                entity.Property(at => at.ExpiresAt).IsRequired().HasComment("Hết hạn của access token");
                entity.Property(at => at.CreatedAt).IsRequired().HasComment("Thời điểm phát hành");
                entity.Property(at => at.CreatedByIp).HasMaxLength(100).HasComment("IP khi phát hành (nullable)");

                entity.Property(at => at.RevokedAt).IsRequired(false).HasComment("Thời điểm thu hồi (nullable)");
                entity.Property(at => at.RevokedByIp).HasMaxLength(100).HasComment("IP thu hồi (nullable)");
                entity.Property(at => at.RevokedReason).HasMaxLength(200).HasComment("Lý do thu hồi (nullable)");

                entity.HasOne(at => at.UserAccount)
                    .WithMany()
                    .HasForeignKey(at => at.UserAccountId)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(at => at.RefreshToken)
                    .WithMany(rt => rt.AccessTokens)
                    .HasForeignKey(at => at.RefreshTokenId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasIndex(at => at.Jti).IsUnique();
                entity.HasIndex(at => at.TokenHash);
                entity.HasIndex(at => at.UserAccountId);
                entity.HasIndex(at => at.ExpiresAt);
            });
        }
    }
}
