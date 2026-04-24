using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class AddedCompanyandPresetNameinCategoryMapping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Company",
                table: "CategoryMappings",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PresetName",
                table: "CategoryMappings",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Company",
                table: "CategoryMappings");

            migrationBuilder.DropColumn(
                name: "PresetName",
                table: "CategoryMappings");
        }
    }
}
