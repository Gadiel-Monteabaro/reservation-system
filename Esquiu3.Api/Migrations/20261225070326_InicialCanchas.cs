using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Esquiu3.Api.Migrations;

/// <inheritdoc />
public partial class _20261225070326_InicialCanchas : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "TiposCancha",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Nombre = table.Column<string>(type: "TEXT", maxLength: 45, nullable: false),
                CantidadJugadores = table.Column<int>(type: "INTEGER", nullable: false),
                Descripcion = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TiposCancha", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Canchas",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                TipoId = table.Column<int>(type: "INTEGER", nullable: false),
                Nombre = table.Column<string>(type: "TEXT", maxLength: 45, nullable: false),
                Superficie = table.Column<string>(type: "TEXT", maxLength: 45, nullable: false),
                Descripcion = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Estado = table.Column<string>(type: "TEXT", maxLength: 45, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Canchas", x => x.Id);
                table.ForeignKey(
                    name: "FK_Canchas_TiposCancha_TipoId",
                    column: x => x.TipoId,
                    principalTable: "TiposCancha",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Canchas_TipoId",
            table: "Canchas",
            column: "TipoId");

        migrationBuilder.CreateIndex(
            name: "IX_TiposCancha_Nombre",
            table: "TiposCancha",
            column: "Nombre",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Canchas");

        migrationBuilder.DropTable(
            name: "TiposCancha");
    }
}
