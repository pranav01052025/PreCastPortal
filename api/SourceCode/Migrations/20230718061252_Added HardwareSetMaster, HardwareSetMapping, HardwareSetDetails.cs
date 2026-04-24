using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class AddedHardwareSetMasterHardwareSetMappingHardwareSetDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HardwareSetDetails",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    HardwareSetDetailsId = table.Column<string>(type: "text", nullable: false),
                    HardwareSetId = table.Column<string>(type: "text", nullable: true),
                    ProductId = table.Column<string>(type: "text", nullable: true),
                    Quanity = table.Column<string>(type: "text", nullable: true),
                    Price = table.Column<string>(type: "text", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HardwareSetDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HardwareSetMappings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProjectId = table.Column<string>(type: "text", nullable: false),
                    ProjectRevision = table.Column<string>(type: "text", nullable: true),
                    HardwareSetId = table.Column<string>(type: "text", nullable: true),
                    HardwareSetRevision = table.Column<string>(type: "text", nullable: true),
                    FloorId = table.Column<string>(type: "text", nullable: true),
                    DoorGroupId = table.Column<string>(type: "text", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HardwareSetMappings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HardwareSetMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    HardwareSetId = table.Column<string>(type: "text", nullable: false),
                    HardwareSetName = table.Column<string>(type: "text", nullable: true),
                    HardwareSetRevision = table.Column<int>(type: "integer", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HardwareSetMasters", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HardwareSetDetails");

            migrationBuilder.DropTable(
                name: "HardwareSetMappings");

            migrationBuilder.DropTable(
                name: "HardwareSetMasters");
        }
    }
}
