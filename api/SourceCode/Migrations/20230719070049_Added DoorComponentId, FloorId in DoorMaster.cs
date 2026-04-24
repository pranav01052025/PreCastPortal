using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class AddedDoorComponentIdFloorIdinDoorMaster : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DoorComponentId",
                table: "DoorMasters",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FloorId",
                table: "DoorMasters",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DoorComponentId",
                table: "DoorMasters");

            migrationBuilder.DropColumn(
                name: "FloorId",
                table: "DoorMasters");
        }
    }
}
