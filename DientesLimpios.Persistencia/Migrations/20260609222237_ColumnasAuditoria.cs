using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DientesLimpios.Persistencia.Migrations
{
    /// <inheritdoc />
    public partial class ColumnasAuditoria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreadoPor",
                table: "paciente",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "paciente",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "UltimaFechaModificacion",
                table: "paciente",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UltimaModificacionPor",
                table: "paciente",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreadoPor",
                table: "dentista",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "dentista",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "UltimaFechaModificacion",
                table: "dentista",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UltimaModificacionPor",
                table: "dentista",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreadoPor",
                table: "consultorios",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "consultorios",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "UltimaFechaModificacion",
                table: "consultorios",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UltimaModificacionPor",
                table: "consultorios",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreadoPor",
                table: "Citas",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "Citas",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "UltimaFechaModificacion",
                table: "Citas",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UltimaModificacionPor",
                table: "Citas",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreadoPor",
                table: "paciente");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "paciente");

            migrationBuilder.DropColumn(
                name: "UltimaFechaModificacion",
                table: "paciente");

            migrationBuilder.DropColumn(
                name: "UltimaModificacionPor",
                table: "paciente");

            migrationBuilder.DropColumn(
                name: "CreadoPor",
                table: "dentista");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "dentista");

            migrationBuilder.DropColumn(
                name: "UltimaFechaModificacion",
                table: "dentista");

            migrationBuilder.DropColumn(
                name: "UltimaModificacionPor",
                table: "dentista");

            migrationBuilder.DropColumn(
                name: "CreadoPor",
                table: "consultorios");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "consultorios");

            migrationBuilder.DropColumn(
                name: "UltimaFechaModificacion",
                table: "consultorios");

            migrationBuilder.DropColumn(
                name: "UltimaModificacionPor",
                table: "consultorios");

            migrationBuilder.DropColumn(
                name: "CreadoPor",
                table: "Citas");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "Citas");

            migrationBuilder.DropColumn(
                name: "UltimaFechaModificacion",
                table: "Citas");

            migrationBuilder.DropColumn(
                name: "UltimaModificacionPor",
                table: "Citas");
        }
    }
}
