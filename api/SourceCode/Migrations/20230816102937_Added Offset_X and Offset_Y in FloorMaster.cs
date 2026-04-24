using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class AddedOffset_XandOffset_YinFloorMaster : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Offset_X",
                table: "FloorMasters",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Offset_Y",
                table: "FloorMasters",
                type: "double precision",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Offset_X",
                table: "FloorMasters");

            migrationBuilder.DropColumn(
                name: "Offset_Y",
                table: "FloorMasters");
        }
    }
}
