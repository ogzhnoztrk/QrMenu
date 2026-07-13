using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QM.Data.Migrations
{
    /// <inheritdoc />
    public partial class themecompanythememigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Themes",
                columns: table => new
                {
                    ThemeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Themes", x => x.ThemeId);
                });

            migrationBuilder.CreateTable(
                name: "CompanyThemes",
                columns: table => new
                {
                    CompanyThemeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubDomainName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ThemeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyThemes", x => x.CompanyThemeId);
                    table.ForeignKey(
                        name: "FK_CompanyThemes_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "CompanyId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CompanyThemes_Themes_ThemeId",
                        column: x => x.ThemeId,
                        principalTable: "Themes",
                        principalColumn: "ThemeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CompanyThemes_CompanyId",
                table: "CompanyThemes",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyThemes_ThemeId",
                table: "CompanyThemes",
                column: "ThemeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CompanyThemes");

            migrationBuilder.DropTable(
                name: "Themes");
        }
    }
}
