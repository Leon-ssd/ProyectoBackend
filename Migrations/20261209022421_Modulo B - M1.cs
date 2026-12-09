using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class ModuloBM1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "empresas",
                columns: table => new
                {
                    EmpresaId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RazonSocial = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    NombreComercial = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    IdentificacionFiscal = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    EmailCorporativo = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    TelefonoCorporativo = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: true),
                    EstadoVerificacion = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "PENDIENTE"),
                    TasaComisionBase = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false, defaultValue: 10.00m),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_empresas", x => x.EmpresaId);
                    table.CheckConstraint("ck_empresas_estado_verificacion", "estado_verificacion IN ('PENDIENTE', 'VERIFICADA', 'RECHAZADA', 'BLOQUEADA')");
                    table.CheckConstraint("ck_empresas_tasa_comision_base", "tasa_comision_base >= 0 AND tasa_comision_base <= 100");
                });

            migrationBuilder.CreateTable(
                name: "documentos_empresas",
                columns: table => new
                {
                    DocumentoId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EmpresaId = table.Column<long>(type: "bigint", nullable: false),
                    TipoDocumento = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    UrlArchivo = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    EstadoRevision = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "PENDIENTE"),
                    Observaciones = table.Column<string>(type: "text", nullable: true),
                    RevisadoPor = table.Column<long>(type: "bigint", nullable: true),
                    SubidoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_documentos_empresas", x => x.DocumentoId);
                    table.CheckConstraint("ck_documentos_empresas_estado_revision", "estado_revision IN ('PENDIENTE', 'APROBADO', 'RECHAZADO')");
                    table.CheckConstraint("ck_documentos_empresas_tipo_documento", "tipo_documento IN ('REGISTRO_FISCAL', 'ACTA_CONSTITUTIVA', 'IDENTIDAD_REP', 'CUENTA_BANCARIA')");
                    table.ForeignKey(
                        name: "FK_documentos_empresas_empresas_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "empresas",
                        principalColumn: "EmpresaId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_documentos_empresas_usuarios_RevisadoPor",
                        column: x => x.RevisadoPor,
                        principalTable: "usuarios",
                        principalColumn: "usuario_id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "empresas_usuarios",
                columns: table => new
                {
                    EmpresaUsuarioId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EmpresaId = table.Column<long>(type: "bigint", nullable: false),
                    UsuarioId = table.Column<long>(type: "bigint", nullable: false),
                    RolId = table.Column<int>(type: "integer", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_empresas_usuarios", x => x.EmpresaUsuarioId);
                    table.ForeignKey(
                        name: "FK_empresas_usuarios_empresas_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "empresas",
                        principalColumn: "EmpresaId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_empresas_usuarios_roles_RolId",
                        column: x => x.RolId,
                        principalTable: "roles",
                        principalColumn: "rol_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_empresas_usuarios_usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "usuarios",
                        principalColumn: "usuario_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "sucursales",
                columns: table => new
                {
                    SucursalId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EmpresaId = table.Column<long>(type: "bigint", nullable: false),
                    DireccionId = table.Column<long>(type: "bigint", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    CodigoSucursal = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Telefono = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: true),
                    Activa = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sucursales", x => x.SucursalId);
                    table.ForeignKey(
                        name: "FK_sucursales_direcciones_DireccionId",
                        column: x => x.DireccionId,
                        principalTable: "direcciones",
                        principalColumn: "direccion_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sucursales_empresas_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "empresas",
                        principalColumn: "EmpresaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "almacenes",
                columns: table => new
                {
                    AlmacenId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EmpresaId = table.Column<long>(type: "bigint", nullable: false),
                    SucursalId = table.Column<long>(type: "bigint", nullable: true),
                    DireccionId = table.Column<long>(type: "bigint", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    CodigoAlmacen = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_almacenes", x => x.AlmacenId);
                    table.ForeignKey(
                        name: "FK_almacenes_direcciones_DireccionId",
                        column: x => x.DireccionId,
                        principalTable: "direcciones",
                        principalColumn: "direccion_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_almacenes_empresas_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "empresas",
                        principalColumn: "EmpresaId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_almacenes_sucursales_SucursalId",
                        column: x => x.SucursalId,
                        principalTable: "sucursales",
                        principalColumn: "SucursalId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_almacenes_DireccionId",
                table: "almacenes",
                column: "DireccionId");

            migrationBuilder.CreateIndex(
                name: "IX_almacenes_EmpresaId_CodigoAlmacen",
                table: "almacenes",
                columns: new[] { "EmpresaId", "CodigoAlmacen" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_almacenes_SucursalId",
                table: "almacenes",
                column: "SucursalId");

            migrationBuilder.CreateIndex(
                name: "IX_documentos_empresas_EmpresaId",
                table: "documentos_empresas",
                column: "EmpresaId");

            migrationBuilder.CreateIndex(
                name: "IX_documentos_empresas_RevisadoPor",
                table: "documentos_empresas",
                column: "RevisadoPor");

            migrationBuilder.CreateIndex(
                name: "IX_empresas_IdentificacionFiscal",
                table: "empresas",
                column: "IdentificacionFiscal",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_empresas_usuarios_EmpresaId_UsuarioId",
                table: "empresas_usuarios",
                columns: new[] { "EmpresaId", "UsuarioId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_empresas_usuarios_RolId",
                table: "empresas_usuarios",
                column: "RolId");

            migrationBuilder.CreateIndex(
                name: "IX_empresas_usuarios_UsuarioId",
                table: "empresas_usuarios",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_sucursales_DireccionId",
                table: "sucursales",
                column: "DireccionId");

            migrationBuilder.CreateIndex(
                name: "IX_sucursales_EmpresaId_CodigoSucursal",
                table: "sucursales",
                columns: new[] { "EmpresaId", "CodigoSucursal" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "almacenes");

            migrationBuilder.DropTable(
                name: "documentos_empresas");

            migrationBuilder.DropTable(
                name: "empresas_usuarios");

            migrationBuilder.DropTable(
                name: "sucursales");

            migrationBuilder.DropTable(
                name: "empresas");
        }
    }
}
