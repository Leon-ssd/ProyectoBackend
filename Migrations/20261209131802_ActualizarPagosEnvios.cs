using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class ActualizarPagosEnvios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "auditoria",
                columns: table => new
                {
                    auditoria_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    usuario_id = table.Column<long>(type: "bigint", nullable: true),
                    tabla_afectada = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    registro_id = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    accion = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    datos_anteriores = table.Column<string>(type: "jsonb", nullable: true),
                    datos_nuevos = table.Column<string>(type: "jsonb", nullable: true),
                    ip_origen = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: true),
                    user_agent = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    fecha_evento = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_auditoria", x => x.auditoria_id);
                    table.CheckConstraint("CK_auditoria_accion", "accion IN ('INSERT', 'UPDATE', 'DELETE')");
                    table.ForeignKey(
                        name: "FK_auditoria_usuarios_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "usuarios",
                        principalColumn: "usuario_id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "carritos",
                columns: table => new
                {
                    carrito_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    usuario_id = table.Column<long>(type: "bigint", nullable: true),
                    token_sesion = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    actualizado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_carritos", x => x.carrito_id);
                    table.CheckConstraint("ck_carritos_estado", "estado IN ('ACTIVO', 'CONVERTIDO', 'ABANDONADO')");
                    table.ForeignKey(
                        name: "fk_carritos_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "usuarios",
                        principalColumn: "usuario_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "envios",
                columns: table => new
                {
                    envio_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    pedido_empresa_id = table.Column<long>(type: "bigint", nullable: false),
                    almacen_origen_id = table.Column<long>(type: "bigint", nullable: true),
                    transportadora = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    numero_guia = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    url_rastreo = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    costo_envio = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false, defaultValue: 0.00m),
                    estado_envio = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "PENDIENTE"),
                    fecha_despacho = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    fecha_estimada_entrega = table.Column<DateOnly>(type: "date", nullable: true),
                    fecha_entrega_real = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_envios", x => x.envio_id);
                    table.CheckConstraint("CK_envios_costo_envio", "costo_envio >= 0");
                    table.CheckConstraint("CK_envios_estado_envio", "estado_envio IN ('PENDIENTE', 'ETIQUETA_CREADA', 'EN_TRANSITO', 'ENTREGADO', 'DEVUELTO')");
                    table.ForeignKey(
                        name: "FK_envios_almacenes_almacen_origen_id",
                        column: x => x.almacen_origen_id,
                        principalTable: "almacenes",
                        principalColumn: "almacen_id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "listas_deseos",
                columns: table => new
                {
                    lista_deseo_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    usuario_id = table.Column<long>(type: "bigint", nullable: false),
                    variante_id = table.Column<long>(type: "bigint", nullable: false),
                    creado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_listas_deseos", x => x.lista_deseo_id);
                    table.ForeignKey(
                        name: "fk_listas_deseos_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "usuarios",
                        principalColumn: "usuario_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "metodos_pago",
                columns: table => new
                {
                    metodo_pago_id = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    nombre = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    proveedor = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_metodos_pago", x => x.metodo_pago_id);
                });

            migrationBuilder.CreateTable(
                name: "carritos_detalles",
                columns: table => new
                {
                    carrito_detalle_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    carrito_id = table.Column<long>(type: "bigint", nullable: false),
                    variante_id = table.Column<long>(type: "bigint", nullable: false),
                    cantidad = table.Column<int>(type: "integer", nullable: false),
                    agregado_en = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_carritos_detalles", x => x.carrito_detalle_id);
                    table.CheckConstraint("ck_carritos_detalles_cantidad", "cantidad > 0");
                    table.ForeignKey(
                        name: "fk_carritos_detalles_carrito_id",
                        column: x => x.carrito_id,
                        principalTable: "carritos",
                        principalColumn: "carrito_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "seguimiento_envios",
                columns: table => new
                {
                    seguimiento_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    envio_id = table.Column<long>(type: "bigint", nullable: false),
                    estado = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ubicacion = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    descripcion = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    fecha_evento = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_seguimiento_envios", x => x.seguimiento_id);
                    table.ForeignKey(
                        name: "FK_seguimiento_envios_envios_envio_id",
                        column: x => x.envio_id,
                        principalTable: "envios",
                        principalColumn: "envio_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "pagos",
                columns: table => new
                {
                    pago_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    pedido_id = table.Column<long>(type: "bigint", nullable: false),
                    metodo_pago_id = table.Column<short>(type: "smallint", nullable: false),
                    transaccion_externa_id = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    monto = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    moneda = table.Column<string>(type: "char(3)", nullable: false),
                    estado_pago = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "PENDIENTE"),
                    respuesta_pasarela = table.Column<string>(type: "jsonb", nullable: true),
                    fecha_pago = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pagos", x => x.pago_id);
                    table.CheckConstraint("CK_pagos_estado_pago", "estado_pago IN ('PENDIENTE', 'AUTORIZADO', 'CAPTURADO', 'FALLIDO', 'REEMBOLSADO')");
                    table.CheckConstraint("CK_pagos_monto", "monto > 0");
                    table.ForeignKey(
                        name: "FK_pagos_metodos_pago_metodo_pago_id",
                        column: x => x.metodo_pago_id,
                        principalTable: "metodos_pago",
                        principalColumn: "metodo_pago_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_pagos_pedidos_pedido_id",
                        column: x => x.pedido_id,
                        principalTable: "pedidos",
                        principalColumn: "pedido_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_auditoria_usuario_id",
                table: "auditoria",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_carritos_usuario_id",
                table: "carritos",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "uq_carritos_token_sesion",
                table: "carritos",
                column: "token_sesion",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_carritos_detalles_carrito_variante",
                table: "carritos_detalles",
                columns: new[] { "carrito_id", "variante_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_envios_almacen_origen_id",
                table: "envios",
                column: "almacen_origen_id");

            migrationBuilder.CreateIndex(
                name: "uq_listas_deseos_usuario_variante",
                table: "listas_deseos",
                columns: new[] { "usuario_id", "variante_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_metodos_pago_codigo",
                table: "metodos_pago",
                column: "codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_pagos_metodo_pago_id",
                table: "pagos",
                column: "metodo_pago_id");

            migrationBuilder.CreateIndex(
                name: "IX_pagos_pedido_id",
                table: "pagos",
                column: "pedido_id");

            migrationBuilder.CreateIndex(
                name: "IX_pagos_transaccion_externa_id",
                table: "pagos",
                column: "transaccion_externa_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_seguimiento_envios_envio_id",
                table: "seguimiento_envios",
                column: "envio_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "auditoria");

            migrationBuilder.DropTable(
                name: "carritos_detalles");

            migrationBuilder.DropTable(
                name: "listas_deseos");

            migrationBuilder.DropTable(
                name: "pagos");

            migrationBuilder.DropTable(
                name: "seguimiento_envios");

            migrationBuilder.DropTable(
                name: "carritos");

            migrationBuilder.DropTable(
                name: "metodos_pago");

            migrationBuilder.DropTable(
                name: "envios");
        }
    }
}
