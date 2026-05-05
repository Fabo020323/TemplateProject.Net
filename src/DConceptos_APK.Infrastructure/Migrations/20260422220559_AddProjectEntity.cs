using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DConceptos_APK.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProjectEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ReferenceIdProject = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    CompleteUbication = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    AreaMetersSquared = table.Column<double>(type: "double precision", precision: 18, scale: 2, nullable: false),
                    RequestQuoteId = table.Column<Guid>(type: "uuid", nullable: false),
                    Estado = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    EstimatedEndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ActualEndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsArchived = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    ArchivedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ArchiveReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Projects_RequestQuotes_RequestQuoteId",
                        column: x => x.RequestQuoteId,
                        principalTable: "RequestQuotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProjectPhases",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProjectPhase = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    PhaseState = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    AproximateStartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AproximateEndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ExplicationUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    FileReference_FileUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    FileReference_FileName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    FileReference_FileSizeBytes = table.Column<long>(type: "bigint", nullable: true),
                    FileReference_UploadedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ImageReference_ImageUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ImageReference_Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ImageReference_UploadedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectPhases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjectPhases_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProjectSubPhases",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProjectPhase = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    PhaseState = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    AproximateStartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AproximateEndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ExplicationUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    FileReference_FileUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    FileReference_FileName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    FileReference_FileSizeBytes = table.Column<long>(type: "bigint", nullable: true),
                    FileReference_UploadedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ImageReference_ImageUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ImageReference_Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ImageReference_UploadedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ParentPhaseId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectSubPhases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjectSubPhases_ProjectPhases_ParentPhaseId",
                        column: x => x.ParentPhaseId,
                        principalTable: "ProjectPhases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProjectPhases_ProjectId",
                table: "ProjectPhases",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_Estado",
                table: "Projects",
                column: "Estado");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_ReferenceIdProject",
                table: "Projects",
                column: "ReferenceIdProject",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Projects_RequestQuoteId",
                table: "Projects",
                column: "RequestQuoteId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectSubPhases_ParentPhaseId",
                table: "ProjectSubPhases",
                column: "ParentPhaseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProjectSubPhases");

            migrationBuilder.DropTable(
                name: "ProjectPhases");

            migrationBuilder.DropTable(
                name: "Projects");
        }
    }
}
