using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class removedIsoQuotationMastersProductFinishMastertable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IsoQuotationMasters");

            migrationBuilder.DropTable(
                name: "ProductFinishMaster");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IsoQuotationMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DraftNumber = table.Column<int>(type: "integer", nullable: false),
                    EXT_Number = table.Column<int>(type: "integer", nullable: false),
                    INT_Number = table.Column<int>(type: "integer", nullable: false),
                    ProjectId = table.Column<string>(type: "text", nullable: false),
                    QuotationBy = table.Column<string>(type: "text", nullable: false),
                    QuotationId = table.Column<string>(type: "text", nullable: false),
                    QuotationNo = table.Column<string>(type: "text", nullable: false),
                    QuotationRevision = table.Column<int>(type: "integer", nullable: false),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ReviewedBy = table.Column<string>(type: "text", nullable: true),
                    ScheduleRevision = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IsoQuotationMasters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductFinishMaster",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductFinishCode = table.Column<string>(type: "text", nullable: false),
                    ProductFinishName = table.Column<string>(type: "text", nullable: false),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductFinishMaster", x => x.Id);
                });
        }
    }
}
