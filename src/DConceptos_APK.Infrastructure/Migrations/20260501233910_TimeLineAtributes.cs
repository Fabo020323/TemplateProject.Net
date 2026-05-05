using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DConceptos_APK.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class TimeLineAtributes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "ProjectSubPhases",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "ProjectSubPhases",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "ProjectPhases",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "ProjectPhases",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "ProjectSubPhases");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "ProjectSubPhases");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "ProjectPhases");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "ProjectPhases");
        }
    }
}
