using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class AddedDoorGroupDataandDoorScheduleMaster : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProjectId",
                table: "DoorParameters",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DoorGroupDatas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProjectId = table.Column<string>(type: "text", nullable: true),
                    ScheduleId = table.Column<string>(type: "text", nullable: true),
                    ScheduleRevision = table.Column<string>(type: "text", nullable: true),
                    FloorId = table.Column<string>(type: "text", nullable: true),
                    DoorId = table.Column<string>(type: "text", nullable: true),
                    DoorGroupId = table.Column<string>(type: "text", nullable: true),
                    DoorComponentId = table.Column<string>(type: "text", nullable: true),
                    DoorName = table.Column<string>(type: "text", nullable: true),
                    Location_X = table.Column<string>(type: "text", nullable: true),
                    Location_Y = table.Column<string>(type: "text", nullable: true),
                    Location_Z = table.Column<string>(type: "text", nullable: true),
                    DoorType = table.Column<string>(type: "text", nullable: true),
                    DoorMaterial = table.Column<string>(type: "text", nullable: true),
                    FrameMaterial = table.Column<string>(type: "text", nullable: true),
                    DoorWidth = table.Column<string>(type: "text", nullable: true),
                    DoorHeight = table.Column<string>(type: "text", nullable: true),
                    DoorThickness = table.Column<string>(type: "text", nullable: true),
                    DoorLocation = table.Column<string>(type: "text", nullable: true),
                    AcousticRating = table.Column<string>(type: "text", nullable: true),
                    FireRating = table.Column<string>(type: "text", nullable: true),
                    AccessControl = table.Column<string>(type: "text", nullable: true),
                    Category1 = table.Column<string>(type: "text", nullable: true),
                    Category2 = table.Column<string>(type: "text", nullable: true),
                    Category3 = table.Column<string>(type: "text", nullable: true),
                    Category4 = table.Column<string>(type: "text", nullable: true),
                    Category5 = table.Column<string>(type: "text", nullable: true),
                    Category6 = table.Column<string>(type: "text", nullable: true),
                    Category7 = table.Column<string>(type: "text", nullable: true),
                    Category8 = table.Column<string>(type: "text", nullable: true),
                    Category9 = table.Column<string>(type: "text", nullable: true),
                    Category10 = table.Column<string>(type: "text", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoorGroupDatas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DoorScheduleMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ScheduleId = table.Column<string>(type: "text", nullable: true),
                    ProjectID = table.Column<string>(type: "text", nullable: true),
                    DoorScheduleName = table.Column<string>(type: "text", nullable: true),
                    ScheduleRevision = table.Column<int>(type: "integer", nullable: true),
                    RevisionDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoorScheduleMasters", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DoorGroupDatas");

            migrationBuilder.DropTable(
                name: "DoorScheduleMasters");

            migrationBuilder.DropColumn(
                name: "ProjectId",
                table: "DoorParameters");
        }
    }
}
