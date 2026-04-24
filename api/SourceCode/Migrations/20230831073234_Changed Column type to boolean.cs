using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class ChangedColumntypetoboolean : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Answer",
                table: "ProjectQuestionMasters");

            migrationBuilder.AddColumn<bool>(
                name: "SavedAnswer",
                table: "ProjectQuestionMasters",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SavedAnswer",
                table: "ProjectQuestionMasters");

            migrationBuilder.AddColumn<string>(
                name: "Answer",
                table: "ProjectQuestionMasters",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
