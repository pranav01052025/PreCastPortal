using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryandSubCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AssetCategories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<string>(type: "text", nullable: true),
                    AssetCategoryId = table.Column<string>(type: "text", nullable: false),
                    AssetCategoryName = table.Column<string>(type: "text", nullable: false),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AssetSubCategories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<string>(type: "text", nullable: true),
                    AssetSubCategoryId = table.Column<string>(type: "text", nullable: false),
                    AssetCategoryId = table.Column<string>(type: "text", nullable: false),
                    AssetSubCategoryName = table.Column<string>(type: "text", nullable: false),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: false),
                    MaintainanceInterval = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetSubCategories", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssetCategories");

            migrationBuilder.DropTable(
                name: "AssetSubCategories");
        }
    }
}
