using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TravelAgencyIS.Repository.Migrations
{
    /// <inheritdoc />
    public partial class TPimage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "imgHref",
                table: "TravelPackage",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "imgHref",
                table: "TravelPackage");
        }
    }
}
