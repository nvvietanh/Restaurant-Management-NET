using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantManagementApp.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AuthRbac_GuidIds_20260212 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Security");

            migrationBuilder.EnsureSchema(
                name: "HumanResources");

            migrationBuilder.EnsureSchema(
                name: "Inventory");

            migrationBuilder.EnsureSchema(
                name: "Payments");

            migrationBuilder.EnsureSchema(
                name: "RBAC");

            migrationBuilder.CreateTable(
                name: "InventoryCounts",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    CountedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Thời điểm kiểm kê"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryCounts", x => x.Id);
                },
                comment: "Bảng chứa thông tin phiếu kiểm kê kho");

            migrationBuilder.CreateTable(
                name: "PaymentMethods",
                schema: "Payments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    PaymentMethodName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "Tên phương thức"),
                    Provider = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentMethods", x => x.Id);
                },
                comment: "Bảng chứa phương thức thanh toán");

            migrationBuilder.CreateTable(
                name: "Permissions",
                schema: "RBAC",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    Resource = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "Resource name"),
                    Action = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, comment: "Action name"),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true, comment: "Mô tả quyền (nullable)"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.Id);
                },
                comment: "Bảng chứa các quyền (Permissions) của user trong hệ thống");

            migrationBuilder.CreateTable(
                name: "Recipes",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    RecipeCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RecipeName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false, comment: "Tên công thức"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recipes", x => x.Id);
                },
                comment: "Bảng chứa thông tin công thức");

            migrationBuilder.CreateTable(
                name: "Roles",
                schema: "RBAC",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    RoleName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "Tên vai trò"),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true, comment: "Mô tả"),
                    IsAdmin = table.Column<bool>(type: "bit", nullable: false),
                    IsImmutable = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                },
                comment: "Bảng chứa các vai trò (Roles) của user trong hệ thống");

            migrationBuilder.CreateTable(
                name: "Suppliers",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    SupplierCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, comment: "Mã nhà cung cấp"),
                    SupplierName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "Tên nhà cung cấp"),
                    ContactInfo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "Thông tin liên hệ (nullable)"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suppliers", x => x.Id);
                },
                comment: "Bảng chứa thông tin nhà cung cấp");

            migrationBuilder.CreateTable(
                name: "Units",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    UnitOfMeasureName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, comment: "Tên đơn vị (ví dụ: Kilogram, Piece)"),
                    Abbreviation = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true, comment: "Viết tắt của đơn vị (ví dụ: kg, pc)"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Units", x => x.Id);
                },
                comment: "Bảng chứa thông tin đơn vị đo lường");

            migrationBuilder.CreateTable(
                name: "UserAccounts",
                schema: "Security",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "Tên đăng nhập (unique)"),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, comment: "Email (nullable)"),
                    PasswordHash = table.Column<byte[]>(type: "varbinary(max)", nullable: false, comment: "Password hash (PBKDF2/Argon2)"),
                    PasswordSalt = table.Column<byte[]>(type: "varbinary(max)", nullable: false, comment: "Password salt"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true, comment: "Active flag"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "Người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày sửa cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "Người sửa cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAccounts", x => x.Id);
                },
                comment: "Bảng chứa thông tin tài khoản người dùng để đăng nhập hệ thống");

            migrationBuilder.CreateTable(
                name: "Payments",
                schema: "Payments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    PaidAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "Số tiền thanh toán"),
                    PaymentMethodId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExternalReference = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payments_PaymentMethods_PaymentMethodId",
                        column: x => x.PaymentMethodId,
                        principalSchema: "Payments",
                        principalTable: "PaymentMethods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                },
                comment: "Bảng chứa các giao dịch thanh toán");

            migrationBuilder.CreateTable(
                name: "ItemRecipes",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    ItemRecipeName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false, comment: "Tên công thức món"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "Mô tả công thức (nullable)"),
                    ItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK tới Menu Item"),
                    RecipeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK tới Recipe"),
                    PreparationTimeMinutes = table.Column<int>(type: "int", nullable: false, comment: "Thời gian chuẩn bị (phút)"),
                    CookingTimeMinutes = table.Column<int>(type: "int", nullable: false, comment: "Thời gian nấu (phút)"),
                    Instructions = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true, comment: "Hướng dẫn chế biến (nullable)"),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true, comment: "Ghi chú (nullable)"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemRecipes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemRecipes_Items_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "Catalog",
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemRecipes_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalSchema: "Inventory",
                        principalTable: "Recipes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Bảng liên kết giữa Menu Item và Recipe (1-M)");

            migrationBuilder.CreateTable(
                name: "ModifierRecipes",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    ModifierRecipeName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false, comment: "Tên Modifier Recipe"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "Mô tả (nullable)"),
                    RecipeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "FK tới Recipe (nullable/foreign reference)"),
                    ItemModifierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK tới ItemModifier (theo domain Catalog)"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, comment: "Flag active"),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true, comment: "Ngăn xung đột khi nhiều người/thành phần hệ thống cùng sửa ModifierRecipe"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModifierRecipes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ModifierRecipes_ItemModifierAssignments_ItemModifierId",
                        column: x => x.ItemModifierId,
                        principalSchema: "Catalog",
                        principalTable: "ItemModifierAssignments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ModifierRecipes_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalSchema: "Inventory",
                        principalTable: "Recipes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                },
                comment: "Bảng chứa thông tin Modifier Recipe");

            migrationBuilder.CreateTable(
                name: "RoleHierarchies",
                schema: "RBAC",
                columns: table => new
                {
                    ParentRoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChildRoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleHierarchies", x => new { x.ParentRoleId, x.ChildRoleId });
                    table.ForeignKey(
                        name: "FK_RoleHierarchies_Roles_ChildRoleId",
                        column: x => x.ChildRoleId,
                        principalSchema: "RBAC",
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RoleHierarchies_Roles_ParentRoleId",
                        column: x => x.ParentRoleId,
                        principalSchema: "RBAC",
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                },
                comment: "Bảng chứa cấu trúc phân cấp của vai trò. Role cha gồm các quyền của Role con. Quan hệ role cha và role con là N-N.");

            migrationBuilder.CreateTable(
                name: "RolePermissions",
                schema: "RBAC",
                columns: table => new
                {
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PermissionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermissions", x => new { x.RoleId, x.PermissionId });
                    table.ForeignKey(
                        name: "FK_RolePermissions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalSchema: "RBAC",
                        principalTable: "Permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Roles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "RBAC",
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Bảng liên kết Role và Permission (N-N)");

            migrationBuilder.CreateTable(
                name: "SoDRules",
                schema: "RBAC",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleAId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleBId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true, comment: "Mô tả rule (nullable)"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SoDRules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SoDRules_RoleA_RoleId",
                        column: x => x.RoleAId,
                        principalSchema: "RBAC",
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SoDRules_RoleB_RoleId",
                        column: x => x.RoleBId,
                        principalSchema: "RBAC",
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                },
                comment: "Bảng chứa các quy tắc phân tách chức năng (Segregation of Duties - SoD). Các quy tắc này xác định các cặp vai trò không được phép gán cùng một user để ngăn xung đột quyền.");

            migrationBuilder.CreateTable(
                name: "PurchaseOrders",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    PoNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "Số PO (nullable)"),
                    SupplierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK tới Supplier"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseOrders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseOrders_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalSchema: "Inventory",
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                },
                comment: "Bảng chứa thông tin đơn đặt hàng từ nhà cung cấp");

            migrationBuilder.CreateTable(
                name: "InventoryItems",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    IventoryItemCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InventoryItemName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, comment: "Tên mặt hàng"),
                    Sku = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, comment: "SKU mã hàng (nullable)"),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true, comment: "Mô tả (nullable)"),
                    BaseUnitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK tới UnitOfMeasure (base unit)"),
                    BaseUnitId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryItems_Units_BaseUnitId",
                        column: x => x.BaseUnitId,
                        principalSchema: "Inventory",
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryItems_Units_BaseUnitId1",
                        column: x => x.BaseUnitId1,
                        principalSchema: "Inventory",
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Bảng chứa thông tin mặt hàng trong kho");

            migrationBuilder.CreateTable(
                name: "Employees",
                schema: "HumanResources",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "First name (nullable)"),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "Last name (nullable)"),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, comment: "Contact email (nullable)"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true, comment: "Active flag"),
                    UserAccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Employees_UserAccount_UserAccountId",
                        column: x => x.UserAccountId,
                        principalSchema: "Security",
                        principalTable: "UserAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                },
                comment: "Bảng chứa thông tin nhân viên");

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                schema: "Security",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TokenHash = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false, comment: "Hash của refresh token (không lưu raw token)"),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Hết hạn của refresh token"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Thời điểm phát hành"),
                    CreatedByIp = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "IP khi phát hành (nullable)"),
                    RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Thời điểm thu hồi (nullable)"),
                    RevokedByIp = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "IP thu hồi (nullable)"),
                    RevokedReason = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, comment: "Lý do thu hồi (nullable)"),
                    ReplacedByTokenHash = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: true, comment: "Hash của token thay thế (nullable)"),
                    ReusedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Thời điểm bị tái sử dụng - phát hiện tấn công (nullable)"),
                    ReusedByIp = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "IP tái sử dụng (nullable)"),
                    LastUsedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Lần sử dụng cuối cùng (nullable)"),
                    LastUsedByIp = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "IP sử dụng cuối (nullable)"),
                    UserAccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_UserAccounts_UserAccountId",
                        column: x => x.UserAccountId,
                        principalSchema: "Security",
                        principalTable: "UserAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Bảng chứa các refresh token dùng để cấp mới access token mà không cần đăng nhập lại");

            migrationBuilder.CreateTable(
                name: "UserPermissions",
                schema: "Security",
                columns: table => new
                {
                    UserAccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PermissionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Thời điểm gán permission"),
                    AssignedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "ID người gán permission")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPermissions", x => new { x.UserAccountId, x.PermissionId });
                    table.ForeignKey(
                        name: "FK_UserPermissions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalSchema: "RBAC",
                        principalTable: "Permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserPermissions_UserAccounts_UserAccountId",
                        column: x => x.UserAccountId,
                        principalSchema: "Security",
                        principalTable: "UserAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Bảng liên kết UserAccount và Permission trực tiếp (N-N)");

            migrationBuilder.CreateTable(
                name: "UserRoles",
                schema: "Security",
                columns: table => new
                {
                    UserAccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AssignedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Thời điểm gán role"),
                    AssignedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, comment: "Người gán role (nullable)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => new { x.UserAccountId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "RBAC",
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserRoles_UserAccounts_UserAccountId",
                        column: x => x.UserAccountId,
                        principalSchema: "Security",
                        principalTable: "UserAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Bảng liên kết UserAccount và Role (N-N)");

            migrationBuilder.CreateTable(
                name: "PaymentLines",
                schema: "Payments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    PaymentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BillId = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "FK tới Bill (nullable)"),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "Số tiền dòng thanh toán"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentLines_Payments_PaymentId",
                        column: x => x.PaymentId,
                        principalSchema: "Payments",
                        principalTable: "Payments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Bảng chi tiết dòng thanh toán");

            migrationBuilder.CreateTable(
                name: "Refunds",
                schema: "Payments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    PaymentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "Số tiền hoàn trả"),
                    RefundedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExternalReference = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Refunds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Refunds_Payments_PaymentId",
                        column: x => x.PaymentId,
                        principalSchema: "Payments",
                        principalTable: "Payments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Bảng chứa thông tin refund");

            migrationBuilder.CreateTable(
                name: "InventoryCountLines",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    InventoryCountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK tới InventoryCount"),
                    InventoryItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK tới InventoryItem"),
                    CountedQuantityInBase = table.Column<decimal>(type: "decimal(18,6)", nullable: false, comment: "Số lượng đếm được (quy về base unit)"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryCountLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryCountLines_InventoryCounts_InventoryCountId",
                        column: x => x.InventoryCountId,
                        principalSchema: "Inventory",
                        principalTable: "InventoryCounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InventoryCountLines_InventoryItems_InventoryItemId",
                        column: x => x.InventoryItemId,
                        principalSchema: "Inventory",
                        principalTable: "InventoryItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                },
                comment: "Bảng chứa thông tin dòng chi tiết phiếu kiểm kê");

            migrationBuilder.CreateTable(
                name: "InventoryItemUnits",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    InventoryItemUnitName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, comment: "Tên đơn vị bổ sung (Box, Piece)"),
                    ConversionFactorToBase = table.Column<decimal>(type: "decimal(18,6)", nullable: false, comment: "Hệ số quy đổi về đơn vị cơ sở"),
                    CostPerUnit = table.Column<decimal>(type: "decimal(18,4)", nullable: true, comment: "Chi phí trên mỗi đơn vị (nullable)"),
                    InventoryItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK tới InventoryItem"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryItemUnits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryItemUnits_InventoryItems_InventoryItemId",
                        column: x => x.InventoryItemId,
                        principalSchema: "Inventory",
                        principalTable: "InventoryItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Bảng chứa thông tin đơn vị hàng tồn kho");

            migrationBuilder.CreateTable(
                name: "RecipeIngredients",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    InventoryItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK tới InventoryItem"),
                    RecipeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "FK tới Recipe/MenuItem (nullable)"),
                    QuantityInBase = table.Column<decimal>(type: "decimal(18,6)", nullable: false, comment: "Số lượng dùng (quy về base)"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecipeIngredients", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecipeIngredients_InventoryItems_InventoryItemId",
                        column: x => x.InventoryItemId,
                        principalSchema: "Inventory",
                        principalTable: "InventoryItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RecipeIngredients_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalSchema: "Inventory",
                        principalTable: "Recipes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Bảng chứa thông tin nguyên liệu trong công thức");

            migrationBuilder.CreateTable(
                name: "StockAdjustments",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    InventoryItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK tới InventoryItem"),
                    QuantityInBase = table.Column<decimal>(type: "decimal(18,6)", nullable: false, comment: "Số lượng điều chỉnh (quy về base unit, dương = tăng, âm = giảm)"),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "Lý do điều chỉnh (nullable)"),
                    AdjustedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Thời điểm điều chỉnh"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockAdjustments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StockAdjustments_InventoryItems_InventoryItemId",
                        column: x => x.InventoryItemId,
                        principalSchema: "Inventory",
                        principalTable: "InventoryItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                },
                comment: "Bảng chứa thông tin điều chỉnh tồn kho");

            migrationBuilder.CreateTable(
                name: "Cashiers",
                schema: "HumanResources",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    TerminalId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CanProcessRefunds = table.Column<bool>(type: "bit", nullable: false),
                    TillNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Shift = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cashiers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cashiers_Employees_Id",
                        column: x => x.Id,
                        principalSchema: "HumanResources",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Chefs",
                schema: "HumanResources",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    Specialty = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    YearsOfExperience = table.Column<int>(type: "int", nullable: false),
                    Certifications = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsHeadChef = table.Column<bool>(type: "bit", nullable: false),
                    Station = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chefs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Chefs_Employees_Id",
                        column: x => x.Id,
                        principalSchema: "HumanResources",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Contracts",
                schema: "HumanResources",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK tới Employee"),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Ngày bắt đầu hợp đồng (UTC)"),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày kết thúc hợp đồng (nullable)"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contracts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Contracts_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalSchema: "HumanResources",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                },
                comment: "Bảng chứa thông tin hợp đồng (base type). Mỗi bản ghi liên kết tới một Employee");

            migrationBuilder.CreateTable(
                name: "Servers",
                schema: "HumanResources",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    TableSection = table.Column<int>(type: "int", nullable: false),
                    MaxTables = table.Column<int>(type: "int", nullable: false),
                    IsTrainer = table.Column<bool>(type: "bit", nullable: false),
                    Languages = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Servers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Servers_Employees_Id",
                        column: x => x.Id,
                        principalSchema: "HumanResources",
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AccessTokens",
                schema: "Security",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Jti = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "JWT ID claim - unique identifier"),
                    TokenHash = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false, comment: "Hash của access token"),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Hết hạn của access token"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Thời điểm phát hành"),
                    CreatedByIp = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "IP khi phát hành (nullable)"),
                    RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Thời điểm thu hồi (nullable)"),
                    RevokedByIp = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "IP thu hồi (nullable)"),
                    RevokedReason = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true, comment: "Lý do thu hồi (nullable)"),
                    UserAccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RefreshTokenId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccessTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccessTokens_RefreshTokens_RefreshTokenId",
                        column: x => x.RefreshTokenId,
                        principalSchema: "Security",
                        principalTable: "RefreshTokens",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_AccessTokens_UserAccounts_UserAccountId",
                        column: x => x.UserAccountId,
                        principalSchema: "Security",
                        principalTable: "UserAccounts",
                        principalColumn: "Id");
                },
                comment: "Bảng chứa các access token để có thể blacklist/revoke khi cần");

            migrationBuilder.CreateTable(
                name: "InventoryTransactions",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    TransactionType = table.Column<int>(type: "int", nullable: false, comment: "Loại giao dịch (Receipt/Issue/Transfer/Adjustment)"),
                    InventoryItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK tới InventoryItem"),
                    QuantityInBase = table.Column<decimal>(type: "decimal(18,6)", nullable: false, comment: "Số lượng (quy về base unit)"),
                    ItemUnitId = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "FK tới InventoryItemUnit (nullable)"),
                    TotalCost = table.Column<decimal>(type: "decimal(18,4)", nullable: true, comment: "Tổng chi phí giao dịch (nullable)"),
                    ReferenceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID tham chiếu nguồn gốc (nullable)"),
                    ReferenceType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true, comment: "Loại tham chiếu (nullable)"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryTransactions_InventoryItemUnits_ItemUnitId",
                        column: x => x.ItemUnitId,
                        principalSchema: "Inventory",
                        principalTable: "InventoryItemUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_InventoryTransactions_InventoryItems_InventoryItemId",
                        column: x => x.InventoryItemId,
                        principalSchema: "Inventory",
                        principalTable: "InventoryItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                },
                comment: "Bảng chứa thông tin giao dịch kho (nhập/xuất/chuyển/điều chỉnh)");

            migrationBuilder.CreateTable(
                name: "PurchaseOrderLines",
                schema: "Inventory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "Primary key"),
                    PurchaseOrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK tới PurchaseOrder"),
                    InventoryItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "FK tới InventoryItem"),
                    OrderedQuantityInBase = table.Column<decimal>(type: "decimal(18,6)", nullable: false, comment: "Số lượng đặt (quy về base unit)"),
                    ReceivedQuantityInBase = table.Column<decimal>(type: "decimal(18,6)", nullable: true, comment: "Số lượng đã nhận (quy về base unit, nullable)"),
                    ItemUnitId = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "FK tới InventoryItemUnit (nullable)"),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,4)", nullable: true, comment: "Giá trên mỗi đơn vị (nullable)"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()", comment: "Ngày tạo"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người tạo (nullable)"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "Ngày chỉnh sửa lần cuối (nullable)"),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "ID người chỉnh sửa lần cuối (nullable)"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "Flag soft delete")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseOrderLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderLines_InventoryItemUnits_ItemUnitId",
                        column: x => x.ItemUnitId,
                        principalSchema: "Inventory",
                        principalTable: "InventoryItemUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderLines_InventoryItems_InventoryItemId",
                        column: x => x.InventoryItemId,
                        principalSchema: "Inventory",
                        principalTable: "InventoryItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderLines_PurchaseOrders_PurchaseOrderId",
                        column: x => x.PurchaseOrderId,
                        principalSchema: "Inventory",
                        principalTable: "PurchaseOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Bảng chứa thông tin dòng chi tiết đơn đặt hàng");

            migrationBuilder.CreateTable(
                name: "ContractWorkers",
                schema: "HumanResources",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContractAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "Tổng giá trị hợp đồng (decimal)"),
                    ContractStart = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Ngày bắt đầu hợp đồng (theo hợp đồng)"),
                    ContractEnd = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "Ngày kết thúc hợp đồng (theo hợp đồng)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractWorkers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContractWorkers_Contracts_Id",
                        column: x => x.Id,
                        principalSchema: "HumanResources",
                        principalTable: "Contracts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Bảng chứa thuộc tính cho nhân viên làm theo hợp đồng (ContractWorker)");

            migrationBuilder.CreateTable(
                name: "HourlyContracts",
                schema: "HumanResources",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HourlyRate = table.Column<decimal>(type: "decimal(18,4)", nullable: false, comment: "Mức lương theo giờ (decimal)"),
                    HoursWorkedThisPeriod = table.Column<double>(type: "float", nullable: false, comment: "Số giờ làm trong kỳ (double)")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HourlyContracts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HourlyContracts_Contracts_Id",
                        column: x => x.Id,
                        principalSchema: "HumanResources",
                        principalTable: "Contracts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Bảng chứa các thuộc tính riêng cho hợp đồng theo giờ (HourlyContract)");

            migrationBuilder.CreateTable(
                name: "PartTimeContracts",
                schema: "HumanResources",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HourlyRate = table.Column<decimal>(type: "decimal(18,4)", nullable: false, comment: "Mức lương theo giờ cho bán thời gian"),
                    AverageWeeklyHours = table.Column<double>(type: "float", nullable: false, comment: "Trung bình số giờ/tuần (double) ")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartTimeContracts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PartTimeContracts_Contracts_Id",
                        column: x => x.Id,
                        principalSchema: "HumanResources",
                        principalTable: "Contracts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Bảng chứa thuộc tính cho hợp đồng bán thời gian (PartTimeContract)");

            migrationBuilder.CreateTable(
                name: "SalariedContracts",
                schema: "HumanResources",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AnnualSalary = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "Mức lương hàng năm")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalariedContracts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SalariedContracts_Contracts_Id",
                        column: x => x.Id,
                        principalSchema: "HumanResources",
                        principalTable: "Contracts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Bảng chứa thuộc tính cho hợp đồng lương cố định (SalariedContract)");

            migrationBuilder.CreateIndex(
                name: "IX_AccessTokens_ExpiresAt",
                schema: "Security",
                table: "AccessTokens",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_AccessTokens_Jti",
                schema: "Security",
                table: "AccessTokens",
                column: "Jti",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AccessTokens_RefreshTokenId",
                schema: "Security",
                table: "AccessTokens",
                column: "RefreshTokenId");

            migrationBuilder.CreateIndex(
                name: "IX_AccessTokens_TokenHash",
                schema: "Security",
                table: "AccessTokens",
                column: "TokenHash");

            migrationBuilder.CreateIndex(
                name: "IX_AccessTokens_UserAccountId",
                schema: "Security",
                table: "AccessTokens",
                column: "UserAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_EmployeeId",
                schema: "HumanResources",
                table: "Contracts",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Email",
                schema: "HumanResources",
                table: "Employees",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_UserAccountId",
                schema: "HumanResources",
                table: "Employees",
                column: "UserAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryCountLines_InventoryCountId_InventoryItemId",
                schema: "Inventory",
                table: "InventoryCountLines",
                columns: new[] { "InventoryCountId", "InventoryItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryCountLines_InventoryItemId",
                schema: "Inventory",
                table: "InventoryCountLines",
                column: "InventoryItemId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_BaseUnitId",
                schema: "Inventory",
                table: "InventoryItems",
                column: "BaseUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_BaseUnitId1",
                schema: "Inventory",
                table: "InventoryItems",
                column: "BaseUnitId1");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_Sku",
                schema: "Inventory",
                table: "InventoryItems",
                column: "Sku");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryItemUnits_InventoryItemId",
                schema: "Inventory",
                table: "InventoryItemUnits",
                column: "InventoryItemId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTransactions_InventoryItemId_CreatedDate",
                schema: "Inventory",
                table: "InventoryTransactions",
                columns: new[] { "InventoryItemId", "CreatedDate" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryTransactions_ItemUnitId",
                schema: "Inventory",
                table: "InventoryTransactions",
                column: "ItemUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemRecipes_ItemId",
                schema: "Inventory",
                table: "ItemRecipes",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemRecipes_RecipeId",
                schema: "Inventory",
                table: "ItemRecipes",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_ModifierRecipes_ItemModifierId",
                schema: "Inventory",
                table: "ModifierRecipes",
                column: "ItemModifierId");

            migrationBuilder.CreateIndex(
                name: "IX_ModifierRecipes_RecipeId",
                schema: "Inventory",
                table: "ModifierRecipes",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentLines_BillId",
                schema: "Payments",
                table: "PaymentLines",
                column: "BillId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentLines_PaymentId",
                schema: "Payments",
                table: "PaymentLines",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentMethods_PaymentMethodName",
                schema: "Payments",
                table: "PaymentMethods",
                column: "PaymentMethodName");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_PaymentMethodId",
                schema: "Payments",
                table: "Payments",
                column: "PaymentMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderLines_InventoryItemId",
                schema: "Inventory",
                table: "PurchaseOrderLines",
                column: "InventoryItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderLines_ItemUnitId",
                schema: "Inventory",
                table: "PurchaseOrderLines",
                column: "ItemUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderLines_PurchaseOrderId_InventoryItemId",
                schema: "Inventory",
                table: "PurchaseOrderLines",
                columns: new[] { "PurchaseOrderId", "InventoryItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_PoNumber",
                schema: "Inventory",
                table: "PurchaseOrders",
                column: "PoNumber");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_SupplierId",
                schema: "Inventory",
                table: "PurchaseOrders",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeIngredients_InventoryItemId",
                schema: "Inventory",
                table: "RecipeIngredients",
                column: "InventoryItemId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeIngredients_RecipeId",
                schema: "Inventory",
                table: "RecipeIngredients",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_ExpiresAt",
                schema: "Security",
                table: "RefreshTokens",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_TokenHash",
                schema: "Security",
                table: "RefreshTokens",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserAccountId",
                schema: "Security",
                table: "RefreshTokens",
                column: "UserAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Refunds_PaymentId",
                schema: "Payments",
                table: "Refunds",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleHierarchies_ChildRoleId",
                schema: "RBAC",
                table: "RoleHierarchies",
                column: "ChildRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_PermissionId",
                schema: "RBAC",
                table: "RolePermissions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_RoleName",
                schema: "RBAC",
                table: "Roles",
                column: "RoleName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SoDRules_RoleA_RoleB",
                schema: "RBAC",
                table: "SoDRules",
                columns: new[] { "RoleAId", "RoleBId" });

            migrationBuilder.CreateIndex(
                name: "IX_SoDRules_RoleBId",
                schema: "RBAC",
                table: "SoDRules",
                column: "RoleBId");

            migrationBuilder.CreateIndex(
                name: "IX_StockAdjustments_InventoryItemId_AdjustedAt",
                schema: "Inventory",
                table: "StockAdjustments",
                columns: new[] { "InventoryItemId", "AdjustedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_SupplierCode",
                schema: "Inventory",
                table: "Suppliers",
                column: "SupplierCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserAccounts_Username",
                schema: "Security",
                table: "UserAccounts",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserPermissions_PermissionId",
                schema: "Security",
                table: "UserPermissions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                schema: "Security",
                table: "UserRoles",
                column: "RoleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccessTokens",
                schema: "Security");

            migrationBuilder.DropTable(
                name: "Cashiers",
                schema: "HumanResources");

            migrationBuilder.DropTable(
                name: "Chefs",
                schema: "HumanResources");

            migrationBuilder.DropTable(
                name: "ContractWorkers",
                schema: "HumanResources");

            migrationBuilder.DropTable(
                name: "HourlyContracts",
                schema: "HumanResources");

            migrationBuilder.DropTable(
                name: "InventoryCountLines",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "InventoryTransactions",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "ItemRecipes",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "ModifierRecipes",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "PartTimeContracts",
                schema: "HumanResources");

            migrationBuilder.DropTable(
                name: "PaymentLines",
                schema: "Payments");

            migrationBuilder.DropTable(
                name: "PurchaseOrderLines",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "RecipeIngredients",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "Refunds",
                schema: "Payments");

            migrationBuilder.DropTable(
                name: "RoleHierarchies",
                schema: "RBAC");

            migrationBuilder.DropTable(
                name: "RolePermissions",
                schema: "RBAC");

            migrationBuilder.DropTable(
                name: "SalariedContracts",
                schema: "HumanResources");

            migrationBuilder.DropTable(
                name: "Servers",
                schema: "HumanResources");

            migrationBuilder.DropTable(
                name: "SoDRules",
                schema: "RBAC");

            migrationBuilder.DropTable(
                name: "StockAdjustments",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "UserPermissions",
                schema: "Security");

            migrationBuilder.DropTable(
                name: "UserRoles",
                schema: "Security");

            migrationBuilder.DropTable(
                name: "RefreshTokens",
                schema: "Security");

            migrationBuilder.DropTable(
                name: "InventoryCounts",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "InventoryItemUnits",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "PurchaseOrders",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "Recipes",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "Payments",
                schema: "Payments");

            migrationBuilder.DropTable(
                name: "Contracts",
                schema: "HumanResources");

            migrationBuilder.DropTable(
                name: "Permissions",
                schema: "RBAC");

            migrationBuilder.DropTable(
                name: "Roles",
                schema: "RBAC");

            migrationBuilder.DropTable(
                name: "InventoryItems",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "Suppliers",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "PaymentMethods",
                schema: "Payments");

            migrationBuilder.DropTable(
                name: "Employees",
                schema: "HumanResources");

            migrationBuilder.DropTable(
                name: "Units",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "UserAccounts",
                schema: "Security");
        }
    }
}
