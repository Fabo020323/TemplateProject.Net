using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DConceptos_APK.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RequestQuoteAndConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PriceConfigurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Price = table.Column<double>(type: "double precision", precision: 18, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceConfigurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RequestQuotes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Topic = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Place = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Local = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Space = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Ubication = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ArchitecturalStyle = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ReferenceImage = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Price = table.Column<double>(type: "double precision", precision: 18, scale: 2, nullable: false),
                    ClienteId = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestState = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ReferenceNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    RejectionReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    RejectedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Phases = table.Column<string>(type: "jsonb", nullable: false),
                    Specialities = table.Column<string>(type: "jsonb", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestQuotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RequestQuotes_Users_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RequestQuotes_ClienteId",
                table: "RequestQuotes",
                column: "ClienteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PriceConfigurations");

            migrationBuilder.DropTable(
                name: "RequestQuotes");
        }
    }
}
