using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payments = RestaurantManagementApp.Domain.Models.Payments;
using Orders = RestaurantManagementApp.Domain.Models.Orders;

namespace RestaurantManagementApp.Infrastructure.Data.Configurations
{
    public static class PaymentsModelBuilderExtensions
    {
        public static void ApplyPaymentsConfigurations(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Payments.PaymentMethod>(entity =>
            {
                entity.ToTable("PaymentMethods", "Payments", t => t.HasComment("Bảng chứa phương thức thanh toán"));
                entity.ConfigureBaseModel();
                
                entity.Property(e => e.PaymentMethodName)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasComment("Tên phương thức");

                entity.HasIndex(e => e.PaymentMethodName)
                    .HasDatabaseName("IX_PaymentMethods_PaymentMethodName");
            });

            modelBuilder.Entity<Payments.Payment>(entity =>
            {
                entity.ToTable("Payments", "Payments", t => t.HasComment("Bảng chứa các giao dịch thanh toán"));
                entity.ConfigureBaseModel();
                
                entity.Property(e => e.Amount)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)")
                    .HasComment("Số tiền thanh toán");

                entity.HasOne(e => e.PaymentMethod)
                    .WithMany()
                    .HasForeignKey(e => e.PaymentMethodId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Payments.PaymentLine>(entity =>
            {
                entity.ToTable("PaymentLines", "Payments", t => t.HasComment("Bảng chi tiết dòng thanh toán"));
                entity.ConfigureBaseModel();
                
                entity.Property(e => e.Amount)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)")
                    .HasComment("Số tiền dòng thanh toán");

                entity.Property(e => e.BillId)
                    .IsRequired(false)
                    .HasComment("FK tới Bill (nullable)");

                entity.HasOne(pl => pl.Payment)
                    .WithMany(p => p.Lines)
                    .HasForeignKey(pl => pl.PaymentId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => e.BillId)
                    .HasDatabaseName("IX_PaymentLines_BillId");
            });

            modelBuilder.Entity<Payments.Refund>(entity =>
            {
                entity.ToTable("Refunds", "Payments", t => t.HasComment("Bảng chứa thông tin refund"));
                entity.ConfigureBaseModel();
                
                entity.Property(e => e.Amount)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)")
                    .HasComment("Số tiền hoàn trả");            });
        }
    }
}
