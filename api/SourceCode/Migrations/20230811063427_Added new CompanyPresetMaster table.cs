using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class AddednewCompanyPresetMastertable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Company",
                table: "CategoryMappings");

            migrationBuilder.RenameColumn(
                name: "PresetName",
                table: "CategoryMappings",
                newName: "CompanyId");

            migrationBuilder.AlterColumn<string>(
                name: "GeographicalLocation",
                table: "Projects",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<string>(
                name: "CompanyId",
                table: "Projects",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CompanyPresetMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<string>(type: "text", nullable: false),
                    PresetName = table.Column<string>(type: "text", nullable: false),
                    Category = table.Column<string>(type: "text", nullable: true),
                    CategoryName = table.Column<string>(type: "text", nullable: true),
                    MappingParameter = table.Column<string>(type: "text", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyPresetMasters", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CompanyPresetMasters");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Projects");

            migrationBuilder.RenameColumn(
                name: "CompanyId",
                table: "CategoryMappings",
                newName: "PresetName");

            migrationBuilder.AlterColumn<string>(
                name: "GeographicalLocation",
                table: "Projects",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Company",
                table: "CategoryMappings",
                type: "text",
                nullable: true);
        }
    }
}
