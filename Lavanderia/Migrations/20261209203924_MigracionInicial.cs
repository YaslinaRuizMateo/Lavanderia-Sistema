using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Lavanderia.Migrations;

/// <inheritdoc />
public partial class _20261209203924_MigracionInicial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "OrdenesLavanderia",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Uuid = table.Column<Guid>(type: "uuid", nullable: false),
                NombreCliente = table.Column<string>(type: "text", nullable: false),
                TipoServicio = table.Column<string>(type: "text", nullable: false),
                PesoKg = table.Column<double>(type: "double precision", nullable: false),
                PrecioTotal = table.Column<decimal>(type: "numeric", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrdenesLavanderia", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "OrdenesLavanderia");
    }
}
