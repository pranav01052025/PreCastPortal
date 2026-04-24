using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class RemovedFloorIdandAddedHardwareRevisionandScheduleRevisoninHardwareSetMapping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FloorToDoorMappings");

            migrationBuilder.DropColumn(
                name: "FloorId",
                table: "HardwareSetMappings");

            migrationBuilder.DropColumn(
                name: "HardwareSetRevision",
                table: "HardwareSetMappings");

            migrationBuilder.DropColumn(
                name: "ProjectRevision",
                table: "HardwareSetMappings");

            migrationBuilder.AddColumn<int>(
                name: "HardwareRevision",
                table: "HardwareSetMappings",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ScheduleRevision",
                table: "HardwareSetMappings",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HardwareRevision",
                table: "HardwareSetMappings");

            migrationBuilder.DropColumn(
                name: "ScheduleRevision",
                table: "HardwareSetMappings");

            migrationBuilder.AddColumn<string>(
                name: "FloorId",
                table: "HardwareSetMappings",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HardwareSetRevision",
                table: "HardwareSetMappings",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProjectRevision",
                table: "HardwareSetMappings",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "FloorToDoorMappings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DoorGroupId = table.Column<string>(type: "text", nullable: true),
                    DoorId = table.Column<string>(type: "text", nullable: true),
                    FloorId = table.Column<string>(type: "text", nullable: true),
                    ProjectId = table.Column<string>(type: "text", nullable: false),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Revision = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FloorToDoorMappings", x => x.Id);
                });
        }
    }
}
