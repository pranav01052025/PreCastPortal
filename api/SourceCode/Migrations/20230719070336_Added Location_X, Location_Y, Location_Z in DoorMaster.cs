using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class AddedLocation_XLocation_YLocation_ZinDoorMaster : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Location_X",
                table: "DoorMasters",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Location_Y",
                table: "DoorMasters",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Location_Z",
                table: "DoorMasters",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Location_X",
                table: "DoorMasters");

            migrationBuilder.DropColumn(
                name: "Location_Y",
                table: "DoorMasters");

            migrationBuilder.DropColumn(
                name: "Location_Z",
                table: "DoorMasters");
        }
    }
}
