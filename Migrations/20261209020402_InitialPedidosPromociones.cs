using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class InitialPedidosPromociones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "estados_pedidos",
                columns: table => new
                {
                    estado_id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    nombre = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    ambito = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    orden_secuencia = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_estados_pedidos", x => x.estado_id);
                    table.CheckConstraint("ck_estados_pedidos_ambito", "ambito IN ('GLOBAL', 'SUBPEDIDO', 'AMBOS')");
                });

            migrationBuilder.CreateTable(
                name: "promociones",
                columns: table => new
                {
                    promocion_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tienda_id = table.Column<long>(type: "bigint", nullable: true),
                    nombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    codigo_cupon = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    tipo_descuento = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    valor_descuento = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    monto_minimo_compra = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true, defaultValue: 0.00m),
                    fecha_inicio = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    fecha_fin = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    usos_maximos = table.Column<int>(type: "integer", nullable: true),
                    usos_actuales = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    activa = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_promociones", x => x.promocion_id);
                    table.CheckConstraint("ck_promociones_fecha_fin", "fecha_fin > fecha_inicio");
                    table.CheckConstraint("ck_promociones_monto_minimo_compra", "monto_minimo_compra >= 0");
                    table.CheckConstraint("ck_promociones_tipo_descuento", "tipo_descuento IN ('PORCENTAJE', 'MONTO_FIJO', 'ENVIO_GRATIS')");
                    table.CheckConstraint("ck_promociones_valor_descuento", "valor_descuento >= 0");
                });

            migrationBuilder.CreateTable(
                name: "pedidos",
                columns: table => new
                {
                    pedido_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    numero_pedido = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    usuario_id = table.Column<long>(type: "bigint", nullable: false),
                    estado_id = table.Column<short>(type: "smallint", nullable: false),
                    promocion_id = table.Column<long>(type: "bigint", nullable: true),
                    direccion_envio = table.Column<string>(type: "jsonb", nullable: false),
                    moneda = table.Column<string>(type: "char(3)", fixedLength: true, maxLength: 3, nullable: false),
                    subtotal = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    descuento_total = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false, defaultValue: 0.00m),
                    costo_envio_total = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false, defaultValue: 0.00m),
                    impuestos_total = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false, defaultValue: 0.00m),
                    total_general = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pedidos", x => x.pedido_id);
                    table.CheckConstraint("ck_pedidos_costo_envio_total", "costo_envio_total >= 0");
                    table.CheckConstraint("ck_pedidos_descuento_total", "descuento_total >= 0");
                    table.CheckConstraint("ck_pedidos_impuestos_total", "impuestos_total >= 0");
                    table.CheckConstraint("ck_pedidos_subtotal", "subtotal >= 0");
                    table.CheckConstraint("ck_pedidos_total_general", "total_general >= 0");
                    table.ForeignKey(
                        name: "fk_pedidos_estado_id",
                        column: x => x.estado_id,
                        principalTable: "estados_pedidos",
                        principalColumn: "estado_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_pedidos_promocion_id",
                        column: x => x.promocion_id,
                        principalTable: "promociones",
                        principalColumn: "promocion_id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_pedidos_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "usuarios",
                        principalColumn: "usuario_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pedidos_empresas",
                columns: table => new
                {
                    pedido_empresa_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    pedido_id = table.Column<long>(type: "bigint", nullable: false),
                    tienda_id = table.Column<long>(type: "bigint", nullable: false),
                    estado_id = table.Column<short>(type: "smallint", nullable: false),
                    promocion_tienda_id = table.Column<long>(type: "bigint", nullable: true),
                    subtotal = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    descuento = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false, defaultValue: 0.00m),
                    costo_envio = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false, defaultValue: 0.00m),
                    impuestos = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false, defaultValue: 0.00m),
                    total_subpedido = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    porcentaje_comision_aplicado = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    monto_comision = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    monto_neto_empresa = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pedidos_empresas", x => x.pedido_empresa_id);
                    table.ForeignKey(
                        name: "fk_pedidos_empresas_estado_id",
                        column: x => x.estado_id,
                        principalTable: "estados_pedidos",
                        principalColumn: "estado_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_pedidos_empresas_pedido_id",
                        column: x => x.pedido_id,
                        principalTable: "pedidos",
                        principalColumn: "pedido_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_pedidos_empresas_promocion_tienda_id",
                        column: x => x.promocion_tienda_id,
                        principalTable: "promociones",
                        principalColumn: "promocion_id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "historial_pedidos",
                columns: table => new
                {
                    historial_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    pedido_id = table.Column<long>(type: "bigint", nullable: false),
                    pedido_empresa_id = table.Column<long>(type: "bigint", nullable: true),
                    estado_anterior_id = table.Column<short>(type: "smallint", nullable: true),
                    estado_nuevo_id = table.Column<short>(type: "smallint", nullable: false),
                    usuario_cambio_id = table.Column<long>(type: "bigint", nullable: true),
                    comentario = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    fecha_cambio = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_historial_pedidos", x => x.historial_id);
                    table.ForeignKey(
                        name: "fk_historial_pedidos_estado_anterior_id",
                        column: x => x.estado_anterior_id,
                        principalTable: "estados_pedidos",
                        principalColumn: "estado_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_historial_pedidos_estado_nuevo_id",
                        column: x => x.estado_nuevo_id,
                        principalTable: "estados_pedidos",
                        principalColumn: "estado_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_historial_pedidos_pedido_empresa_id",
                        column: x => x.pedido_empresa_id,
                        principalTable: "pedidos_empresas",
                        principalColumn: "pedido_empresa_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_historial_pedidos_pedido_id",
                        column: x => x.pedido_id,
                        principalTable: "pedidos",
                        principalColumn: "pedido_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_historial_pedidos_usuario_cambio_id",
                        column: x => x.usuario_cambio_id,
                        principalTable: "usuarios",
                        principalColumn: "usuario_id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "pedidos_detalles",
                columns: table => new
                {
                    pedido_detalle_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    pedido_empresa_id = table.Column<long>(type: "bigint", nullable: false),
                    variante_id = table.Column<long>(type: "bigint", nullable: false),
                    almacen_id = table.Column<long>(type: "bigint", nullable: true),
                    nombre_producto = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    sku = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    cantidad = table.Column<int>(type: "integer", nullable: false),
                    precio_unitario = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    descuento_linea = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false, defaultValue: 0.00m),
                    impuesto_linea = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false, defaultValue: 0.00m),
                    subtotal_linea = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pedidos_detalles", x => x.pedido_detalle_id);
                    table.CheckConstraint("ck_pedidos_detalles_cantidad", "cantidad > 0");
                    table.CheckConstraint("ck_pedidos_detalles_precio_unitario", "precio_unitario >= 0");
                    table.ForeignKey(
                        name: "fk_pedidos_detalles_pedido_empresa_id",
                        column: x => x.pedido_empresa_id,
                        principalTable: "pedidos_empresas",
                        principalColumn: "pedido_empresa_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "uq_estados_pedidos_codigo",
                table: "estados_pedidos",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_historial_pedidos_estado_anterior_id",
                table: "historial_pedidos",
                column: "estado_anterior_id");

            migrationBuilder.CreateIndex(
                name: "IX_historial_pedidos_estado_nuevo_id",
                table: "historial_pedidos",
                column: "estado_nuevo_id");

            migrationBuilder.CreateIndex(
                name: "IX_historial_pedidos_pedido_empresa_id",
                table: "historial_pedidos",
                column: "pedido_empresa_id");

            migrationBuilder.CreateIndex(
                name: "IX_historial_pedidos_pedido_id",
                table: "historial_pedidos",
                column: "pedido_id");

            migrationBuilder.CreateIndex(
                name: "IX_historial_pedidos_usuario_cambio_id",
                table: "historial_pedidos",
                column: "usuario_cambio_id");

            migrationBuilder.CreateIndex(
                name: "IX_pedidos_estado_id",
                table: "pedidos",
                column: "estado_id");

            migrationBuilder.CreateIndex(
                name: "IX_pedidos_promocion_id",
                table: "pedidos",
                column: "promocion_id");

            migrationBuilder.CreateIndex(
                name: "IX_pedidos_usuario_id",
                table: "pedidos",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "uq_pedidos_numero_pedido",
                table: "pedidos",
                column: "numero_pedido",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_pedidos_detalles_almacen_id",
                table: "pedidos_detalles",
                column: "almacen_id");

            migrationBuilder.CreateIndex(
                name: "IX_pedidos_detalles_pedido_empresa_id",
                table: "pedidos_detalles",
                column: "pedido_empresa_id");

            migrationBuilder.CreateIndex(
                name: "ix_pedidos_detalles_variante_id",
                table: "pedidos_detalles",
                column: "variante_id");

            migrationBuilder.CreateIndex(
                name: "IX_pedidos_empresas_estado_id",
                table: "pedidos_empresas",
                column: "estado_id");

            migrationBuilder.CreateIndex(
                name: "IX_pedidos_empresas_promocion_tienda_id",
                table: "pedidos_empresas",
                column: "promocion_tienda_id");

            migrationBuilder.CreateIndex(
                name: "ix_pedidos_empresas_tienda_id",
                table: "pedidos_empresas",
                column: "tienda_id");

            migrationBuilder.CreateIndex(
                name: "uq_pedidos_empresas_pedido_tienda",
                table: "pedidos_empresas",
                columns: new[] { "pedido_id", "tienda_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_promociones_tienda_id",
                table: "promociones",
                column: "tienda_id");

            migrationBuilder.CreateIndex(
                name: "uq_promociones_codigo_cupon",
                table: "promociones",
                column: "codigo_cupon",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "historial_pedidos");

            migrationBuilder.DropTable(
                name: "pedidos_detalles");

            migrationBuilder.DropTable(
                name: "pedidos_empresas");

            migrationBuilder.DropTable(
                name: "pedidos");

            migrationBuilder.DropTable(
                name: "estados_pedidos");

            migrationBuilder.DropTable(
                name: "promociones");
        }
    }
}
