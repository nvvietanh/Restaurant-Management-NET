using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Inventory = RestaurantManagementApp.Domain.Models.Inventory;
using Recipes = RestaurantManagementApp.Domain.Models.Inventory.Recipes;
using Modifiers = RestaurantManagementApp.Domain.Models.Catalog.Modifiers;

namespace RestaurantManagementApp.Infrastructure.Data.Configurations
{
    public static class InventoryModelBuilderExtensions
    {
        public static void ApplyInventoryConfigurations(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Inventory.UnitOfMeasure>(entity =>
            {
                entity.ToTable("Units", "Inventory", t => t.HasComment("Bảng chứa thông tin đơn vị đo lường"));
                entity.ConfigureBaseModel();

                entity.Property(e => e.UnitOfMeasureName)
                    .HasMaxLength(50)
                    .HasComment("Tên đơn vị (ví dụ: Kilogram, Piece)");
                entity.Property(e => e.Abbreviation)
                    .HasMaxLength(20)
                    .HasComment("Viết tắt của đơn vị (ví dụ: kg, pc)");            });

            modelBuilder.Entity<Inventory.InventoryItem>(entity =>
            {
                entity.ToTable("InventoryItems", "Inventory", t => t.HasComment("Bảng chứa thông tin mặt hàng trong kho"));
                entity.ConfigureBaseModel();

                entity.Property(e => e.InventoryItemName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Tên mặt hàng");

                entity.Property(e => e.Sku)
                    .HasMaxLength(50)
                    .HasComment("SKU mã hàng (nullable)");

                entity.Property(e => e.Description)
                    .HasMaxLength(255)
                    .HasComment("Mô tả (nullable)");

                entity.Property(e => e.BaseUnitId)
                    .IsRequired()
                    .HasComment("FK tới UnitOfMeasure (base unit)");

                entity.HasIndex(e => e.Sku)
                    .HasDatabaseName("IX_InventoryItems_Sku");
                
                entity.HasOne<Inventory.UnitOfMeasure>()
                    .WithMany()
                    .HasForeignKey(ii => ii.BaseUnitId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_InventoryItems_Units_BaseUnitId");

                entity.HasMany(e => e.ItemUnits)
                    .WithOne(iu => iu.InventoryItem)
                    .HasForeignKey(iu => iu.InventoryItemId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasMany(e => e.RecipeUsages)
                    .WithOne(ri => ri.InventoryItem)
                    .HasForeignKey(ri => ri.InventoryItemId)
                    .OnDelete(DeleteBehavior.Restrict);            });

            modelBuilder.Entity<Inventory.RecipeIngredient>(entity =>
            {
                entity.ToTable("RecipeIngredients", "Inventory", t => t.HasComment("Bảng chứa thông tin nguyên liệu trong công thức"));
                entity.ConfigureBaseModel();

                entity.Property(e => e.InventoryItemId)
                    .IsRequired()
                    .HasComment("FK tới InventoryItem");

                entity.Property(e => e.RecipeId)
                    .IsRequired(false)
                    .HasComment("FK tới Recipe/MenuItem (nullable)");

                entity.HasOne<Recipes.Recipe>()
                    .WithMany()
                    .HasForeignKey(ri => ri.RecipeId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_RecipeIngredients_Recipes_RecipeId");

                entity.Property(e => e.QuantityInBase)
                    .IsRequired()
                    .HasColumnType("decimal(18,6)")
                    .HasComment("Số lượng dùng (quy về base)");

                entity.HasOne(i => i.InventoryItem)
                    .WithMany(i => i.RecipeUsages)
                    .HasForeignKey(ri => ri.InventoryItemId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_RecipeIngredients_InventoryItems_InventoryItemId");            });

            // Recipes
            modelBuilder.Entity<Recipes.Recipe>(entity =>
            {
                entity.ToTable("Recipes", "Inventory", t => t.HasComment("Bảng chứa thông tin công thức"));
                entity.ConfigureBaseModel();

                entity.Property(e => e.RecipeName)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasComment("Tên công thức");

                entity.HasMany(e => e.Ingredients)
                    .WithOne()
                    .HasForeignKey(ri => ri.RecipeId)
                    .OnDelete(DeleteBehavior.Cascade);            });

            modelBuilder.Entity<Recipes.ItemRecipe>(entity =>
            {
                entity.ToTable("ItemRecipes", "Inventory", t => t.HasComment("Bảng liên kết giữa Menu Item và Recipe (1-M)"));
                entity.ConfigureBaseModel();

                entity.Property(e => e.ItemRecipeName)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasComment("Tên công thức món");

                entity.Property(e => e.Description)
                    .HasMaxLength(500)
                    .HasComment("Mô tả công thức (nullable)");

                entity.Property(e => e.ItemId).IsRequired().HasComment("FK tới Menu Item");
                entity.Property(e => e.RecipeId).IsRequired().HasComment("FK tới Recipe");

                entity.HasOne(ir => ir.Item)
                    .WithMany()
                    .HasForeignKey(ir => ir.ItemId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ItemRecipes_Items_ItemId");

                entity.HasOne(ir => ir.Recipe)
                    .WithMany()
                    .HasForeignKey(ir => ir.RecipeId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_ItemRecipes_Recipes_RecipeId");

                entity.HasIndex(e => e.ItemId)
                    .HasDatabaseName("IX_ItemRecipes_ItemId");
                entity.HasIndex(e => e.RecipeId)
                    .HasDatabaseName("IX_ItemRecipes_RecipeId");

                entity.Property(e => e.PreparationTimeMinutes).HasComment("Thời gian chuẩn bị (phút)");
                entity.Property(e => e.CookingTimeMinutes).HasComment("Thời gian nấu (phút)");
                entity.Property(e => e.Instructions).HasMaxLength(2000).HasComment("Hướng dẫn chế biến (nullable)");
                entity.Property(e => e.Notes).HasMaxLength(1000).HasComment("Ghi chú (nullable)");            });

            modelBuilder.Entity<Recipes.ModifierRecipe>(entity =>
            {
                entity.ToTable("ModifierRecipes", "Inventory", t => t.HasComment("Bảng chứa thông tin Modifier Recipe"));
                entity.ConfigureBaseModel();

                entity.Property(e => e.ModifierRecipeName)
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasComment("Tên Modifier Recipe");

                entity.Property(e => e.Description)
                    .HasMaxLength(500)
                    .HasComment("Mô tả (nullable)");
                entity.Property(e => e.RecipeId)
                    .IsRequired(false)
                    .HasComment("FK tới Recipe (nullable/foreign reference)");

                entity.HasOne<Recipes.Recipe>()
                    .WithMany()
                    .HasForeignKey(mr => mr.RecipeId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .HasConstraintName("FK_ModifierRecipes_Recipes_RecipeId");

                entity.Property(e => e.ItemModifierId)
                    .IsRequired()
                    .HasComment("FK tới ItemModifier (theo domain Catalog)");

                entity.HasOne<Modifiers.ItemModifierAssignment>()
                    .WithMany()
                    .HasForeignKey(mr => mr.ItemModifierId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ModifierRecipes_ItemModifierAssignments_ItemModifierId");

                entity.Property(e => e.IsActive).HasComment("Flag active");
                entity.Property<byte[]>("RowVersion")
                    .IsRowVersion()
                    .IsConcurrencyToken()
                    .HasColumnName("RowVersion")
                    .HasColumnType("rowversion")
                    .HasComment("Ngăn xung đột khi nhiều người/thành phần hệ thống cùng sửa ModifierRecipe");
            });

            modelBuilder.Entity<Inventory.InventoryItemUnit>(entity =>
            {
                entity.ToTable("InventoryItemUnits", "Inventory", t => t.HasComment("Bảng chứa thông tin đơn vị hàng tồn kho"));
                entity.ConfigureBaseModel();

                entity.Property(e => e.InventoryItemUnitName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Tên đơn vị bổ sung (Box, Piece)");

                entity.Property(e => e.ConversionFactorToBase)
                    .IsRequired()
                    .HasColumnType("decimal(18,6)")
                    .HasComment("Hệ số quy đổi về đơn vị cơ sở");

                entity.Property(e => e.CostPerUnit)
                    .HasColumnType("decimal(18,4)")
                    .IsRequired(false)
                    .HasComment("Chi phí trên mỗi đơn vị (nullable)");

                entity.Property(e => e.InventoryItemId)
                    .IsRequired()
                    .HasComment("FK tới InventoryItem");

                entity.HasIndex(e => e.InventoryItemId)
                    .HasDatabaseName("IX_InventoryItemUnits_InventoryItemId");            });

            // Supplier
            modelBuilder.Entity<Inventory.Supplier>(entity =>
            {
                entity.ToTable("Suppliers", "Inventory", t => t.HasComment("Bảng chứa thông tin nhà cung cấp"));
                entity.ConfigureBaseModel();

                entity.Property(e => e.SupplierCode)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Mã nhà cung cấp");

                entity.HasIndex(e => e.SupplierCode)
                    .HasDatabaseName("IX_Suppliers_SupplierCode")
                    .IsUnique();

                entity.Property(e => e.SupplierName)
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasComment("Tên nhà cung cấp");

                entity.Property(e => e.ContactInfo)
                    .HasMaxLength(500)
                    .HasComment("Thông tin liên hệ (nullable)");            });

            // PurchaseOrder
            modelBuilder.Entity<Inventory.PurchaseOrder>(entity =>
            {
                entity.ToTable("PurchaseOrders", "Inventory", t => t.HasComment("Bảng chứa thông tin đơn đặt hàng từ nhà cung cấp"));
                entity.ConfigureBaseModel();

                entity.Property(e => e.PoNumber)
                    .HasMaxLength(100)
                    .HasComment("Số PO (nullable)");

                entity.HasIndex(e => e.PoNumber)
                    .HasDatabaseName("IX_PurchaseOrders_PoNumber");

                entity.Property(e => e.SupplierId)
                    .IsRequired()
                    .HasComment("FK tới Supplier");

                entity.HasOne(po => po.Supplier)
                    .WithMany()
                    .HasForeignKey(po => po.SupplierId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_PurchaseOrders_Suppliers_SupplierId");

                entity.HasIndex(e => e.SupplierId)
                    .HasDatabaseName("IX_PurchaseOrders_SupplierId");

                entity.HasMany(po => po.Lines)
                    .WithOne(pol => pol.PurchaseOrder)
                    .HasForeignKey(pol => pol.PurchaseOrderId)
                    .OnDelete(DeleteBehavior.Cascade);            });

            // PurchaseOrderLine
            modelBuilder.Entity<Inventory.PurchaseOrderLine>(entity =>
            {
                entity.ToTable("PurchaseOrderLines", "Inventory", t => t.HasComment("Bảng chứa thông tin dòng chi tiết đơn đặt hàng"));
                entity.ConfigureBaseModel();

                entity.Property(e => e.PurchaseOrderId)
                    .IsRequired()
                    .HasComment("FK tới PurchaseOrder");

                entity.Property(e => e.InventoryItemId)
                    .IsRequired()
                    .HasComment("FK tới InventoryItem");

                entity.HasOne(pol => pol.InventoryItem)
                    .WithMany()
                    .HasForeignKey(pol => pol.InventoryItemId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_PurchaseOrderLines_InventoryItems_InventoryItemId");

                entity.Property(e => e.OrderedQuantityInBase)
                    .IsRequired()
                    .HasColumnType("decimal(18,6)")
                    .HasComment("Số lượng đặt (quy về base unit)");

                entity.Property(e => e.ReceivedQuantityInBase)
                    .HasColumnType("decimal(18,6)")
                    .IsRequired(false)
                    .HasComment("Số lượng đã nhận (quy về base unit, nullable)");

                entity.Property(e => e.ItemUnitId)
                    .IsRequired(false)
                    .HasComment("FK tới InventoryItemUnit (nullable)");

                entity.HasOne(pol => pol.ItemUnit)
                    .WithMany()
                    .HasForeignKey(pol => pol.ItemUnitId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .HasConstraintName("FK_PurchaseOrderLines_InventoryItemUnits_ItemUnitId");

                entity.Property(e => e.UnitPrice)
                    .HasColumnType("decimal(18,4)")
                    .IsRequired(false)
                    .HasComment("Giá trên mỗi đơn vị (nullable)");

                entity.HasIndex(e => new { e.PurchaseOrderId, e.InventoryItemId })
                    .HasDatabaseName("IX_PurchaseOrderLines_PurchaseOrderId_InventoryItemId");            });

            // InventoryTransaction
            modelBuilder.Entity<Inventory.InventoryTransaction>(entity =>
            {
                entity.ToTable("InventoryTransactions", "Inventory", t => t.HasComment("Bảng chứa thông tin giao dịch kho (nhập/xuất/chuyển/điều chỉnh)"));
                entity.ConfigureBaseModel();

                entity.Property(e => e.TransactionType)
                    .IsRequired()
                    .HasComment("Loại giao dịch (Receipt/Issue/Transfer/Adjustment)");

                entity.Property(e => e.InventoryItemId)
                    .IsRequired()
                    .HasComment("FK tới InventoryItem");

                entity.HasOne(it => it.InventoryItem)
                    .WithMany()
                    .HasForeignKey(it => it.InventoryItemId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_InventoryTransactions_InventoryItems_InventoryItemId");

                entity.Property(e => e.QuantityInBase)
                    .IsRequired()
                    .HasColumnType("decimal(18,6)")
                    .HasComment("Số lượng (quy về base unit)");

                entity.Property(e => e.ItemUnitId)
                    .IsRequired(false)
                    .HasComment("FK tới InventoryItemUnit (nullable)");

                entity.HasOne(it => it.ItemUnit)
                    .WithMany()
                    .HasForeignKey(it => it.ItemUnitId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .HasConstraintName("FK_InventoryTransactions_InventoryItemUnits_ItemUnitId");

                entity.Property(e => e.TotalCost)
                    .HasColumnType("decimal(18,4)")
                    .IsRequired(false)
                    .HasComment("Tổng chi phí giao dịch (nullable)");

                entity.Property(e => e.ReferenceId)
                    .IsRequired(false)
                    .HasComment("ID tham chiếu nguồn gốc (nullable)");

                entity.Property(e => e.ReferenceType)
                    .HasMaxLength(100)
                    .HasComment("Loại tham chiếu (nullable)");

                entity.HasIndex(e => new { e.InventoryItemId, e.CreatedDate })
                    .HasDatabaseName("IX_InventoryTransactions_InventoryItemId_CreatedDate");            });

            // InventoryCount
            modelBuilder.Entity<Inventory.InventoryCount>(entity =>
            {
                entity.ToTable("InventoryCounts", "Inventory", t => t.HasComment("Bảng chứa thông tin phiếu kiểm kê kho"));
                entity.ConfigureBaseModel();

                entity.Property(e => e.CountedAt)
                    .IsRequired()
                    .HasColumnType("datetime2")
                    .HasComment("Thời điểm kiểm kê");

                entity.HasMany(ic => ic.Lines)
                    .WithOne(icl => icl.InventoryCount)
                    .HasForeignKey(icl => icl.InventoryCountId)
                    .OnDelete(DeleteBehavior.Cascade);            });

            // InventoryCountLine
            modelBuilder.Entity<Inventory.InventoryCountLine>(entity =>
            {
                entity.ToTable("InventoryCountLines", "Inventory", t => t.HasComment("Bảng chứa thông tin dòng chi tiết phiếu kiểm kê"));
                entity.ConfigureBaseModel();

                entity.Property(e => e.InventoryCountId)
                    .IsRequired()
                    .HasComment("FK tới InventoryCount");

                entity.Property(e => e.InventoryItemId)
                    .IsRequired()
                    .HasComment("FK tới InventoryItem");

                entity.HasOne(icl => icl.InventoryItem)
                    .WithMany()
                    .HasForeignKey(icl => icl.InventoryItemId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_InventoryCountLines_InventoryItems_InventoryItemId");

                entity.Property(e => e.CountedQuantityInBase)
                    .IsRequired()
                    .HasColumnType("decimal(18,6)")
                    .HasComment("Số lượng đếm được (quy về base unit)");

                entity.HasIndex(e => new { e.InventoryCountId, e.InventoryItemId })
                    .HasDatabaseName("IX_InventoryCountLines_InventoryCountId_InventoryItemId");            });

            // StockAdjustment
            modelBuilder.Entity<Inventory.StockAdjustment>(entity =>
            {
                entity.ToTable("StockAdjustments", "Inventory", t => t.HasComment("Bảng chứa thông tin điều chỉnh tồn kho"));
                entity.ConfigureBaseModel();

                entity.Property(e => e.InventoryItemId)
                    .IsRequired()
                    .HasComment("FK tới InventoryItem");

                entity.HasOne(sa => sa.InventoryItem)
                    .WithMany()
                    .HasForeignKey(sa => sa.InventoryItemId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_StockAdjustments_InventoryItems_InventoryItemId");

                entity.Property(e => e.QuantityInBase)
                    .IsRequired()
                    .HasColumnType("decimal(18,6)")
                    .HasComment("Số lượng điều chỉnh (quy về base unit, dương = tăng, âm = giảm)");

                entity.Property(e => e.Reason)
                    .HasMaxLength(500)
                    .HasComment("Lý do điều chỉnh (nullable)");

                entity.Property(e => e.AdjustedAt)
                    .IsRequired()
                    .HasColumnType("datetime2")
                    .HasComment("Thời điểm điều chỉnh");

                entity.HasIndex(e => new { e.InventoryItemId, e.AdjustedAt })
                    .HasDatabaseName("IX_StockAdjustments_InventoryItemId_AdjustedAt");            });
        }
    }
}
