using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Lavanderia.Migrations;

/// <inheritdoc />
public partial class _20261211012005_RelacionClienteServicio : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "OrdenServicios");

        migrationBuilder.DropTable(
            name: "OrdenesLavanderia");

        migrationBuilder.RenameColumn(
            name: "PrecioBase",
            table: "Servicios",
            newName: "Precio");

        migrationBuilder.RenameColumn(
            name: "Nombre",
            table: "Servicios",
            newName: "TipoServicio");

        migrationBuilder.RenameColumn(
            name: "Descripcion",
            table: "Servicios",
            newName: "Telas");

        migrationBuilder.AddColumn<int>(
            name: "Cantidad",
            table: "Servicios",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "ClienteId",
            table: "Servicios",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<string>(
            name: "Estado",
            table: "Servicios",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "NombreCliente",
            table: "Servicios",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Prendas",
            table: "Servicios",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.CreateTable(
            name: "Clientes",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Uuid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                Nombre = table.Column<string>(type: "text", nullable: false),
                Telefono = table.Column<string>(type: "text", nullable: false),
                Direccion = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Clientes", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Servicios_ClienteId",
            table: "Servicios",
            column: "ClienteId");

        migrationBuilder.AddForeignKey(
            name: "FK_Servicios_Clientes_ClienteId",
            table: "Servicios",
            column: "ClienteId",
            principalTable: "Clientes",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Servicios_Clientes_ClienteId",
            table: "Servicios");

        migrationBuilder.DropTable(
            name: "Clientes");

        migrationBuilder.DropIndex(
            name: "IX_Servicios_ClienteId",
            table: "Servicios");

        migrationBuilder.DropColumn(
            name: "Cantidad",
            table: "Servicios");

        migrationBuilder.DropColumn(
            name: "ClienteId",
            table: "Servicios");

        migrationBuilder.DropColumn(
            name: "Estado",
            table: "Servicios");

        migrationBuilder.DropColumn(
            name: "NombreCliente",
            table: "Servicios");

        migrationBuilder.DropColumn(
            name: "Prendas",
            table: "Servicios");

        migrationBuilder.RenameColumn(
            name: "TipoServicio",
            table: "Servicios",
            newName: "Nombre");

        migrationBuilder.RenameColumn(
            name: "Telas",
            table: "Servicios",
            newName: "Descripcion");

        migrationBuilder.RenameColumn(
            name: "Precio",
            table: "Servicios",
            newName: "PrecioBase");

        migrationBuilder.CreateTable(
            name: "OrdenesLavanderia",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                NombreCliente = table.Column<string>(type: "text", nullable: false),
                PesoKg = table.Column<double>(type: "double precision", nullable: false),
                PrecioTotal = table.Column<decimal>(type: "numeric", nullable: false),
                TipoServicio = table.Column<string>(type: "text", nullable: false),
                Uuid = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrdenesLavanderia", x => x.Id);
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
}
