using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Esquiu3.Api.Migrations;

/// <inheritdoc />
public partial class _20261228021417_AgregarReserva : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Reservas",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                UsuarioId = table.Column<int>(type: "INTEGER", nullable: false),
                CanchaId = table.Column<int>(type: "INTEGER", nullable: false),
                Fecha = table.Column<DateOnly>(type: "TEXT", nullable: false),
                HoraInicio = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                HoraFin = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                Estado = table.Column<string>(type: "TEXT", maxLength: 45, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Reservas", x => x.Id);
                table.ForeignKey(
                    name: "FK_Reservas_AspNetUsers_UsuarioId",
                    column: x => x.UsuarioId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Reservas_Canchas_CanchaId",
                    column: x => x.CanchaId,
                    principalTable: "Canchas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Reservas_CanchaId_Fecha",
            table: "Reservas",
            columns: new[] { "CanchaId", "Fecha" });

        migrationBuilder.CreateIndex(
            name: "IX_Reservas_UsuarioId",
            table: "Reservas",
            column: "UsuarioId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Reservas");
    }
}
