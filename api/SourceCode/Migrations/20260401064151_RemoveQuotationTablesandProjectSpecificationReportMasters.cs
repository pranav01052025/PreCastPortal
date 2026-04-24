using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class RemoveQuotationTablesandProjectSpecificationReportMasters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProjectSpecificationReportMasters");

            migrationBuilder.DropTable(
                name: "QuotationDoors");

            migrationBuilder.DropTable(
                name: "QuotationDownloads");

            migrationBuilder.DropTable(
                name: "QuotationHardwareSetDetails");

            migrationBuilder.DropTable(
                name: "QuotationHardwareSetProductDetails");

            migrationBuilder.DropTable(
                name: "QuotationReleased");

            migrationBuilder.DropTable(
                name: "QuotationTypes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProjectSpecificationReportMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EuroleverCollectionModel = table.Column<string>(type: "text", nullable: true),
                    EuroleverHandle = table.Column<string>(type: "text", nullable: true),
                    MaterialFinishTo = table.Column<string>(type: "text", nullable: true),
                    ProjectId = table.Column<string>(type: "text", nullable: false),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ReportRevision = table.Column<int>(type: "integer", nullable: false),
                    ScheduleRevision = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectSpecificationReportMasters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QuotationDoors",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DoorId = table.Column<string>(type: "text", nullable: true),
                    HardwareSetId = table.Column<string>(type: "text", nullable: true),
                    ProjectId = table.Column<string>(type: "text", nullable: true),
                    QuotationId = table.Column<string>(type: "text", nullable: false),
                    QuotationRevision = table.Column<int>(type: "integer", nullable: false),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ScheduleRevision = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuotationDoors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QuotationDownloads",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DownloadedBy = table.Column<string>(type: "text", nullable: false),
                    DownloadedDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ProjectId = table.Column<string>(type: "text", nullable: false),
                    QuotationId = table.Column<string>(type: "text", nullable: false),
                    QuotationNo = table.Column<string>(type: "text", nullable: false),
                    QuotationRevision = table.Column<int>(type: "integer", nullable: false),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ScheduleRevision = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuotationDownloads", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QuotationHardwareSetDetails",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Color = table.Column<string>(type: "text", nullable: true),
                    HardwareSetId = table.Column<string>(type: "text", nullable: false),
                    HardwareSetName = table.Column<string>(type: "text", nullable: true),
                    HardwareSetRevision = table.Column<int>(type: "integer", nullable: false),
                    ProjectId = table.Column<string>(type: "text", nullable: true),
                    QuotationId = table.Column<string>(type: "text", nullable: false),
                    QuotationRevision = table.Column<int>(type: "integer", nullable: false),
                    Quotation_HardwareSetId = table.Column<string>(type: "text", nullable: false),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Remarks = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuotationHardwareSetDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QuotationHardwareSetProductDetails",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CategorySequence = table.Column<int>(type: "integer", nullable: true),
                    HardwareSetId = table.Column<string>(type: "text", nullable: true),
                    HardwareSetRevision = table.Column<int>(type: "integer", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: true),
                    PriceInAED = table.Column<string>(type: "text", nullable: true),
                    ProductComment = table.Column<string>(type: "text", nullable: true),
                    ProductId = table.Column<string>(type: "text", nullable: true),
                    Quantity = table.Column<string>(type: "text", nullable: true),
                    QuotationId = table.Column<string>(type: "text", nullable: false),
                    QuotationRevision = table.Column<int>(type: "integer", nullable: false),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuotationHardwareSetProductDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QuotationReleased",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Company = table.Column<string>(type: "text", nullable: false),
                    EmailStatus = table.Column<string>(type: "text", nullable: false),
                    EmailStatusFlag = table.Column<bool>(type: "boolean", nullable: false),
                    ProjectId = table.Column<string>(type: "text", nullable: false),
                    QuotationBy = table.Column<string>(type: "text", nullable: false),
                    QuotationDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    QuotationNo = table.Column<string>(type: "text", nullable: false),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ReleasedStatus = table.Column<string>(type: "text", nullable: false),
                    RevisionNo = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuotationReleased", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QuotationTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Role = table.Column<string>(type: "text", nullable: false),
                    Type = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuotationTypes", x => x.Id);
                });
        }
    }
}
