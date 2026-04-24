using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class AddedProjectAuthenticationProjectUserMappingProjectUserAssignment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsApproved",
                table: "Projects",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Message",
                table: "Projects",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ProjectAuthorizations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProjectId = table.Column<string>(type: "text", nullable: false),
                    RequestDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    AuthorizationStatus = table.Column<string>(type: "text", nullable: false),
                    AuthorizationDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    AuthorizationReason = table.Column<string>(type: "text", nullable: true),
                    AuthorizedBy = table.Column<string>(type: "text", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectAuthorizations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProjectUserAssignments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProjectId = table.Column<string>(type: "text", nullable: false),
                    InternalUserId = table.Column<string>(type: "text", nullable: false),
                    AssignDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectUserAssignments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProjectUserMappings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProjectId = table.Column<string>(type: "text", nullable: false),
                    ExternalUserId = table.Column<string>(type: "text", nullable: false),
                    AssignDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectUserMappings", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProjectAuthorizations");

            migrationBuilder.DropTable(
                name: "ProjectUserAssignments");

            migrationBuilder.DropTable(
                name: "ProjectUserMappings");

            migrationBuilder.DropColumn(
                name: "IsApproved",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "Message",
                table: "Projects");
        }
    }
}
