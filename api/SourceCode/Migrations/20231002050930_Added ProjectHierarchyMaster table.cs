using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SourceCode.Migrations
{
    /// <inheritdoc />
    public partial class AddedProjectHierarchyMastertable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProjectHierarchyMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ParentId = table.Column<string>(type: "text", nullable: false),
                    ChildId = table.Column<string>(type: "text", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    RecStartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    RecEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RecBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectHierarchyMasters", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProjectHierarchyMasters");
        }
    }
}
