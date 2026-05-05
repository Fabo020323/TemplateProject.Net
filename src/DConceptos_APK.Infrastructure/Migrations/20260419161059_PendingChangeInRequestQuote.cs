using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DConceptos_APK.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class PendingChangeInRequestQuote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "InspectedByTechnician",
                table: "RequestQuotes",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "TechnicalId",
                table: "RequestQuotes",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RequestQuotes_TechnicalId",
                table: "RequestQuotes",
                column: "TechnicalId");

            migrationBuilder.AddForeignKey(
                name: "FK_RequestQuotes_Users_TechnicalId",
                table: "RequestQuotes",
                column: "TechnicalId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RequestQuotes_Users_TechnicalId",
                table: "RequestQuotes");

            migrationBuilder.DropIndex(
                name: "IX_RequestQuotes_TechnicalId",
                table: "RequestQuotes");

            migrationBuilder.DropColumn(
                name: "InspectedByTechnician",
                table: "RequestQuotes");

            migrationBuilder.DropColumn(
                name: "TechnicalId",
                table: "RequestQuotes");
        }
    }
}
