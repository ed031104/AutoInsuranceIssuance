using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AutoInsuranceIssuance.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddVehicleBrandAndFixCustomerId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: "1");

            migrationBuilder.AddColumn<string>(
                name: "VehicleBrand",
                schema: "dbo",
                table: "Vehicles",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                defaultValue: "");

            migrationBuilder.DropForeignKey(
                name: "FK_Policies_Customers_CustomerId",
                schema: "dbo",
                table: "Policies");

            migrationBuilder.DropIndex(
                name: "IX_Policies_CustomerId",
                schema: "dbo",
                table: "Policies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Customers",
                schema: "dbo",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "CustomerId",
                schema: "dbo",
                table: "Policies");

            migrationBuilder.DropColumn(
                name: "CustomerId",
                schema: "dbo",
                table: "Customers");

            migrationBuilder.AddColumn<int>(
                name: "CustomerId",
                schema: "dbo",
                table: "Policies",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CustomerId",
                schema: "dbo",
                table: "Customers",
                type: "int",
                nullable: false)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Customers",
                schema: "dbo",
                table: "Customers",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Policies_CustomerId",
                schema: "dbo",
                table: "Policies",
                column: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Policies_Customers_CustomerId",
                schema: "dbo",
                table: "Policies",
                column: "CustomerId",
                principalSchema: "dbo",
                principalTable: "Customers",
                principalColumn: "CustomerId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "Customers",
                columns: new[] { "CustomerId", "CustomerEmail", "CustomerIdentification", "CustomerIsActive", "CustomerName" },
                values: new object[] { 1, "john.doe@example.com", "123456789", true, "John Doe" });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: -3,
                columns: new[] { "VehicleBrand", "VehicleModel" },
                values: new object[] { "Ford", "Mustang" });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: -2,
                columns: new[] { "VehicleBrand", "VehicleModel" },
                values: new object[] { "Honda", "Accord" });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: -1,
                columns: new[] { "VehicleBrand", "VehicleModel" },
                values: new object[] { "Toyota", "Camry" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1);

            migrationBuilder.DropColumn(
                name: "VehicleBrand",
                schema: "dbo",
                table: "Vehicles");

            migrationBuilder.AlterColumn<string>(
                name: "CustomerId",
                schema: "dbo",
                table: "Policies",
                type: "nvarchar(30)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "CustomerId",
                schema: "dbo",
                table: "Customers",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "Customers",
                columns: new[] { "CustomerId", "CustomerEmail", "CustomerIdentification", "CustomerIsActive", "CustomerName" },
                values: new object[] { "1", "john.doe@example.com", "123456789", true, "John Doe" });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: -3,
                column: "VehicleModel",
                value: "Ford Mustang");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: -2,
                column: "VehicleModel",
                value: "Honda Accord");

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "Vehicles",
                keyColumn: "VehicleId",
                keyValue: -1,
                column: "VehicleModel",
                value: "Toyota Camry");
        }
    }
}
