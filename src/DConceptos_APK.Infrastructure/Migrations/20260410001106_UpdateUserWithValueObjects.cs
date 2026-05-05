using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DConceptos_APK.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateUserWithValueObjects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // PASO 1: Agregar nueva columna IsActive con valores por defecto
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Users",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            // PASO 2: Copiar datos de Activo a IsActive (preservar estado actual)
            migrationBuilder.Sql(@"
                UPDATE ""Users"" 
                SET ""IsActive"" = ""Activo""
            ");

            // PASO 3: Ahora sí eliminar columna Activo (ya copiamos los datos)
            migrationBuilder.DropColumn(
                name: "Activo",
                table: "Users");

            // PASO 4: Hacer LastAccess nullable
            migrationBuilder.AlterColumn<DateTime>(
                name: "LastAccess",
                table: "Users",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // PASO 1: Recrear columna Activo
            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "Users",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            // PASO 2: Copiar datos de IsActive de vuelta a Activo
            migrationBuilder.Sql(@"
                UPDATE ""Users"" 
                SET ""Activo"" = ""IsActive""
            ");

            // PASO 3: Eliminar columna IsActive
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Users");

            // PASO 4: Revertir LastAccess a NOT NULL (con valor por defecto para filas existentes)
            migrationBuilder.Sql(@"
                UPDATE ""Users"" 
                SET ""LastAccess"" = COALESCE(""LastAccess"", NOW())
                WHERE ""LastAccess"" IS NULL
            ");

            migrationBuilder.AlterColumn<DateTime>(
                name: "LastAccess",
                table: "Users",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);
        }
    }
}
