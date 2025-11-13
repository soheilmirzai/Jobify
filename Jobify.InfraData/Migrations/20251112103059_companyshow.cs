using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Jobify.InfraData.Migrations
{
    /// <inheritdoc />
    public partial class companyshow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "CompanyProfiles",
                type: "nvarchar(800)",
                maxLength: 800,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "CompanyProfiles");
        }
    }
}
