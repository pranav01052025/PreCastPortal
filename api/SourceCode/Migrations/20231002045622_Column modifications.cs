using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class Columnmodifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LoginDate",
                table: "RevitLoginMasters");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "RevitLoginMasters");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "RevitLoginMasters",
                newName: "FilePath");

            migrationBuilder.RenameColumn(
                name: "IPAddress",
                table: "RevitLoginMasters",
                newName: "Name");

            migrationBuilder.AddColumn<bool>(
                name: "LogStatus",
                table: "Projects",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Color",
                table: "HardwareSetMasters",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CommentFlag",
                table: "HardwareSetMasters",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ReviewComments",
                table: "HardwareSetMasters",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SubmitFlag",
                table: "HardwareSetMasters",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ProductComment",
                table: "HardwareSetDetails",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Scale",
                table: "FloorMasters",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ScheduleId",
                table: "FloorMasters",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ScheduleRevision",
                table: "FloorMasters",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HardwareSetId",
                table: "DoorGroupMasters",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HardwareSetName",
                table: "DoorGroupMasters",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ScheduleId",
                table: "DoorGroupMasters",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ScheduleRevision",
                table: "DoorGroupMasters",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Comment",
                table: "DoorGroupDatas",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CommentFlag",
                table: "DoorGroupDatas",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<double>(
                name: "ConversionRate",
                table: "Currencies",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "FilePath",
                table: "BuildingTypes",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LogStatus",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "Color",
                table: "HardwareSetMasters");

            migrationBuilder.DropColumn(
                name: "CommentFlag",
                table: "HardwareSetMasters");

            migrationBuilder.DropColumn(
                name: "ReviewComments",
                table: "HardwareSetMasters");

            migrationBuilder.DropColumn(
                name: "SubmitFlag",
                table: "HardwareSetMasters");

            migrationBuilder.DropColumn(
                name: "ProductComment",
                table: "HardwareSetDetails");

            migrationBuilder.DropColumn(
                name: "Scale",
                table: "FloorMasters");

            migrationBuilder.DropColumn(
                name: "ScheduleId",
                table: "FloorMasters");

            migrationBuilder.DropColumn(
                name: "ScheduleRevision",
                table: "FloorMasters");

            migrationBuilder.DropColumn(
                name: "HardwareSetId",
                table: "DoorGroupMasters");

            migrationBuilder.DropColumn(
                name: "HardwareSetName",
                table: "DoorGroupMasters");

            migrationBuilder.DropColumn(
                name: "ScheduleId",
                table: "DoorGroupMasters");

            migrationBuilder.DropColumn(
                name: "ScheduleRevision",
                table: "DoorGroupMasters");

            migrationBuilder.DropColumn(
                name: "Comment",
                table: "DoorGroupDatas");

            migrationBuilder.DropColumn(
                name: "CommentFlag",
                table: "DoorGroupDatas");

            migrationBuilder.DropColumn(
                name: "ConversionRate",
                table: "Currencies");

            migrationBuilder.DropColumn(
                name: "FilePath",
                table: "BuildingTypes");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "RevitLoginMasters",
                newName: "IPAddress");

            migrationBuilder.RenameColumn(
                name: "FilePath",
                table: "RevitLoginMasters",
                newName: "UserId");

            migrationBuilder.AddColumn<DateTime>(
                name: "LoginDate",
                table: "RevitLoginMasters",
                type: "timestamp without time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Status",
                table: "RevitLoginMasters",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }
    }
}
