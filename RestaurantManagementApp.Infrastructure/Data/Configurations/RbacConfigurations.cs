using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Roles = RestaurantManagementApp.Domain.Models.Users.Rbac;

namespace RestaurantManagementApp.Infrastructure.Data.Configurations
{
    public static class RbacModelBuilderExtensions
    {
        public static void ApplyRbacConfigurations(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Roles.Role>(entity =>
            {
                entity.ToTable("Roles", "RBAC", t => t.HasComment("Bảng chứa các vai trò (Roles) của user trong hệ thống"));
                entity.ConfigureBaseModel();
                
                entity.Property(e => e.RoleName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasComment("Tên vai trò");

                entity.HasIndex(e => e.RoleName)
                    .HasDatabaseName("IX_Roles_RoleName")
                    .IsUnique();

                entity.Property(e => e.Description)
                    .HasMaxLength(255)
                    .HasComment("Mô tả");
            });

            modelBuilder.Entity<Roles.Permission>(entity =>
            {
                entity.ToTable("Permissions", "RBAC", t => t.HasComment("Bảng chứa các quyền (Permissions) của user trong hệ thống"));
                entity.ConfigureBaseModel();
                
                entity.Property(e => e.Resource)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasComment("Resource name");

                entity.Property(e => e.Action)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Action name");

                entity.Property(e => e.Description)
                    .HasMaxLength(255)
                    .HasComment("Mô tả quyền (nullable)");
            });

            modelBuilder.Entity<Roles.RolePermission>(entity =>
            {
                entity.ToTable("RolePermissions", "RBAC", t => t.HasComment("Bảng liên kết Role và Permission (N-N)"));
                entity.HasKey(rp => new { rp.RoleId, rp.PermissionId });
                entity.HasOne(rp => rp.Role)
                    .WithMany(r => r.RolePermissions)
                    .HasForeignKey(rp => rp.RoleId);
                entity.HasOne(rp => rp.Permission)
                    .WithMany(p => p.RolePermissions)
                    .HasForeignKey(rp => rp.PermissionId);
            });

            modelBuilder.Entity<Roles.RoleHierarchy>(entity =>
            {
                entity.ToTable("RoleHierarchies", "RBAC", t => t.HasComment("Bảng chứa cấu trúc phân cấp của vai trò. Role cha gồm các quyền của Role con. Quan hệ role cha và role con là N-N."));
                entity.HasKey(rh => new { rh.ParentRoleId, rh.ChildRoleId });
                entity.HasOne(rh => rh.ParentRole)
                    .WithMany(r => r.ChildRoles)
                    .HasForeignKey(rh => rh.ParentRoleId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(rh => rh.ChildRole)
                    .WithMany(r => r.ParentRoles)
                    .HasForeignKey(rh => rh.ChildRoleId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Roles.SoDRule>(entity =>
            {
                entity.ToTable("SoDRules", "RBAC", t => t.HasComment("Bảng chứa các quy tắc phân tách chức năng (Segregation of Duties - SoD). Các quy tắc này xác định các cặp vai trò không được phép gán cùng một user để ngăn xung đột quyền."));
                entity.HasKey(s => s.Id);
                entity.Property(s => s.Description)
                    .HasMaxLength(255)
                    .HasComment("Mô tả rule (nullable)");

                entity.HasOne(s => s.RoleA)
                    .WithMany(r => r.SoDRulesAsA)
                    .HasForeignKey(s => s.RoleAId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_SoDRules_RoleA_RoleId");

                entity.HasOne(s => s.RoleB)
                    .WithMany(r => r.SoDRulesAsB)
                    .HasForeignKey(s => s.RoleBId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_SoDRules_RoleB_RoleId");

                entity.HasIndex(s => new { s.RoleAId, s.RoleBId }).HasDatabaseName("IX_SoDRules_RoleA_RoleB");
            });
        }
    }
}
