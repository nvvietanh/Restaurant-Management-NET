using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Catalog = RestaurantManagementApp.Domain.Models.Catalog;
using Modifiers = RestaurantManagementApp.Domain.Models.Catalog.Modifiers;
using Orders = RestaurantManagementApp.Domain.Models.Orders;

namespace RestaurantManagementApp.Infrastructure.Data.Configurations
{
    public static class CatalogModelBuilderExtensions
    {
        public static void ApplyCatalogConfigurations(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Catalog.Item>(entity =>
            {
                entity.ToTable("Items", "Catalog", t => t.HasComment("Bảng chứa thông tin món ăn/đồ uống/sản phẩm"));
                entity.ConfigureBaseModel();

                entity.Property(e => e.ItemName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Tên món/Item");

                entity.Property(e => e.Description)
                    .HasMaxLength(255)
                    .HasComment("Mô tả Item");

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true)
                    .HasComment("Flag cho biết item đang hoạt động hay không");

                entity.HasIndex(e => e.ItemName)
                    .HasDatabaseName("IX_Items_ItemName");
                entity.HasMany(e => e.Prices)
                    .WithOne(p => p.Item)
                    .HasForeignKey(p => p.ItemId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_ItemPrices_Items_ItemId");
            });

            // Many-to-many between Item and ItemCategory using explicit join entity ItemCategoryAssignment
            modelBuilder.Entity<Catalog.Item>()
                .HasMany(i => i.Categories)
                .WithMany(c => c.Items)
                .UsingEntity<Catalog.ItemCategoryAssignment>(
                    j => j.HasOne(a => a.ItemCategory)
                          .WithMany()
                          .HasForeignKey(a => a.ItemCategoryId)
                          .OnDelete(DeleteBehavior.Cascade),
                    j => j.HasOne(a => a.Item)
                          .WithMany()
                          .HasForeignKey(a => a.ItemId)
                          .OnDelete(DeleteBehavior.Cascade),
                    j =>
                    {
                        j.ToTable("ItemCategoryAssignments", "Catalog", t => t.HasComment(null));
                        j.ConfigureBaseModel();
                        j.HasIndex(a => a.ItemCategoryId);
                        j.Property(a => a.ItemId).HasComment("FK tới Item");
                        j.Property(a => a.ItemCategoryId).HasComment("FK tới ItemCategory");
                    });

            modelBuilder.Entity<Catalog.ItemPrice>(entity =>
            {
                entity.ToTable("ItemPrices", "Catalog", t => t.HasComment("Bảng chứa thông tin giá món"));
                entity.ConfigureBaseModel();

                entity.Property(e => e.ItemId)
                    .IsRequired()
                    .HasComment("FK to Item");

                entity.Property(e => e.Price)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)")
                    .HasComment("Giá bán");

                entity.Property(e => e.Currency)
                    .IsRequired()
                    .HasMaxLength(3)
                    .HasComment("Mã tiền tệ");

                entity.Property(e => e.PriceType)
                    .HasMaxLength(50)
                    .HasComment("Loại giá (Normal, HappyHour,...)");

                // EffectiveFrom/To are optional in domain model
                entity.Property(e => e.EffectiveFrom)
                    .IsRequired(false)
                    .HasComment("Ngày bắt đầu hiệu lực của giá (nullable)");

                entity.Property(e => e.EffectiveTo)
                    .IsRequired(false)
                    .HasComment("Ngày kết thúc hiệu lực của giá (nullable)");

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true)
                    .HasComment("Flag active cho giá");

                entity.HasIndex(e => new { e.ItemId, e.PriceType, e.EffectiveFrom })
                    .HasDatabaseName("IX_ItemPrices_ItemId_PriceType_EffectiveFrom");
            });

