using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Employees = RestaurantManagementApp.Domain.Models.Users.Employees;
using Contracts = RestaurantManagementApp.Domain.Models.Users.Contracts;

namespace RestaurantManagementApp.Infrastructure.Data.Configurations
{
    public static class UsersModelBuilderExtensions
    {
        public static void ApplyUsersConfigurations(this ModelBuilder modelBuilder)
        {
            // Employee mapping (properties)
            modelBuilder.Entity<Employees.Employee>(entity =>
            {
                entity.ToTable("Employees", "HumanResources", t => t.HasComment("Bảng chứa thông tin nhân viên"));
                entity.ConfigureBaseModel();
                
                entity.Property(e => e.FirstName)
                    .HasMaxLength(100)
                    .HasComment("First name (nullable)");

                entity.Property(e => e.LastName)
                    .HasMaxLength(100)
                    .HasComment("Last name (nullable)");

                entity.Property(e => e.Email)
                    .HasMaxLength(200)
                    .HasComment("Contact email (nullable)");

                entity.HasIndex(e => e.Email)
                    .HasDatabaseName("IX_Employees_Email");

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true)
                    .HasComment("Active flag");            });

            // TPT for Employee actor inheritance
            modelBuilder.Entity<Employees.Chef>().ToTable("Chefs", "HumanResources");
            modelBuilder.Entity<Employees.Server>().ToTable("Servers", "HumanResources");
            modelBuilder.Entity<Employees.Cashier>().ToTable("Cashiers", "HumanResources");

            // Employee -> UserAccount relationship (optional)
            modelBuilder.Entity<Employees.Employee>(entity =>
            {
                entity.ToTable("Employees", "HumanResources");

                entity.HasOne(e => e.UserAccount)
                    .WithMany()
                    .HasForeignKey(e => e.UserAccountId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.SetNull)
                    .HasConstraintName("FK_Employees_UserAccount_UserAccountId");

                entity.HasIndex(e => e.UserAccountId).HasDatabaseName("IX_Employees_UserAccountId");
            });

            // Contracts (TPT root)
            modelBuilder.Entity<Contracts.Contract>(entity =>
            {
                entity.ToTable("Contracts", "HumanResources", t => t.HasComment("Bảng chứa thông tin hợp đồng (base type). Mỗi bản ghi liên kết tới một Employee"));
                entity.HasKey(c => c.Id);

                entity.HasOne(c => c.Employee)
                    .WithMany(e => e.Contracts)
                    .HasForeignKey(c => c.EmployeeId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_Contracts_Employees_EmployeeId");

                entity.Property(c => c.EmployeeId)
                    .IsRequired()
                    .HasComment("FK tới Employee");

                entity.Property(c => c.StartDate)
                    .IsRequired()
                    .HasColumnType("datetime2")
                    .HasComment("Ngày bắt đầu hợp đồng (UTC)");

                entity.Property(c => c.EndDate)
                    .IsRequired(false)
                    .HasColumnType("datetime2")
                    .HasComment("Ngày kết thúc hợp đồng (nullable)");

                entity.HasIndex(c => c.EmployeeId)
                    .HasDatabaseName("IX_Contracts_EmployeeId");            });

            modelBuilder.Entity<Contracts.HourlyContract>(entity =>
            {
                entity.ToTable("HourlyContracts", "HumanResources", t => t.HasComment("Bảng chứa các thuộc tính riêng cho hợp đồng theo giờ (HourlyContract)"));
                entity.Property(h => h.HourlyRate)
                    .IsRequired()
                    .HasColumnType("decimal(18,4)")
                    .HasComment("Mức lương theo giờ (decimal)");

                entity.Property(h => h.HoursWorkedThisPeriod)
                    .HasComment("Số giờ làm trong kỳ (double)");
            });

            modelBuilder.Entity<Contracts.SalariedContract>(entity =>
            {
                entity.ToTable("SalariedContracts", "HumanResources", t => t.HasComment("Bảng chứa thuộc tính cho hợp đồng lương cố định (SalariedContract)"));
                entity.Property(s => s.AnnualSalary)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)")
                    .HasComment("Mức lương hàng năm");
            });

            modelBuilder.Entity<Contracts.ContractWorker>(entity =>
            {
                entity.ToTable("ContractWorkers", "HumanResources", t => t.HasComment("Bảng chứa thuộc tính cho nhân viên làm theo hợp đồng (ContractWorker)"));
                entity.Property(cw => cw.ContractAmount)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)")
                    .HasComment("Tổng giá trị hợp đồng (decimal)");

                entity.Property(cw => cw.ContractStart)
                    .IsRequired()
                    .HasColumnType("datetime2")
                    .HasComment("Ngày bắt đầu hợp đồng (theo hợp đồng)");

                entity.Property(cw => cw.ContractEnd)
                    .IsRequired()
                    .HasColumnType("datetime2")
                    .HasComment("Ngày kết thúc hợp đồng (theo hợp đồng)");
            });

            modelBuilder.Entity<Contracts.PartTimeContract>(entity =>
            {
                entity.ToTable("PartTimeContracts", "HumanResources", t => t.HasComment("Bảng chứa thuộc tính cho hợp đồng bán thời gian (PartTimeContract)"));
                entity.Property(p => p.HourlyRate)
                    .IsRequired()
                    .HasColumnType("decimal(18,4)")
                    .HasComment("Mức lương theo giờ cho bán thời gian");

                entity.Property(p => p.AverageWeeklyHours)
                    .HasComment("Trung bình số giờ/tuần (double) ");
            });
        }
    }
}
