using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantManagementApp.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddReservationHolds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Reservations_ReservationId1",
                schema: "Orders",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Orders_ReservationId1",
                schema: "Orders",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Capacity",
                schema: "Orders",
                table: "Tables");

            migrationBuilder.DropColumn(
                name: "CustomerContact",
                schema: "Orders",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "NumberOfGuests",
                schema: "Orders",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "ReservationTime",
                schema: "Orders",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "TableId",
                schema: "Orders",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "ReservationId1",
                schema: "Orders",
                table: "Orders");

            migrationBuilder.AddColumn<int>(
                name: "RealCapacity",
                schema: "Orders",
                table: "Tables",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "Sức chứa thực tế của bàn (RealCapacity)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ReservationTime",
                schema: "Orders",
                table: "TableReservations",
                type: "datetime2",
                nullable: false,
                comment: "Thời gian / timeslot của liên kết bàn-đặt chỗ",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<DateTime>(
                name: "CheckInAt",
                schema: "Orders",
                table: "Reservations",
                type: "datetime2",
                nullable: true,
                comment: "Thời gian check-in (nullable)");

            migrationBuilder.AddColumn<DateTime>(
                name: "CheckOutAt",
                schema: "Orders",
                table: "Reservations",
                type: "datetime2",
                nullable: true,
                comment: "Thời gian check-out (nullable)");

            migrationBuilder.AddColumn<DateTime>(
                name: "ConfirmationDeadline",
                schema: "Orders",
                table: "Reservations",
                type: "datetime2",
                nullable: true,
                comment: "Hạn chót xác nhận đặt chỗ (nullable)");

            migrationBuilder.AddColumn<string>(
                name: "CustomerEmail",
                schema: "Orders",
                table: "Reservations",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                comment: "Email khách hàng (nullable)");

            migrationBuilder.AddColumn<string>(
                name: "CustomerPhoneNumber",
                schema: "Orders",
                table: "Reservations",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                comment: "Số điện thoại khách hàng");

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "Orders",
                table: "Reservations",
                type: "rowversion",
                rowVersion: true,
                nullable: true,
                comment: "Row version for concurrency control");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                schema: "Orders",
                table: "Reservations",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "Trạng thái đặt chỗ");

            migrationBuilder.CreateTable(
                name: "ReservationHolds",
                schema: "Orders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    SessionId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "Session identifier for the client hold flow"),
                    HoldStartTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Timeslot start that this hold targets"),
                    HoldExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "When this hold expires (TTL)"),
                    ReservationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "FK to Reservation when promoted (nullable)"),
                    Status = table.Column<int>(type: "int", nullable: false, comment: "Status of the hold lifecycle"),
                    TableId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK to Table"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReservationHolds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReservationHolds_Tables_TableId",
                        column: x => x.TableId,
                        principalSchema: "Orders",
                        principalTable: "Tables",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                },
                comment: "Bảng chứa các bản ghi giữ bàn tạm thời (holds)");

            migrationBuilder.CreateTable(
                name: "TableTypes",
                schema: "Orders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    TableTypeCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, comment: "Mã loại bàn (unique code)"),
                    TableTypeName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "Tên loại bàn"),
                    DefaultCapacity = table.Column<int>(type: "int", nullable: false, comment: "Số người tối đa mặc định cho loại bàn"),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false, comment: "Mô tả loại bàn (nullable)"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TableTypes", x => x.Id);
                },
                comment: "Loại bàn (ví dụ: Window, Booth, Outdoor)");

            migrationBuilder.CreateIndex(
                name: "IX_TableReservations_TableId_ReservationTime",
                schema: "Orders",
                table: "TableReservations",
                columns: new[] { "TableId", "ReservationTime" });

            migrationBuilder.CreateIndex(
                name: "IX_ReservationHolds_SessionId_HoldStartTime",
                schema: "Orders",
                table: "ReservationHolds",
                columns: new[] { "SessionId", "HoldStartTime" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReservationHolds_TableId",
                schema: "Orders",
                table: "ReservationHolds",
                column: "TableId");

            migrationBuilder.CreateIndex(
                name: "IX_TableTypes_TableTypeCode",
                schema: "Orders",
                table: "TableTypes",
                column: "TableTypeCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReservationHolds",
                schema: "Orders");

            migrationBuilder.DropTable(
                name: "TableTypes",
                schema: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_TableReservations_TableId_ReservationTime",
                schema: "Orders",
                table: "TableReservations");

            migrationBuilder.DropColumn(
                name: "RealCapacity",
                schema: "Orders",
                table: "Tables");

            migrationBuilder.DropColumn(
                name: "CheckInAt",
                schema: "Orders",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "CheckOutAt",
                schema: "Orders",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "ConfirmationDeadline",
                schema: "Orders",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "CustomerEmail",
                schema: "Orders",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "CustomerPhoneNumber",
                schema: "Orders",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "Orders",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "Orders",
                table: "Reservations");

            migrationBuilder.AddColumn<int>(
                name: "Capacity",
                schema: "Orders",
                table: "Tables",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "Sức chứa của bàn");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ReservationTime",
                schema: "Orders",
                table: "TableReservations",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldComment: "Thời gian / timeslot của liên kết bàn-đặt chỗ");

            migrationBuilder.AddColumn<string>(
                name: "CustomerContact",
                schema: "Orders",
                table: "Reservations",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                comment: "Thông tin liên hệ khách");

            migrationBuilder.AddColumn<int>(
                name: "NumberOfGuests",
                schema: "Orders",
                table: "Reservations",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "Số lượng khách");

            migrationBuilder.AddColumn<DateTime>(
                name: "ReservationTime",
                schema: "Orders",
                table: "Reservations",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                comment: "Thời gian đặt chỗ");

            migrationBuilder.AddColumn<Guid>(
                name: "TableId",
                schema: "Orders",
                table: "Reservations",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                comment: "FK tới Table");

            migrationBuilder.AddColumn<Guid>(
                name: "ReservationId1",
                schema: "Orders",
                table: "Orders",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_ReservationId1",
                schema: "Orders",
                table: "Orders",
                column: "ReservationId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Reservations_ReservationId1",
                schema: "Orders",
                table: "Orders",
                column: "ReservationId1",
                principalSchema: "Orders",
                principalTable: "Reservations",
                principalColumn: "Id");
        }
    }
}