            modelBuilder.Entity<Catalog.ItemCategory>(entity =>
            {
                entity.ToTable("ItemCategories", "Catalog", t => t.HasComment("Bảng chứa danh mục món"));
                entity.ConfigureBaseModel();
                
                entity.Property(e => e.ItemCategoryName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Tên danh mục");

                entity.Property(e => e.Description)
                    .HasMaxLength(255)
                    .HasComment("Mô tả danh mục");
                
                entity.Property(e => e.IsActive).HasComment("Flag active");
                entity.Property(e => e.ParentCategoryId).HasComment("FK tới danh mục cha (nullable)");
            });

            // modelBuilder.Entity<Catalog.Table>(entity =>
            // {
            //     entity.ToTable("Tables", "Catalog", t => t.HasComment("Bảng chứa thông tin bàn"));
            //     entity.HasKey(e => e.Id);
            //     entity.Property(e => e.Id).HasComment("PK Table");
            //     entity.Property(e => e.TableName).HasComment("Tên bàn");
            //     entity.Property(e => e.TableName)
            //         .HasMaxLength(50)
            //         .HasComment("Tên bàn");
            //     entity.Property(e => e.Capacity).HasComment("Sức chứa của bàn");
            //     entity.Property(e => e.IsActive).HasComment("Flag active");
            //     entity.Property(e => e.CreatedDate).HasComment("Ngày tạo");
            //     entity.Property(e => e.CreatedBy).HasComment("Người tạo");
            //     entity.Property(e => e.ModifiedDate).HasComment("Ngày sửa cuối (nullable)");
            //     entity.Property(e => e.ModifiedBy).HasComment("Người sửa cuối (nullable)");
            // });

            modelBuilder.Entity<Modifiers.ItemModifierGroup>(entity =>
            {
                entity.ToTable("ItemModifierGroups", "Catalog", t => t.HasComment("Bảng chứa thông tin nhóm modifier"));
                entity.ConfigureBaseModel();
                
                entity.Property(e => e.ItemModifierGroupName)
                    .HasMaxLength(50)
                    .HasComment("Tên nhóm modifier");
                entity.Property(e => e.IsRequired).HasComment("Bắt buộc chọn modifier?");
                entity.Property(e => e.MinSelection).HasComment("Số lựa chọn tối thiểu");
                entity.Property(e => e.MaxSelection).HasComment("Số lựa chọn tối đa");
                entity.Property(e => e.IsExclusive).HasComment("Exclusive flag - chỉ chọn 1?");
                entity.Property(e => e.SortOrder).HasComment("Thứ tự sắp xếp");
                entity.Property(e => e.IsActive).HasComment("Flag active");
                
                entity.HasMany(e => e.ItemModifiers)
                    .WithOne()
                    .HasForeignKey("ModifierGroupId")
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Modifiers.ItemModifierAssignment>(entity =>
            {
                entity.ToTable("ItemModifierAssignments", "Catalog", t => t.HasComment("Bảng liên kết giữa Item và ItemModifierGroup (N-N)"));
                entity.ConfigureBaseModel();
                
                entity.Property(e => e.MenuItemId)
                    .IsRequired()
                    .HasComment("FK tới Menu Item");

                entity.HasOne(a => a.MenuItem)
                    .WithMany()
                    .HasForeignKey(a => a.MenuItemId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_ItemModifierAssignments_Items_MenuItemId");

                entity.Property(e => e.ModifierGroupId)
                    .IsRequired()
                    .HasComment("FK tới ModifierGroup");

                entity.HasOne(a => a.ModifierGroup)
                    .WithMany()
                    .HasForeignKey(a => a.ModifierGroupId)
                    .OnDelete(DeleteBehavior.Restrict) // Changed to Restrict to avoid multiple cascade paths
                    .HasConstraintName("FK_ItemModifierAssignments_ItemModifierGroups_ModifierGroupId");

                entity.HasIndex(e => new { e.MenuItemId, e.ModifierGroupId })
                    .HasDatabaseName("IX_ItemModifierAssignments_MenuItemId_ModifierGroupId");
            });

            modelBuilder.Entity<Modifiers.ItemModifierOption>(entity =>
            {
                entity.ToTable("ItemModifierOptions", "Catalog", t => t.HasComment("Bảng chứa thông tin option của modifier (base type)"));
                entity.ConfigureBaseModel();
                
                entity.Property(e => e.ItemModifierOptionName)
                    .HasMaxLength(50)
                    .HasComment("Tên option");
            });

            modelBuilder.Entity<Modifiers.ItemModifierOptionAdditive>(entity =>
            {
                entity.ToTable("ItemModifierOptionAdditives", "Catalog", t => t.HasComment("Bảng chứa thông tin option additive (kế thừa từ ItemModifierOption)"));
                
                entity.Property(e => e.PriceDelta)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)")
                    .HasComment("Phần chênh lệch giá (cộng/trừ)");
            });

            modelBuilder.Entity<Modifiers.ItemModifierOptionOverride>(entity =>
            {
                entity.ToTable("ItemModifierOptionOverrides", "Catalog", t => t.HasComment("Bảng chứa thông tin option override (kế thừa từ ItemModifierOption)"));
                
                entity.Property(e => e.NewPrice)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)")
                    .HasComment("Giá mới khi chọn option này");
            });

            modelBuilder.Entity<Modifiers.ItemModifierOptionMultiplier>(entity =>
            {
                entity.ToTable("ItemModifierOptionMultipliers", "Catalog", t => t.HasComment("Bảng chứa thông tin option multiplier (kế thừa từ ItemModifierOption)"));
                entity.Property(e => e.Multiplier)
                    .IsRequired()
                    .HasColumnType("decimal(18,6)")
                    .HasComment("Multiplier factor (e.g. 1.5)");
            });
        }
    }
}
