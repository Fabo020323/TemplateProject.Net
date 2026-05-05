using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DConceptos_APK.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIsVisibleToClientToPhase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsVisibleToClient",
                table: "ProjectSubPhases",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsVisibleToClient",
                table: "ProjectPhases",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsVisibleToClient",
                table: "ProjectSubPhases");

            migrationBuilder.DropColumn(
                name: "IsVisibleToClient",
                table: "ProjectPhases");
        }
    }
}
