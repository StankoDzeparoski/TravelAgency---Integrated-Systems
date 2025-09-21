using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TravelAgencyIS.Repository.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTravelPackage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "numberOfPeople",
                table: "TravelPackage",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "perks",
                table: "TravelPackage",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "startDate",
                table: "TravelPackage",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "numberOfPeople",
                table: "TravelPackage");

            migrationBuilder.DropColumn(
                name: "perks",
                table: "TravelPackage");

            migrationBuilder.DropColumn(
                name: "startDate",
                table: "TravelPackage");
        }
    }
}
