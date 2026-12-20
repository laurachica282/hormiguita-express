using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hormiguita.Infrastructure.Persistencia.Migraciones
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "seq_numero_remesa",
                startValue: 1000001L);

            migrationBuilder.CreateTable(
                name: "ciudades",
                columns: table => new
                {
                    codigo = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    nombre = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    departamento = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ciudades", x => x.codigo);
                });

            migrationBuilder.CreateTable(
                name: "envios",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NumeroRemesa = table.Column<long>(type: "bigint", nullable: false, defaultValueSql: "nextval('seq_numero_remesa')"),
                    Remitente_TipoDocumento = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Remitente_NumeroDocumento = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    Remitente_PrimerNombre = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Remitente_SegundoNombre = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Remitente_PrimerApellido = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Remitente_SegundoApellido = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Remitente_CiudadCodigo = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    Remitente_CiudadNombre = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Remitente_Direccion = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Remitente_Telefono = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    Destinatario_TipoDocumento = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Destinatario_NumeroDocumento = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    Destinatario_PrimerNombre = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Destinatario_SegundoNombre = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Destinatario_PrimerApellido = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Destinatario_SegundoApellido = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Destinatario_CiudadCodigo = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    Destinatario_CiudadNombre = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Destinatario_Direccion = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Destinatario_Telefono = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    PesoKg = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false),
                    Dimensiones_LargoM = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false),
                    Dimensiones_AnchoM = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false),
                    Dimensiones_AltoM = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false),
                    ValorDeclarado = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Liquidacion_VolumenM3 = table.Column<decimal>(type: "numeric(14,6)", precision: 14, scale: 6, nullable: false),
                    Liquidacion_KgAdicionales = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false),
                    Liquidacion_ValorBruto = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Liquidacion_PorcentajeRecargo = table.Column<decimal>(type: "numeric(6,3)", precision: 6, scale: 3, nullable: false),
                    Liquidacion_CargoValorDeclarado = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Liquidacion_Subtotal = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Liquidacion_PorcentajeIva = table.Column<decimal>(type: "numeric(6,3)", precision: 6, scale: 3, nullable: false),
                    Liquidacion_Iva = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Liquidacion_Total = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    FechaRegistro = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    RegistradoPor = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_envios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "parametros_tarifa",
                columns: table => new
                {
                    codigo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    valor = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    descripcion = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_parametros_tarifa", x => x.codigo);
                });

            migrationBuilder.CreateTable(
                name: "rangos_valor_declarado",
                columns: table => new
                {
                    codigo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    desde = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    hasta = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    porcentaje = table.Column<decimal>(type: "numeric(6,3)", precision: 6, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rangos_valor_declarado", x => x.codigo);
                });

            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NombreUsuario = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    NombreCompleto = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Rol = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    PasswordHash = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_envios_NumeroRemesa",
                table: "envios",
                column: "NumeroRemesa",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_NombreUsuario",
                table: "usuarios",
                column: "NombreUsuario",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ciudades");

            migrationBuilder.DropTable(
                name: "envios");

            migrationBuilder.DropTable(
                name: "parametros_tarifa");

            migrationBuilder.DropTable(
                name: "rangos_valor_declarado");

            migrationBuilder.DropTable(
                name: "usuarios");

            migrationBuilder.DropSequence(
                name: "seq_numero_remesa");
        }
    }
}
