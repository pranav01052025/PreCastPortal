using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class RemovedNullabletypeofHardwareSetRevisioncolumninHardwareSetMapping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HardwareRevision",
                table: "HardwareSetMappings");

            migrationBuilder.AddColumn<int>(
                name: "HardwareSetRevision",
                table: "HardwareSetMappings",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HardwareSetRevision",
                table: "HardwareSetMappings");

            migrationBuilder.AddColumn<int>(
                name: "HardwareRevision",
                table: "HardwareSetMappings",
                type: "integer",
                nullable: true);
        }
    }
}
