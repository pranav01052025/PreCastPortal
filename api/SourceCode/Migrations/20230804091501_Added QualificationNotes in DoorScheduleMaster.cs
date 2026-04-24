using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class AddedQualificationNotesinDoorScheduleMaster : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "QualificationNotes",
                table: "DoorScheduleMasters",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QualificationNotes",
                table: "DoorScheduleMasters");
        }
    }
}
