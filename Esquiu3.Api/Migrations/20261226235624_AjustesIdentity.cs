using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Esquiu3.Api.Migrations;

/// <inheritdoc />
public partial class _20261226235624_AjustesIdentity : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "DatteJoined",
            table: "AspNetUsers",
            newName: "DateJoined");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "DateJoined",
            table: "AspNetUsers",
            newName: "DatteJoined");
    }
}
