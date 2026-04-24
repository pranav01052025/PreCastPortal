using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class removedQuotationMasters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "QuotationMasters");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "QuotationMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ApprovalDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ApprovedBy = table.Column<string>(type: "text", nullable: true),
                    ArchitectQuotationFlag = table.Column<bool>(type: "boolean", nullable: false),
                    BaseQuotationNo = table.Column<string>(type: "text", nullable: true),
                    BccMail = table.Column<string>(type: "text", nullable: true),
                    CcMail = table.Column<string>(type: "text", nullable: true),
                    ContractorCompanyId = table.Column<string>(type: "text", nullable: true),
                    ConversionRate = table.Column<double>(type: "double precision", nullable: false),
                    CopiedQuotation = table.Column<bool>(type: "boolean", nullable: false),
                    Currency = table.Column<string>(type: "text", nullable: false),
                    CurrencyConversionRate = table.Column<double>(type: "double precision", nullable: false),
                    DeliveryTerm = table.Column<string>(type: "text", nullable: false),
                    DeliveryTime = table.Column<string>(type: "text", nullable: false),
                    EmailAddress = table.Column<string>(type: "text", nullable: false),
                    HardwareScheduleStatus = table.Column<bool>(type: "boolean", nullable: false),
                    IsSuperseded = table.Column<bool>(type: "boolean", nullable: false),
                    NewRevisionFlag = table.Column<bool>(type: "boolean", nullable: false),
                    OfferValidity = table.Column<string>(type: "text", nullable: false),
                    OptionNumber = table.Column<string>(type: "text", nullable: true),
                    PaymentTerm = table.Column<string>(type: "text", nullable: false),
                    ProjectId = table.Column<string>(type: "text", nullable: false),
                    QuotationApprovalStatus = table.Column<bool>(type: "boolean", nullable: false),
                    QuotationBy = table.Column<string>(type: "text", nullable: false),
                    QuotationDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    QuotationDoorCount = table.Column<int>(type: "integer", nullable: false),
                    QuotationId = table.Column<string>(type: "text", nullable: true),
                    QuotationNo = table.Column<string>(type: "text", nullable: false),
                    QuotationRevision = table.Column<int>(type: "integer", nullable: false),
                    QuotationType = table.Column<string>(type: "text", nullable: true),
                    QuotationValue = table.Column<double>(type: "double precision", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ReleaseDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ReleaseStatus = table.Column<string>(type: "text", nullable: true),
                    ReleasedBy = table.Column<string>(type: "text", nullable: true),
                    ScheduleRevision = table.Column<int>(type: "integer", nullable: false),
                    ShowDoorListing = table.Column<bool>(type: "boolean", nullable: false),
                    ShowEuroleverImage = table.Column<bool>(type: "boolean", nullable: false),
                    ShowNotInScopeDoorFlag = table.Column<bool>(type: "boolean", nullable: false),
                    ShowOtherScopeDoorFlag = table.Column<bool>(type: "boolean", nullable: false),
                    ShowVATFlag = table.Column<bool>(type: "boolean", nullable: false),
                    SuffixCode = table.Column<string>(type: "text", nullable: true),
                    To = table.Column<string>(type: "text", nullable: false),
                    UseEuroleverHeader = table.Column<bool>(type: "boolean", nullable: false),
                    VATIncludeStatus = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuotationMasters", x => x.Id);
                });
        }
    }
}
