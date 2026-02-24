using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantManagementApp.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCatalogAndOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Orders");

            migrationBuilder.EnsureSchema(
                name: "Catalog");

            migrationBuilder.CreateTable(
                name: "Bills",
                schema: "Orders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    BillNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "Mã số hóa đơn (nullable)"),
                    IssuedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Thời điểm phát hành hóa đơn"),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "Tổng tiền phải trả"),
                    PaidAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "Số tiền đã thanh toán"),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, comment: "Trạng thái hóa đơn (Unpaid, PartiallyPaid, Paid)"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bills", x => x.Id);
                },
                comment: "Bảng chứa thông tin hóa đơn");

            migrationBuilder.CreateTable(
                name: "ItemCategories",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    ItemCategoryCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ItemCategoryName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, comment: "Tên danh mục"),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false, comment: "Mô tả danh mục"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "Flag active"),
                    ParentCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "FK tới danh mục cha (nullable)"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemCategories_ItemCategories_ParentCategoryId",
                        column: x => x.ParentCategoryId,
                        principalSchema: "Catalog",
                        principalTable: "ItemCategories",
                        principalColumn: "Id");
                },
                comment: "Bảng chứa danh mục món");

            migrationBuilder.CreateTable(
                name: "ItemModifierGroups",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    ItemModifierGroupCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ItemModifierGroupName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, comment: "Tên nhóm modifier"),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false, comment: "Bắt buộc chọn modifier?"),
                    MinSelection = table.Column<int>(type: "int", nullable: false, comment: "Số lựa chọn tối thiểu"),
                    MaxSelection = table.Column<int>(type: "int", nullable: false, comment: "Số lựa chọn tối đa"),
                    IsExclusive = table.Column<bool>(type: "bit", nullable: false, comment: "Exclusive flag - chỉ chọn 1?"),
                    SortOrder = table.Column<int>(type: "int", nullable: false, comment: "Thứ tự sắp xếp"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "Flag active"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemModifierGroups", x => x.Id);
                },
                comment: "Bảng chứa thông tin nhóm modifier");

            migrationBuilder.CreateTable(
                name: "Items",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    ItemCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ItemName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, comment: "Tên món/Item"),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false, comment: "Mô tả Item"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true, comment: "Flag cho biết item đang hoạt động hay không"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.Id);
                },
                comment: "Bảng chứa thông tin món ăn/đồ uống/sản phẩm");

            migrationBuilder.CreateTable(
                name: "Reservations",
                schema: "Orders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    CustomerName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "Tên khách hàng"),
                    CustomerContact = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "Thông tin liên hệ khách"),
                    ReservationTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Thời gian đặt chỗ"),
                    NumberOfGuests = table.Column<int>(type: "int", nullable: false, comment: "Số lượng khách"),
                    TableId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK tới Table"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.Id);
                },
                comment: "Bảng chứa thông tin đặt chỗ");

            migrationBuilder.CreateTable(
                name: "Tables",
                schema: "Orders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    TableName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, comment: "Tên bàn"),
                    Capacity = table.Column<int>(type: "int", nullable: false, comment: "Sức chứa của bàn"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true, comment: "Flag active"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tables", x => x.Id);
                },
                comment: "Bảng chứa thông tin bàn trong nhà hàng");

            migrationBuilder.CreateTable(
                name: "ItemModifierOptions",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    ItemModifierOptionCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ItemModifierOptionName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, comment: "Tên option"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifierGroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemModifierOptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemModifierOptions_ItemModifierGroups_ModifierGroupId",
                        column: x => x.ModifierGroupId,
                        principalSchema: "Catalog",
                        principalTable: "ItemModifierGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Bảng chứa thông tin option của modifier (base type)");

            migrationBuilder.CreateTable(
                name: "ItemCategoryAssignments",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    ItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK tới Item"),
                    ItemCategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK tới ItemCategory"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemCategoryAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemCategoryAssignments_ItemCategories_ItemCategoryId",
                        column: x => x.ItemCategoryId,
                        principalSchema: "Catalog",
                        principalTable: "ItemCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemCategoryAssignments_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Catalog",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemModifierAssignments",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    MenuItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK tới Menu Item"),
                    ModifierGroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK tới ModifierGroup"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemModifierAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemModifierAssignments_ItemModifierGroups_ModifierGroupId",
                        column: x => x.ModifierGroupId,
                        principalSchema: "Catalog",
                        principalTable: "ItemModifierGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemModifierAssignments_Items_MenuItemId",
                        column: x => x.MenuItemId,
                        principalSchema: "Catalog",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Bảng liên kết giữa Item và ItemModifierGroup (N-N)");

            migrationBuilder.CreateTable(
                name: "ItemPrices",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    ItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK to Item"),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "Giá bán"),
                    Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false, comment: "Mã tiền tệ"),
                    PriceType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, comment: "Loại giá (Normal, HappyHour,...)"),
                    EffectiveFrom = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày bắt đầu hiệu lực của giá (nullable)"),
                    EffectiveTo = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày kết thúc hiệu lực của giá (nullable)"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true, comment: "Flag active cho giá"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemPrices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemPrices_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Catalog",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Bảng chứa thông tin giá món");

            migrationBuilder.CreateTable(
                name: "Orders",
                schema: "Orders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    Note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true, comment: "Ghi chú đơn hàng (nullable)"),
                    ReservationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK tới Reservation"),
                    OrderStatus = table.Column<int>(type: "int", nullable: false, comment: "Trạng thái đơn hàng"),
                    ReservationId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Reservations_ReservationId",
                        column: x => x.ReservationId,
                        principalSchema: "Orders",
                        principalTable: "Reservations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Reservations_ReservationId1",
                        column: x => x.ReservationId1,
                        principalSchema: "Orders",
                        principalTable: "Reservations",
                        principalColumn: "Id");
                },
                comment: "Bảng chứa thông tin đơn hàng");

            migrationBuilder.CreateTable(
                name: "TableReservations",
                schema: "Orders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    ReservationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReservationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK tới Reservation"),
                    TableId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK tới Table"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TableReservations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TableReservations_Reservations_ReservationId",
                        column: x => x.ReservationId,
                        principalSchema: "Orders",
                        principalTable: "Reservations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TableReservations_Tables_TableId",
                        column: x => x.TableId,
                        principalSchema: "Orders",
                        principalTable: "Tables",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                },
                comment: "Bảng liên kết giữa bàn và đặt chỗ (N-N)");

            migrationBuilder.CreateTable(
                name: "ItemModifierOptionAdditives",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    PriceDelta = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "Phần chênh lệch giá (cộng/trừ)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemModifierOptionAdditives", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemModifierOptionAdditives_ItemModifierOptions_Id",
                        column: x => x.Id,
                        principalSchema: "Catalog",
                        principalTable: "ItemModifierOptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Bảng chứa thông tin option additive (kế thừa từ ItemModifierOption)");

            migrationBuilder.CreateTable(
                name: "ItemModifierOptionMultipliers",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    Multiplier = table.Column<decimal>(type: "decimal(18,6)", nullable: false, comment: "Multiplier factor (e.g. 1.5)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemModifierOptionMultipliers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemModifierOptionMultipliers_ItemModifierOptions_Id",
                        column: x => x.Id,
                        principalSchema: "Catalog",
                        principalTable: "ItemModifierOptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Bảng chứa thông tin option multiplier (kế thừa từ ItemModifierOption)");

            migrationBuilder.CreateTable(
                name: "ItemModifierOptionOverrides",
                schema: "Catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    NewPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "Giá mới khi chọn option này")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemModifierOptionOverrides", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemModifierOptionOverrides_ItemModifierOptions_Id",
                        column: x => x.Id,
                        principalSchema: "Catalog",
                        principalTable: "ItemModifierOptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Bảng chứa thông tin option override (kế thừa từ ItemModifierOption)");

            migrationBuilder.CreateTable(
                name: "OrderItems",
                schema: "Orders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK tới Order"),
                    ItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK tới Item (Catalog)"),
                    Quantity = table.Column<int>(type: "int", nullable: false, comment: "Số lượng"),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "Đơn giá"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Catalog",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalSchema: "Orders",
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Bảng chứa thông tin dòng chi tiết đơn hàng");

            migrationBuilder.CreateTable(
                name: "BillLines",
                schema: "Orders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    BillId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK tới Bill"),
                    OrderItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "FK tới OrderItem (nullable)"),
                    Quantity = table.Column<decimal>(type: "decimal(18,6)", nullable: true, comment: "Số lượng (snapshot, nullable)"),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true, comment: "Đơn giá (snapshot, nullable)"),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: true, comment: "Tổng tiền dòng (snapshot, nullable)"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BillLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BillLines_Bills_BillId",
                        column: x => x.BillId,
                        principalSchema: "Orders",
                        principalTable: "Bills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BillLines_OrderItems_OrderItemId",
                        column: x => x.OrderItemId,
                        principalSchema: "Orders",
                        principalTable: "OrderItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                },
                comment: "Bảng chứa thông tin dòng chi tiết hóa đơn");

            migrationBuilder.CreateIndex(
                name: "IX_BillLines_BillId_OrderItemId",
                schema: "Orders",
                table: "BillLines",
                columns: new[] { "BillId", "OrderItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_BillLines_OrderItemId",
                schema: "Orders",
                table: "BillLines",
                column: "OrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Bills_BillNumber",
                schema: "Orders",
                table: "Bills",
                column: "BillNumber");

            migrationBuilder.CreateIndex(
                name: "IX_ItemCategories_ParentCategoryId",
                schema: "Catalog",
                table: "ItemCategories",
                column: "ParentCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemCategoryAssignments_ItemCategoryId",
                schema: "Catalog",
                table: "ItemCategoryAssignments",
                column: "ItemCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemCategoryAssignments_ItemId",
                schema: "Catalog",
                table: "ItemCategoryAssignments",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemModifierAssignments_MenuItemId_ModifierGroupId",
                schema: "Catalog",
                table: "ItemModifierAssignments",
                columns: new[] { "MenuItemId", "ModifierGroupId" });

            migrationBuilder.CreateIndex(
                name: "IX_ItemModifierAssignments_ModifierGroupId",
                schema: "Catalog",
                table: "ItemModifierAssignments",
                column: "ModifierGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemModifierOptions_ModifierGroupId",
                schema: "Catalog",
                table: "ItemModifierOptions",
                column: "ModifierGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemPrices_ItemId_PriceType_EffectiveFrom",
                schema: "Catalog",
                table: "ItemPrices",
                columns: new[] { "ItemId", "PriceType", "EffectiveFrom" });

            migrationBuilder.CreateIndex(
                name: "IX_Items_ItemName",
                schema: "Catalog",
                table: "Items",
                column: "ItemName");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ItemId",
                schema: "Orders",
                table: "OrderItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId_ItemId",
                schema: "Orders",
                table: "OrderItems",
                columns: new[] { "OrderId", "ItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_ReservationId",
                schema: "Orders",
                table: "Orders",
                column: "ReservationId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_ReservationId1",
                schema: "Orders",
                table: "Orders",
                column: "ReservationId1");

            migrationBuilder.CreateIndex(
                name: "IX_TableReservations_ReservationId",
                schema: "Orders",
                table: "TableReservations",
                column: "ReservationId");

            migrationBuilder.CreateIndex(
                name: "IX_TableReservations_TableId_ReservationId",
                schema: "Orders",
                table: "TableReservations",
                columns: new[] { "TableId", "ReservationId" });

            migrationBuilder.CreateIndex(
                name: "IX_Tables_TableName",
                schema: "Orders",
                table: "Tables",
                column: "TableName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BillLines",
                schema: "Orders");

            migrationBuilder.DropTable(
                name: "ItemCategoryAssignments",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "ItemModifierAssignments",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "ItemModifierOptionAdditives",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "ItemModifierOptionMultipliers",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "ItemModifierOptionOverrides",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "ItemPrices",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "TableReservations",
                schema: "Orders");

            migrationBuilder.DropTable(
                name: "Bills",
                schema: "Orders");

            migrationBuilder.DropTable(
                name: "OrderItems",
                schema: "Orders");

            migrationBuilder.DropTable(
                name: "ItemCategories",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "ItemModifierOptions",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "Tables",
                schema: "Orders");

            migrationBuilder.DropTable(
                name: "Items",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "Orders",
                schema: "Orders");

            migrationBuilder.DropTable(
                name: "ItemModifierGroups",
                schema: "Catalog");

            migrationBuilder.DropTable(
                name: "Reservations",
                schema: "Orders");
        }
    }
}
