using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Lavanderia.Migrations;

/// <inheritdoc />
public partial class _20261210195710_RelacionOrdenServicio : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<Guid>(
            name: "Uuid",
            table: "OrdenesLavanderia",
            type: "uuid",
            nullable: false,
            defaultValueSql: "gen_random_uuid()",
            oldClrType: typeof(Guid),
            oldType: "uuid");

        migrationBuilder.CreateTable(
            name: "Servicios",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Uuid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                Nombre = table.Column<string>(type: "text", nullable: false),
                Descripcion = table.Column<string>(type: "text", nullable: false),
                PrecioBase = table.Column<decimal>(type: "numeric", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Servicios", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "OrdenServicios",
            columns: table => new
            {
                OrdenLavanderiaId = table.Column<int>(type: "integer", nullable: false),
                ServicioId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrdenServicios", x => new { x.OrdenLavanderiaId, x.ServicioId });
                table.ForeignKey(
                    name: "FK_OrdenServicios_OrdenesLavanderia_OrdenLavanderiaId",
                    column: x => x.OrdenLavanderiaId,
                    principalTable: "OrdenesLavanderia",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_OrdenServicios_Servicios_ServicioId",
                    column: x => x.ServicioId,
                    principalTable: "Servicios",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_OrdenServicios_ServicioId",
            table: "OrdenServicios",
            column: "ServicioId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "OrdenServicios");

        migrationBuilder.DropTable(
            name: "Servicios");

        migrationBuilder.AlterColumn<Guid>(
            name: "Uuid",
            table: "OrdenesLavanderia",
            type: "uuid",
            nullable: false,
            oldClrType: typeof(Guid),
            oldType: "uuid",
            oldDefaultValueSql: "gen_random_uuid()");
    }
}
