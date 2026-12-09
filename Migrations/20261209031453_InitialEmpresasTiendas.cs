using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class InitialEmpresasTiendas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "empresas",
                columns: table => new
                {
                    empresa_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    razon_social = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    nombre_comercial = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    identificacion_fiscal = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    email_corporativo = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    telefono_corporativo = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: true),
                    estado_verificacion = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "PENDIENTE"),
                    tasa_comision_base = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false, defaultValue: 10.00m),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_empresas", x => x.empresa_id);
                    table.CheckConstraint("ck_empresas_estado_verificacion", "estado_verificacion IN ('PENDIENTE', 'VERIFICADA', 'RECHAZADA', 'BLOQUEADA')");
                    table.CheckConstraint("ck_empresas_tasa_comision_base", "tasa_comision_base >= 0 AND tasa_comision_base <= 100");
                });

            migrationBuilder.CreateTable(
                name: "documentos_empresas",
                columns: table => new
                {
                    documento_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    empresa_id = table.Column<long>(type: "bigint", nullable: false),
                    tipo_documento = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    url_archivo = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    estado_revision = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "PENDIENTE"),
                    observaciones = table.Column<string>(type: "text", nullable: true),
                    revisado_por = table.Column<long>(type: "bigint", nullable: true),
                    subido_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_documentos_empresas", x => x.documento_id);
                    table.CheckConstraint("ck_documentos_empresas_estado_revision", "estado_revision IN ('PENDIENTE', 'APROBADO', 'RECHAZADO')");
                    table.CheckConstraint("ck_documentos_empresas_tipo_documento", "tipo_documento IN ('REGISTRO_FISCAL', 'ACTA_CONSTITUTIVA', 'IDENTIDAD_REP', 'CUENTA_BANCARIA')");
                    table.ForeignKey(
                        name: "fk_documentos_empresas_empresa_id",
                        column: x => x.empresa_id,
                        principalTable: "empresas",
                        principalColumn: "empresa_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_documentos_empresas_revisado_por",
                        column: x => x.revisado_por,
                        principalTable: "usuarios",
                        principalColumn: "usuario_id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "empresas_usuarios",
                columns: table => new
                {
                    empresa_usuario_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    empresa_id = table.Column<long>(type: "bigint", nullable: false),
                    usuario_id = table.Column<long>(type: "bigint", nullable: false),
                    rol_id = table.Column<int>(type: "integer", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_empresas_usuarios", x => x.empresa_usuario_id);
                    table.ForeignKey(
                        name: "fk_empresas_usuarios_empresa_id",
                        column: x => x.empresa_id,
                        principalTable: "empresas",
                        principalColumn: "empresa_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_empresas_usuarios_rol_id",
                        column: x => x.rol_id,
                        principalTable: "roles",
                        principalColumn: "rol_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_empresas_usuarios_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "usuarios",
                        principalColumn: "usuario_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "sucursales",
                columns: table => new
                {
                    sucursal_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    empresa_id = table.Column<long>(type: "bigint", nullable: false),
                    direccion_id = table.Column<long>(type: "bigint", nullable: false),
                    nombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    codigo_sucursal = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    telefono = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: true),
                    activa = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sucursales", x => x.sucursal_id);
                    table.ForeignKey(
                        name: "fk_sucursales_direccion_id",
                        column: x => x.direccion_id,
                        principalTable: "direcciones",
                        principalColumn: "direccion_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_sucursales_empresa_id",
                        column: x => x.empresa_id,
                        principalTable: "empresas",
                        principalColumn: "empresa_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "almacenes",
                columns: table => new
                {
                    almacen_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    empresa_id = table.Column<long>(type: "bigint", nullable: false),
                    sucursal_id = table.Column<long>(type: "bigint", nullable: true),
                    direccion_id = table.Column<long>(type: "bigint", nullable: false),
                    nombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    codigo_almacen = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_almacenes", x => x.almacen_id);
                    table.ForeignKey(
                        name: "fk_almacenes_direccion_id",
                        column: x => x.direccion_id,
                        principalTable: "direcciones",
                        principalColumn: "direccion_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_almacenes_empresa_id",
                        column: x => x.empresa_id,
                        principalTable: "empresas",
                        principalColumn: "empresa_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_almacenes_sucursal_id",
                        column: x => x.sucursal_id,
                        principalTable: "sucursales",
                        principalColumn: "sucursal_id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_almacenes_direccion_id",
                table: "almacenes",
                column: "direccion_id");

            migrationBuilder.CreateIndex(
                name: "IX_almacenes_sucursal_id",
                table: "almacenes",
                column: "sucursal_id");

            migrationBuilder.CreateIndex(
                name: "uq_almacenes_empresa_id_codigo_almacen",
                table: "almacenes",
                columns: new[] { "empresa_id", "codigo_almacen" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_documentos_empresas_empresa_id",
                table: "documentos_empresas",
                column: "empresa_id");

            migrationBuilder.CreateIndex(
                name: "IX_documentos_empresas_revisado_por",
                table: "documentos_empresas",
                column: "revisado_por");

            migrationBuilder.CreateIndex(
                name: "uq_empresas_identificacion_fiscal",
                table: "empresas",
                column: "identificacion_fiscal",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_empresas_usuarios_rol_id",
                table: "empresas_usuarios",
                column: "rol_id");

            migrationBuilder.CreateIndex(
                name: "IX_empresas_usuarios_usuario_id",
                table: "empresas_usuarios",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "uq_empresas_usuarios_empresa_id_usuario_id",
                table: "empresas_usuarios",
                columns: new[] { "empresa_id", "usuario_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sucursales_direccion_id",
                table: "sucursales",
                column: "direccion_id");

            migrationBuilder.CreateIndex(
                name: "uq_sucursales_empresa_id_codigo_sucursal",
                table: "sucursales",
                columns: new[] { "empresa_id", "codigo_sucursal" },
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
