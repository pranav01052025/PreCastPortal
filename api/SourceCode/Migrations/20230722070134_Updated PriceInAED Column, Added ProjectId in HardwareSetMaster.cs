using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedPriceInAEDColumnAddedProjectIdinHardwareSetMaster : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Price",
                table: "HardwareSetDetails",
                newName: "PriceInAED");

            migrationBuilder.AddColumn<string>(
                name: "ProjectId",
                table: "HardwareSetMasters",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<byte[]>(
                name: "FloorPlanImage",
                table: "FloorMasters",
                type: "bytea",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProjectId",
                table: "HardwareSetMasters");

            migrationBuilder.DropColumn(
                name: "FloorPlanImage",
                table: "FloorMasters");

            migrationBuilder.RenameColumn(
                name: "PriceInAED",
                table: "HardwareSetDetails",
                newName: "Price");
        }
    }
}
