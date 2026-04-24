using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class RemoveProjectSampleMasterProjectTechnicalSubmittalMasterProjectTenderDocumentMasterUserDocumentMaster : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProjectSampleMasters");

            migrationBuilder.DropTable(
                name: "ProjectTechnicalSubmittalMasters");

            migrationBuilder.DropTable(
                name: "projectTenderDocumentMasters");

            migrationBuilder.DropTable(
                name: "UserDocumentMasters");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProjectSampleMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FileName = table.Column<string>(type: "text", nullable: false),
                    ProjectId = table.Column<string>(type: "text", nullable: false),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UploadDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UploadedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectSampleMasters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProjectTechnicalSubmittalMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FileName = table.Column<string>(type: "text", nullable: false),
                    ProjectId = table.Column<string>(type: "text", nullable: false),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UploadDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UploadedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectTechnicalSubmittalMasters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "projectTenderDocumentMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FileName = table.Column<string>(type: "text", nullable: false),
                    ProjectId = table.Column<string>(type: "text", nullable: false),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UploadDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UploadedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_projectTenderDocumentMasters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserDocumentMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DocumentType = table.Column<string>(type: "text", nullable: true),
                    FileName = table.Column<string>(type: "text", nullable: false),
                    ProjectId = table.Column<string>(type: "text", nullable: false),
                    RecBy = table.Column<string>(type: "text", nullable: true),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ScheduleRevision = table.Column<int>(type: "integer", nullable: false),
                    UploadDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UploadedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserDocumentMasters", x => x.Id);
                });
        }
    }
}
