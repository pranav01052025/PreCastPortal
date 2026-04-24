using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class AddedCategoryNameinDoorParametersCategoryMapping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CategoryName",
                table: "DoorCategories",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CategoryName",
                table: "CategoryMappings",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CategoryName",
                table: "DoorCategories");

            migrationBuilder.DropColumn(
                name: "CategoryName",
                table: "CategoryMappings");
        }
    }
}
