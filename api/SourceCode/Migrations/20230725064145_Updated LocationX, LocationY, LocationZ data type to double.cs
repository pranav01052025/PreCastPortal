using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedLocationXLocationYLocationZdatatypetodouble : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropColumn(
                name: "Location_X",
                table: "DoorGroupDatas");

            migrationBuilder.DropColumn(
                name: "Location_Y",
                table: "DoorGroupDatas");

            migrationBuilder.DropColumn(
                name: "Location_Z",
                table: "DoorGroupDatas");

            migrationBuilder.AddColumn<double>(
                name: "Loc_X",
                table: "DoorMasters",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Loc_Y",
                table: "DoorMasters",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Loc_Z",
                table: "DoorMasters",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Loc_X",
                table: "DoorGroupDatas",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Loc_Y",
                table: "DoorGroupDatas",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Loc_Z",
                table: "DoorGroupDatas",
                type: "double precision",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Loc_X",
                table: "DoorMasters");

            migrationBuilder.DropColumn(
                name: "Loc_Y",
                table: "DoorMasters");

            migrationBuilder.DropColumn(
                name: "Loc_Z",
                table: "DoorMasters");

            migrationBuilder.DropColumn(
                name: "Loc_X",
                table: "DoorGroupDatas");

            migrationBuilder.DropColumn(
                name: "Loc_Y",
                table: "DoorGroupDatas");

            migrationBuilder.DropColumn(
                name: "Loc_Z",
                table: "DoorGroupDatas");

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

            migrationBuilder.AddColumn<string>(
                name: "Location_X",
                table: "DoorGroupDatas",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Location_Y",
                table: "DoorGroupDatas",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Location_Z",
                table: "DoorGroupDatas",
                type: "text",
                nullable: true);
        }
    }
}
