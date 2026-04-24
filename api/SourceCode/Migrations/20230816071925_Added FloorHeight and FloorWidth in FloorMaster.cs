using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class AddedFloorHeightandFloorWidthinFloorMaster : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "FloorHeight",
                table: "FloorMasters",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "FloorWidth",
                table: "FloorMasters",
                type: "double precision",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FloorHeight",
                table: "FloorMasters");

            migrationBuilder.DropColumn(
                name: "FloorWidth",
                table: "FloorMasters");
        }
    }
}
