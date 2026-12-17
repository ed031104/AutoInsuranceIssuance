using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AutoInsuranceIssuance.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddStatusAllEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "VehicleName",
                schema: "dbo",
                table: "Vehicles",
                newName: "VehiclePlate");

            migrationBuilder.CreateSequence<int>(
                name: "PolicyNumberSequence",
                schema: "dbo");

            migrationBuilder.AddColumn<bool>(
                name: "VehicleIsActive",
                schema: "dbo",
                table: "Vehicles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "PolicyNumber",
                schema: "dbo",
                table: "Policies",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<bool>(
                name: "PolicyIsActive",
                schema: "dbo",
                table: "Policies",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CustomerIsActive",
                schema: "dbo",
                table: "Customers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CoverageIsActive",
                schema: "dbo",
                table: "Coverages",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "Coverages",
                keyColumn: "CoverageId",
                keyValue: -3,
                column: "CoverageIsActive",
                value: true);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "Coverages",
                keyColumn: "CoverageId",
                keyValue: -2,
                column: "CoverageIsActive",
                value: true);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "Coverages",
                keyColumn: "CoverageId",
                keyValue: -1,
                column: "CoverageIsActive",
                value: true);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: "1",
                column: "CustomerIsActive",
                value: true);

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: -3,
                columns: new[] { "VehicleIsActive", "VehicleModel", "VehiclePlate" },
                values: new object[] { true, "Ford Mustang", "ABC-1234" });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: -2,
                columns: new[] { "VehicleIsActive", "VehicleModel", "VehiclePlate" },
                values: new object[] { true, "Honda Accord", "ABC-5678" });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: -1,
                columns: new[] { "VehicleIsActive", "VehicleModel", "VehiclePlate" },
                values: new object[] { true, "Toyota Camry", "0012-120M" });

            migrationBuilder.CreateIndex(
                name: "IX_Policies_PolicyNumber",
                schema: "dbo",
                table: "Policies",
                column: "PolicyNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Policies_PolicyNumber",
                schema: "dbo",
                table: "Policies");

            migrationBuilder.DropColumn(
                name: "VehicleIsActive",
                schema: "dbo",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "PolicyIsActive",
                schema: "dbo",
                table: "Policies");

            migrationBuilder.DropColumn(
                name: "CustomerIsActive",
                schema: "dbo",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "CoverageIsActive",
                schema: "dbo",
                table: "Coverages");

            migrationBuilder.DropSequence(
                name: "PolicyNumberSequence",
                schema: "dbo");

            migrationBuilder.RenameColumn(
                name: "VehiclePlate",
                schema: "dbo",
                table: "Vehicles",
                newName: "VehicleName");

            migrationBuilder.AlterColumn<string>(
                name: "PolicyNumber",
                schema: "dbo",
                table: "Policies",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: -3,
                columns: new[] { "VehicleModel", "VehicleName" },
                values: new object[] { "GT", "Ford Mustang" });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: -2,
                columns: new[] { "VehicleModel", "VehicleName" },
                values: new object[] { "EX", "Honda Accord" });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: -1,
                columns: new[] { "VehicleModel", "VehicleName" },
                values: new object[] { "LE", "Toyota Camry" });
        }
    }
}
