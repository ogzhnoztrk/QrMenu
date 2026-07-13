using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QM.Data.Migrations
{
    /// <inheritdoc />
    public partial class mig_CompanyProfile_about : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "About",
                table: "CompanyProfile",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "About",
                table: "CompanyProfile");
        }
    }
}
