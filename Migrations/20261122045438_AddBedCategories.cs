using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MediConnect.Migrations
{
    /// <inheritdoc />
    public partial class AddBedCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmergencyAvailableBeds",
                table: "Hospitals",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "EmergencyTotalBeds",
                table: "Hospitals",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "GeneralAvailableBeds",
                table: "Hospitals",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "GeneralTotalBeds",
                table: "Hospitals",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ICUAvailableBeds",
                table: "Hospitals",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ICUTotalBeds",
                table: "Hospitals",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmergencyAvailableBeds",
                table: "Hospitals");

            migrationBuilder.DropColumn(
                name: "EmergencyTotalBeds",
                table: "Hospitals");

            migrationBuilder.DropColumn(
                name: "GeneralAvailableBeds",
                table: "Hospitals");

            migrationBuilder.DropColumn(
                name: "GeneralTotalBeds",
                table: "Hospitals");

            migrationBuilder.DropColumn(
                name: "ICUAvailableBeds",
                table: "Hospitals");

            migrationBuilder.DropColumn(
                name: "ICUTotalBeds",
                table: "Hospitals");
        }
    }
}
