using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orders = RestaurantManagementApp.Domain.Models.Orders;
using Catalog = RestaurantManagementApp.Domain.Models.Catalog;

namespace RestaurantManagementApp.Infrastructure.Data.Configurations
{
    public static class OrdersModelBuilderExtensions
    {
        public static void ApplyOrdersConfigurations(this ModelBuilder modelBuilder)
        {
            // Table
            modelBuilder.Entity<Orders.Table>(entity =>
            {
                entity.ToTable("Tables", "Orders", t => t.HasComment("Bảng chứa thông tin bàn trong nhà hàng"));
                entity.ConfigureBaseModel();

                entity.Property(e => e.TableName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Tên bàn");

                entity.HasIndex(e => e.TableName)
                    .HasDatabaseName("IX_Tables_TableName");

                entity.Property(e => e.RealCapacity)
                    .IsRequired()
                    .HasComment("Sức chứa thực tế của bàn (RealCapacity)");

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true)
                    .HasComment("Flag active");            
            });

            // Reservation
            modelBuilder.Entity<Orders.Reservation>(entity =>
            {
                entity.ToTable("Reservations", "Orders", t => t.HasComment("Bảng chứa thông tin đặt chỗ"));
                entity.ConfigureBaseModel();

                entity.Property(e => e.CustomerName)
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasComment("Tên khách hàng");

                entity.Property(e => e.CustomerPhoneNumber)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Số điện thoại khách hàng");

                entity.Property(e => e.CustomerEmail)
                    .HasMaxLength(200)
                    .HasComment("Email khách hàng (nullable)");

                entity.Property(e => e.CheckInAt)
                    .IsRequired(false)
                    .HasColumnType("datetime2")
                    .HasComment("Thời gian check-in (nullable)");

                entity.Property(e => e.CheckOutAt)
                    .IsRequired(false)
                    .HasColumnType("datetime2")
                    .HasComment("Thời gian check-out (nullable)");

                entity.Property(e => e.Status)
                    .IsRequired()
                    .HasComment("Trạng thái đặt chỗ");

                entity.Property(e => e.ConfirmationDeadline)
                    .IsRequired(false)
                    .HasColumnType("datetime2")
                    .HasComment("Hạn chót xác nhận đặt chỗ (nullable)");

                entity.HasMany(r => r.TableReservations)
                    .WithOne(tr => tr.Reservation)
                    .HasForeignKey(tr => tr.ReservationId)
                    .OnDelete(DeleteBehavior.Cascade);

                // row version for concurrency control
                entity.Property<byte[]>("RowVersion")
                    .IsRowVersion()
                    .HasColumnType("rowversion")
                    .HasComment("Row version for concurrency control");
            });

            // TableReservation
            modelBuilder.Entity<Orders.TableReservation>(entity =>
            {
                entity.ToTable("TableReservations", "Orders", t => t.HasComment("Bảng liên kết giữa bàn và đặt chỗ (N-N)"));
                entity.ConfigureBaseModel();

                entity.Property(e => e.TableId)
                    .IsRequired()
                    .HasComment("FK tới Table");

                entity.Property(e => e.ReservationTime)
                    .IsRequired()
                    .HasColumnType("datetime2")
                    .HasComment("Thời gian / timeslot của liên kết bàn-đặt chỗ");

                entity.HasOne(tr => tr.Table)
                    .WithMany()
                    .HasForeignKey(tr => tr.TableId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_TableReservations_Tables_TableId");

                entity.Property(e => e.ReservationId)
                    .IsRequired()
                    .HasComment("FK tới Reservation");

                entity.HasIndex(e => new { e.TableId, e.ReservationId })
                    .HasDatabaseName("IX_TableReservations_TableId_ReservationId");            });

            // Index for quick availability checks by table and timeslot
            modelBuilder.Entity<Orders.TableReservation>()
                .HasIndex(tr => new { tr.TableId, tr.ReservationTime })
                .HasDatabaseName("IX_TableReservations_TableId_ReservationTime");

            // TableType
            modelBuilder.Entity<Orders.TableType>(entity =>
            {
                entity.ToTable("TableTypes", "Orders", t => t.HasComment("Loại bàn (ví dụ: Window, Booth, Outdoor)"));
                entity.ConfigureBaseModel();

                entity.Property(e => e.TableTypeCode)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasComment("Mã loại bàn (unique code)");

                entity.Property(e => e.TableTypeName)
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasComment("Tên loại bàn");

                entity.Property(e => e.DefaultCapacity)
                    .IsRequired()
                    .HasComment("Số người tối đa mặc định cho loại bàn");

                entity.Property(e => e.Description)
                    .HasMaxLength(1000)
                    .HasComment("Mô tả loại bàn (nullable)");

                entity.HasIndex(e => e.TableTypeCode)
                    .IsUnique()
                    .HasDatabaseName("IX_TableTypes_TableTypeCode");
            });

            // Order
            modelBuilder.Entity<Orders.Order>(entity =>
            {
                entity.ToTable("Orders", "Orders", t => t.HasComment("Bảng chứa thông tin đơn hàng"));
                entity.ConfigureBaseModel();

                entity.Property(e => e.Note)
                    .HasMaxLength(1000)
                    .HasComment("Ghi chú đơn hàng (nullable)");

                entity.Property(e => e.ReservationId)
                    .IsRequired()
                    .HasComment("FK tới Reservation");

                entity.HasOne<Orders.Reservation>()
                    .WithMany(r => r.Orders)
                    .HasForeignKey(o => o.ReservationId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_Orders_Reservations_ReservationId");

                entity.Property(e => e.OrderStatus)
                    .IsRequired()
                    .HasComment("Trạng thái đơn hàng");

                entity.HasMany(o => o.OrderItems)
                    .WithOne()
                    .HasForeignKey(oi => oi.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => e.ReservationId)
                    .HasDatabaseName("IX_Orders_ReservationId");            });

            // OrderItem
            modelBuilder.Entity<Orders.OrderItem>(entity =>
            {
                entity.ToTable("OrderItems", "Orders", t => t.HasComment("Bảng chứa thông tin dòng chi tiết đơn hàng"));
                entity.ConfigureBaseModel();

                entity.Property(e => e.OrderId)
                    .IsRequired()
                    .HasComment("FK tới Order");

                entity.Property(e => e.ItemId)
                    .IsRequired()
                    .HasComment("FK tới Item (Catalog)");

                entity.HasOne<Catalog.Item>()
                    .WithMany()
                    .HasForeignKey(oi => oi.ItemId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_OrderItems_Items_ItemId");

                entity.Property(e => e.Quantity)
                    .IsRequired()
                    .HasComment("Số lượng");

                entity.Property(e => e.UnitPrice)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)")
                    .HasComment("Đơn giá");

                entity.HasIndex(e => new { e.OrderId, e.ItemId })
                    .HasDatabaseName("IX_OrderItems_OrderId_ItemId");            });

            // Bill
            modelBuilder.Entity<Orders.Bill>(entity =>
            {
                entity.ToTable("Bills", "Orders", t => t.HasComment("Bảng chứa thông tin hóa đơn"));
                entity.ConfigureBaseModel();

                entity.Property(e => e.BillNumber)
                    .HasMaxLength(100)
                    .HasComment("Mã số hóa đơn (nullable)");

                entity.HasIndex(e => e.BillNumber)
                    .HasDatabaseName("IX_Bills_BillNumber");

                entity.Property(e => e.IssuedAt)
                    .IsRequired()
                    .HasColumnType("datetime2")
                    .HasComment("Thời điểm phát hành hóa đơn");

                entity.Property(e => e.TotalAmount)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)")
                    .HasComment("Tổng tiền phải trả");

                entity.Property(e => e.PaidAmount)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)")
                    .HasComment("Số tiền đã thanh toán");

                entity.Property(e => e.Status)
                    .HasMaxLength(50)
                    .HasComment("Trạng thái hóa đơn (Unpaid, PartiallyPaid, Paid)");

                entity.HasMany(b => b.Lines)
                    .WithOne(bl => bl.Bill)
                    .HasForeignKey(bl => bl.BillId)
                    .OnDelete(DeleteBehavior.Cascade);            });

            // BillLine
            modelBuilder.Entity<Orders.BillLine>(entity =>
            {
                entity.ToTable("BillLines", "Orders", t => t.HasComment("Bảng chứa thông tin dòng chi tiết hóa đơn"));
                entity.ConfigureBaseModel();

                entity.Property(e => e.BillId)
                    .IsRequired()
                    .HasComment("FK tới Bill");

                entity.Property(e => e.OrderItemId)
                    .IsRequired(false)
                    .HasComment("FK tới OrderItem (nullable)");

                entity.HasOne(bl => bl.OrderItem)
                    .WithMany()
                    .HasForeignKey(bl => bl.OrderItemId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .HasConstraintName("FK_BillLines_OrderItems_OrderItemId");

                entity.Property(e => e.Quantity)
                    .HasColumnType("decimal(18,6)")
                    .IsRequired(false)
                    .HasComment("Số lượng (snapshot, nullable)");

                entity.Property(e => e.UnitPrice)
                    .HasColumnType("decimal(18,2)")
                    .IsRequired(false)
                    .HasComment("Đơn giá (snapshot, nullable)");

                entity.Property(e => e.LineTotal)
                    .HasColumnType("decimal(18,2)")
                    .IsRequired(false)
                    .HasComment("Tổng tiền dòng (snapshot, nullable)");

                entity.HasIndex(e => new { e.BillId, e.OrderItemId })
                    .HasDatabaseName("IX_BillLines_BillId_OrderItemId");            });

            // ReservationHold
            modelBuilder.Entity<Orders.ReservationHold>(entity =>
            {
                entity.ToTable("ReservationHolds", "Orders", t => t.HasComment("Bảng chứa các bản ghi giữ bàn tạm thời (holds)"));
                entity.ConfigureBaseModel();

                entity.Property(e => e.SessionId)
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasComment("Session identifier for the client hold flow");

                entity.Property(e => e.HoldStartTime)
                    .IsRequired()
                    .HasColumnType("datetime2")
                    .HasComment("Timeslot start that this hold targets");

                entity.Property(e => e.HoldExpiresAt)
                    .IsRequired()
                    .HasColumnType("datetime2")
                    .HasComment("When this hold expires (TTL)");

                entity.Property(e => e.ReservationId)
                    .IsRequired(false)
                    .HasComment("FK to Reservation when promoted (nullable)");

                entity.Property(e => e.Status)
                    .IsRequired()
                    .HasComment("Status of the hold lifecycle");

                entity.Property(e => e.TableId)
                    .IsRequired()
                    .HasComment("FK to Table");

                entity.HasOne(rh => rh.Table)
                    .WithMany()
                    .HasForeignKey(rh => rh.TableId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ReservationHolds_Tables_TableId");

                // Unique index as requested: SessionId + HoldStartTime
                entity.HasIndex(e => new { e.SessionId, e.HoldStartTime })
                    .IsUnique()
                    .HasDatabaseName("IX_ReservationHolds_SessionId_HoldStartTime");
            });
        }
    }
}
