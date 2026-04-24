using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedDoorScheduleRevisioncolumntypeinDoorGroupdata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ScheduleRevision",
                table: "DoorGroupDatas",
                newName: "DoorScheduleRevision");

            migrationBuilder.AlterColumn<int>(
                name: "ScheduleRevision",
                table: "DoorScheduleMasters",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DoorScheduleRevision",
                table: "DoorGroupDatas",
                newName: "ScheduleRevision");

            migrationBuilder.AlterColumn<int>(
                name: "ScheduleRevision",
                table: "DoorScheduleMasters",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");
        }
    }
}
