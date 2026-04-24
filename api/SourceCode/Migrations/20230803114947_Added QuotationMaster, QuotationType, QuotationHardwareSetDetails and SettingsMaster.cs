using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class AddedQuotationMasterQuotationTypeQuotationHardwareSetDetailsandSettingsMaster : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProductCode",
                table: "ProductMasters",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductDescription",
                table: "ProductMasters",
                type: "text",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "HardwareSetRevision",
                table: "HardwareSetMasters",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "QuotationHardwareSetDetails",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Quotation_HardwareSetId = table.Column<string>(type: "text", nullable: false),
                    QuotationId = table.Column<string>(type: "text", nullable: false),
                    QuotationRevision = table.Column<int>(type: "integer", nullable: false),
                    ProjectId = table.Column<string>(type: "text", nullable: false),
                    HardwareSetId = table.Column<string>(type: "text", nullable: false),
                    HardwareSetRevision = table.Column<int>(type: "integer", nullable: false),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuotationHardwareSetDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QuotationMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    QuotationId = table.Column<string>(type: "text", nullable: false),
                    QuotationNo = table.Column<string>(type: "text", nullable: false),
                    QuotationRevision = table.Column<int>(type: "integer", nullable: false),
                    QuotationDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ProjectId = table.Column<string>(type: "text", nullable: false),
                    ScheduleRevision = table.Column<int>(type: "integer", nullable: false),
                    To = table.Column<string>(type: "text", nullable: false),
                    EmailAddress = table.Column<string>(type: "text", nullable: false),
                    DeliveryTime = table.Column<string>(type: "text", nullable: false),
                    DeliveryTerm = table.Column<string>(type: "text", nullable: false),
                    PaymentTerm = table.Column<string>(type: "text", nullable: false),
                    OfferValidity = table.Column<string>(type: "text", nullable: false),
                    QuotationBy = table.Column<string>(type: "text", nullable: false),
                    UseEuroleverHeader = table.Column<bool>(type: "boolean", nullable: false),
                    ShowEuroleverImage = table.Column<bool>(type: "boolean", nullable: false),
                    HardwareScheduleStatus = table.Column<bool>(type: "boolean", nullable: false),
                    VATIncludeStatus = table.Column<bool>(type: "boolean", nullable: false),
                    CurrencyConversionRate = table.Column<double>(type: "double precision", nullable: false),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuotationMasters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QuotationTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Role = table.Column<string>(type: "text", nullable: false),
                    Type = table.Column<string>(type: "text", nullable: false),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuotationTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SettingsMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Quotation_Thankyou_Note = table.Column<string>(type: "text", nullable: false),
                    Quotation_Cancel_Instructions = table.Column<string>(type: "text", nullable: false),
                    EuroLever_Image_Path = table.Column<string>(type: "text", nullable: false),
                    SilverShore_Logo_Path = table.Column<string>(type: "text", nullable: false),
                    Not_Approved_WaterMarkText = table.Column<string>(type: "text", nullable: false),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SettingsMasters", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "QuotationHardwareSetDetails");

            migrationBuilder.DropTable(
                name: "QuotationMasters");

            migrationBuilder.DropTable(
                name: "QuotationTypes");

            migrationBuilder.DropTable(
                name: "SettingsMasters");

            migrationBuilder.DropColumn(
                name: "ProductCode",
                table: "ProductMasters");

            migrationBuilder.DropColumn(
                name: "ProductDescription",
                table: "ProductMasters");

            migrationBuilder.AlterColumn<int>(
                name: "HardwareSetRevision",
                table: "HardwareSetMasters",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");
        }
    }
}
