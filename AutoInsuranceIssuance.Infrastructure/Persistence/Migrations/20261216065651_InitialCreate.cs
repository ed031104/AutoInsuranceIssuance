using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AutoInsuranceIssuance.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.CreateTable(
                name: "Coverages",
                schema: "dbo",
                columns: table => new
                {
                    CoverageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CoverageName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CoverageDescription = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CoverageAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Coverages", x => x.CoverageId);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                schema: "dbo",
                columns: table => new
                {
                    CustomerId = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CustomerIdentification = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CustomerEmail = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Vehicles",
                schema: "dbo",
                columns: table => new
                {
                    VehicleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VehicleName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    VehicleModel = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    VehicleYear = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    VehicleCommercialValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicles", x => x.VehicleId);
                });

            migrationBuilder.CreateTable(
                name: "Policies",
                schema: "dbo",
                columns: table => new
                {
                    PolicyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PolicyNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PolicyDateOfIssue = table.Column<DateTime>(type: "datetime", nullable: false),
                    PolicySumInsured = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PolicyTotalPremium = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CustomerId = table.Column<string>(type: "nvarchar(30)", nullable: false),
                    VehicleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Policies", x => x.PolicyId);
                    table.ForeignKey(
                        name: "FK_Policies_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalSchema: "dbo",
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Policies_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalSchema: "dbo",
                        principalTable: "Vehicles",
                        principalColumn: "VehicleId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PolicyCoverages",
                schema: "dbo",
                columns: table => new
                {
                    CoveragesId = table.Column<int>(type: "int", nullable: false),
                    PoliciesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PolicyCoverages", x => new { x.CoveragesId, x.PoliciesId });
                    table.ForeignKey(
                        name: "FK_PolicyCoverages_Coverages_CoveragesId",
                        column: x => x.CoveragesId,
                        principalSchema: "dbo",
                        principalTable: "Coverages",
                        principalColumn: "CoverageId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PolicyCoverages_Policies_PoliciesId",
                        column: x => x.PoliciesId,
                        principalSchema: "dbo",
                        principalTable: "Policies",
                        principalColumn: "PolicyId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "Coverages",
                columns: new[] { "CoverageId", "CoverageAmount", "CoverageDescription", "CoverageName" },
                values: new object[,]
                {
                    { -3, 7000m, "Cubre los daños a tu vehículo por eventos no relacionados con colisiones.", "Integral" },
                    { -2, 5000m, "Cubre los daños a tu vehículo en caso de colisión.", "Colisión" },
                    { -1, 10000m, "Cubre los daños causados a terceros.", "Responsabilidad civil" }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "Customers",
                columns: new[] { "CustomerId", "CustomerEmail", "CustomerIdentification", "CustomerName" },
                values: new object[] { "1", "john.doe@example.com", "123456789", "John Doe" });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "Vehicles",
                columns: new[] { "VehicleId", "VehicleCommercialValue", "VehicleModel", "VehicleName", "VehicleYear" },
                values: new object[,]
                {
                    { -3, 35000m, "GT", "Ford Mustang", "2021" },
                    { -2, 22000m, "EX", "Honda Accord", "2019" },
                    { -1, 25000m, "LE", "Toyota Camry", "2020" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Policies_CustomerId",
                schema: "dbo",
                table: "Policies",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Policies_VehicleId",
                schema: "dbo",
                table: "Policies",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_PolicyCoverages_PoliciesId",
                schema: "dbo",
                table: "PolicyCoverages",
                column: "PoliciesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PolicyCoverages",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Coverages",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Policies",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Customers",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Vehicles",
                schema: "dbo");
        }
    }
}
