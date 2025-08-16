using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantManagement.ConsoleApp.Migrations
{
    /// <inheritdoc />
    public partial class EmployeeTPT : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BasicSalary",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "CommissionRate",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "EmployeeType",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "GrossSales",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "Wage",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "WorkingHour",
                table: "Employees");

            migrationBuilder.CreateTable(
                name: "HourlyEmployees",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Wage = table.Column<double>(type: "float", nullable: false),
                    WorkingHour = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HourlyEmployees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HourlyEmployees_Employees_Id",
                        column: x => x.Id,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SalariedEmployees",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CommissionRate = table.Column<double>(type: "float", nullable: false),
                    GrossSales = table.Column<double>(type: "float", nullable: false),
                    BasicSalary = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalariedEmployees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SalariedEmployees_Employees_Id",
                        column: x => x.Id,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HourlyEmployees");

            migrationBuilder.DropTable(
                name: "SalariedEmployees");

            migrationBuilder.AddColumn<double>(
                name: "BasicSalary",
                table: "Employees",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "CommissionRate",
                table: "Employees",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmployeeType",
                table: "Employees",
                type: "nvarchar(8)",
                maxLength: 8,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "GrossSales",
                table: "Employees",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Wage",
                table: "Employees",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "WorkingHour",
                table: "Employees",
                type: "float",
                nullable: true);
        }
    }
}
