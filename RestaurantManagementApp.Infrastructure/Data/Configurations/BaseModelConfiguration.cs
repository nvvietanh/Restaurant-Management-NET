using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestaurantManagementApp.Domain.Models;

namespace RestaurantManagementApp.Infrastructure.Data.Configurations
{
    /// <summary>
    /// Base configuration cho tất cả các entity kế thừa từ BaseModel.
    /// Cấu hình các trường audit chung: Id, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy, IsDeleted
    /// </summary>
    public static class BaseModelConfiguration
    {
        public static void ConfigureBaseModel<TEntity>(this EntityTypeBuilder<TEntity> entity)
            where TEntity : BaseModel
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id)
                .HasComment("Primary key");

            entity.Property(e => e.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()")
                .HasComment("Ngày tạo");

            entity.Property(e => e.CreatedBy)
                .IsRequired(false)
                .HasComment("ID người tạo (nullable)");

            entity.Property(e => e.ModifiedDate)
                .IsRequired(false)
                .HasComment("Ngày chỉnh sửa lần cuối (nullable)");

            entity.Property(e => e.ModifiedBy)
                .IsRequired(false)
                .HasComment("ID người chỉnh sửa lần cuối (nullable)");

            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false)
                .HasComment("Flag soft delete");

            // Global query filter để tự động filter out các record đã bị soft delete
            entity.HasQueryFilter(e => !e.IsDeleted);
        }
    }
}
