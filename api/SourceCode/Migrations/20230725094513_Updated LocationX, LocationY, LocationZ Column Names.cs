using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedLocationXLocationYLocationZColumnNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Loc_Z",
                table: "DoorMasters",
                newName: "Location_Z");

            migrationBuilder.RenameColumn(
                name: "Loc_Y",
                table: "DoorMasters",
                newName: "Location_Y");

            migrationBuilder.RenameColumn(
                name: "Loc_X",
                table: "DoorMasters",
                newName: "Location_X");

            migrationBuilder.RenameColumn(
                name: "Loc_Z",
                table: "DoorGroupDatas",
                newName: "Location_Z");

            migrationBuilder.RenameColumn(
                name: "Loc_Y",
                table: "DoorGroupDatas",
                newName: "Location_Y");

            migrationBuilder.RenameColumn(
                name: "Loc_X",
                table: "DoorGroupDatas",
                newName: "Location_X");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Location_Z",
                table: "DoorMasters",
                newName: "Loc_Z");

            migrationBuilder.RenameColumn(
                name: "Location_Y",
                table: "DoorMasters",
                newName: "Loc_Y");

            migrationBuilder.RenameColumn(
                name: "Location_X",
                table: "DoorMasters",
                newName: "Loc_X");

            migrationBuilder.RenameColumn(
                name: "Location_Z",
                table: "DoorGroupDatas",
                newName: "Loc_Z");

            migrationBuilder.RenameColumn(
                name: "Location_Y",
                table: "DoorGroupDatas",
                newName: "Loc_Y");

            migrationBuilder.RenameColumn(
                name: "Location_X",
                table: "DoorGroupDatas",
                newName: "Loc_X");
        }
    }
}
