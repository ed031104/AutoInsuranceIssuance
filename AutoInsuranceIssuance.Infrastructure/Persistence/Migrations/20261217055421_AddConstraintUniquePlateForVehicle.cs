using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AutoInsuranceIssuance.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddConstraintUniquePlateForVehicle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_VehiclePlate",
                schema: "dbo",
                table: "Vehicles",
                column: "VehiclePlate",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Vehicles_VehiclePlate",
                schema: "dbo",
                table: "Vehicles");
        }
    }
}
