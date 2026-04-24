using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class AddedFromRoomandToRoominDoorMasterandDoorGroupDatas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FromRoom",
                table: "DoorMasters",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ToRoom",
                table: "DoorMasters",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FromRoom",
                table: "DoorGroupDatas",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ToRoom",
                table: "DoorGroupDatas",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FromRoom",
                table: "DoorMasters");

            migrationBuilder.DropColumn(
                name: "ToRoom",
                table: "DoorMasters");

            migrationBuilder.DropColumn(
                name: "FromRoom",
                table: "DoorGroupDatas");

            migrationBuilder.DropColumn(
                name: "ToRoom",
                table: "DoorGroupDatas");
        }
    }
}
