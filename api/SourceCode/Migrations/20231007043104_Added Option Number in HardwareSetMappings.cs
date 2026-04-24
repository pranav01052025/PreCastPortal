using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class AddedOptionNumberinHardwareSetMappings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OptionNumber",
                table: "QuotationMasters",
                type: "text",
                nullable: true,
                defaultValue: "0");

            migrationBuilder.AddColumn<string>(
                name: "OptionNumber",
                table: "HardwareSetMappings",
                type: "text",
                nullable: true,
                defaultValue: "0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OptionNumber",
                table: "QuotationMasters");

            migrationBuilder.DropColumn(
                name: "OptionNumber",
                table: "HardwareSetMappings");
        }
    }
}
