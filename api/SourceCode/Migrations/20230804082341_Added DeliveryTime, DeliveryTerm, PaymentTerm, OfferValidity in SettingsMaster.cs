using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class AddedDeliveryTimeDeliveryTermPaymentTermOfferValidityinSettingsMaster : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Quotation_DeliveryTerm",
                table: "SettingsMasters",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Quotation_DeliveryTime",
                table: "SettingsMasters",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Quotation_OfferValidity",
                table: "SettingsMasters",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Quotation_PaymentTerm",
                table: "SettingsMasters",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Quotation_DeliveryTerm",
                table: "SettingsMasters");

            migrationBuilder.DropColumn(
                name: "Quotation_DeliveryTime",
                table: "SettingsMasters");

            migrationBuilder.DropColumn(
                name: "Quotation_OfferValidity",
                table: "SettingsMasters");

            migrationBuilder.DropColumn(
                name: "Quotation_PaymentTerm",
                table: "SettingsMasters");
        }
    }
}
