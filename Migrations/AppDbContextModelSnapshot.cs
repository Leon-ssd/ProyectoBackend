using System;
using Backend.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Backend.Migrations
{
    [DbContext(typeof(AppDbContext))]
    partial class AppDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.15")
                .HasAnnotation("Relational:MaxIdentifierLength", 63);

            NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

            modelBuilder.Entity("Backend.Modules.EmpresasTiendas.Entities.Almacen", b =>
                {
                    b.Property<long>("AlmacenId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("AlmacenId"));

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("boolean")
                        .HasDefaultValue(true);

                    b.Property<string>("CodigoAlmacen")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("character varying(30)");

                    b.Property<long>("DireccionId")
                        .HasColumnType("bigint");

                    b.Property<long>("EmpresaId")
                        .HasColumnType("bigint");

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("character varying(120)");

                    b.Property<long?>("SucursalId")
                        .HasColumnType("bigint");

                    b.HasKey("AlmacenId");

                    b.HasIndex("DireccionId");

                    b.HasIndex("SucursalId");

                    b.HasIndex("EmpresaId", "CodigoAlmacen")
                        .IsUnique();

                    b.ToTable("almacenes", (string)null);
                });

            modelBuilder.Entity("Backend.Modules.EmpresasTiendas.Entities.DocumentoEmpresa", b =>
                {
                    b.Property<long>("DocumentoId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("DocumentoId"));

                    b.Property<long>("EmpresaId")
                        .HasColumnType("bigint");

                    b.Property<string>("EstadoRevision")
                        .IsRequired()
                        .ValueGeneratedOnAdd()
                        .HasMaxLength(20)
                        .HasColumnType("character varying(20)")
                        .HasDefaultValue("PENDIENTE");

                    b.Property<string>("Observaciones")
                        .HasColumnType("text");

                    b.Property<long?>("RevisadoPor")
                        .HasColumnType("bigint");

                    b.Property<DateTime>("SubidoEn")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("timestamp with time zone")
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");

                    b.Property<string>("TipoDocumento")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("character varying(50)");

                    b.Property<string>("UrlArchivo")
                        .IsRequired()
                        .HasMaxLength(500)
                        .HasColumnType("character varying(500)");

                    b.HasKey("DocumentoId");

                    b.HasIndex("EmpresaId");

                    b.HasIndex("RevisadoPor");

                    b.ToTable("documentos_empresas", null, t =>
                        {
                            t.HasCheckConstraint("ck_documentos_empresas_estado_revision", "estado_revision IN ('PENDIENTE', 'APROBADO', 'RECHAZADO')");

                            t.HasCheckConstraint("ck_documentos_empresas_tipo_documento", "tipo_documento IN ('REGISTRO_FISCAL', 'ACTA_CONSTITUTIVA', 'IDENTIDAD_REP', 'CUENTA_BANCARIA')");
                        });
                });

            modelBuilder.Entity("Backend.Modules.EmpresasTiendas.Entities.Empresa", b =>
                {
                    b.Property<long>("EmpresaId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("EmpresaId"));

                    b.Property<DateTime>("CreadoEn")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("timestamp with time zone")
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");

                    b.Property<string>("EmailCorporativo")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("character varying(150)");

                    b.Property<string>("EstadoVerificacion")
                        .IsRequired()
                        .ValueGeneratedOnAdd()
                        .HasMaxLength(20)
                        .HasColumnType("character varying(20)")
                        .HasDefaultValue("PENDIENTE");

                    b.Property<string>("IdentificacionFiscal")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("character varying(30)");

                    b.Property<string>("NombreComercial")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("character varying(150)");

                    b.Property<string>("RazonSocial")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("character varying(200)");

                    b.Property<decimal>("TasaComisionBase")
                        .ValueGeneratedOnAdd()
                        .HasPrecision(5, 2)
                        .HasColumnType("numeric(5,2)")
                        .HasDefaultValue(10.00m);

                    b.Property<string>("TelefonoCorporativo")
                        .HasMaxLength(25)
                        .HasColumnType("character varying(25)");

                    b.HasKey("EmpresaId");

                    b.HasIndex("IdentificacionFiscal")
                        .IsUnique();

                    b.ToTable("empresas", null, t =>
                        {
                            t.HasCheckConstraint("ck_empresas_estado_verificacion", "estado_verificacion IN ('PENDIENTE', 'VERIFICADA', 'RECHAZADA', 'BLOQUEADA')");

                            t.HasCheckConstraint("ck_empresas_tasa_comision_base", "tasa_comision_base >= 0 AND tasa_comision_base <= 100");
                        });
                });

            modelBuilder.Entity("Backend.Modules.EmpresasTiendas.Entities.EmpresaUsuario", b =>
                {
                    b.Property<long>("EmpresaUsuarioId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("EmpresaUsuarioId"));

                    b.Property<bool>("Activo")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("boolean")
                        .HasDefaultValue(true);

                    b.Property<DateTime>("CreadoEn")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("timestamp with time zone")
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");

                    b.Property<long>("EmpresaId")
                        .HasColumnType("bigint");

                    b.Property<int>("RolId")
                        .HasColumnType("integer");

                    b.Property<long>("UsuarioId")
                        .HasColumnType("bigint");

                    b.HasKey("EmpresaUsuarioId");

                    b.HasIndex("RolId");

                    b.HasIndex("UsuarioId");

                    b.HasIndex("EmpresaId", "UsuarioId")
                        .IsUnique();

                    b.ToTable("empresas_usuarios", (string)null);
                });

            modelBuilder.Entity("Backend.Modules.EmpresasTiendas.Entities.Sucursal", b =>
                {
                    b.Property<long>("SucursalId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("SucursalId"));

                    b.Property<bool>("Activa")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("boolean")
                        .HasDefaultValue(true);

                    b.Property<string>("CodigoSucursal")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("character varying(30)");

                    b.Property<long>("DireccionId")
                        .HasColumnType("bigint");

                    b.Property<long>("EmpresaId")
                        .HasColumnType("bigint");

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("character varying(120)");

                    b.Property<string>("Telefono")
                        .HasMaxLength(25)
                        .HasColumnType("character varying(25)");

                    b.HasKey("SucursalId");

                    b.HasIndex("DireccionId");

                    b.HasIndex("EmpresaId", "CodigoSucursal")
                        .IsUnique();

                    b.ToTable("sucursales", (string)null);
                });

            modelBuilder.Entity("Backend.Modules.PedidosPromociones.Entities.EstadoPedido", b =>
                {
                    b.Property<short>("EstadoId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("smallint")
                        .HasColumnName("estado_id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<short>("EstadoId"));

                    b.Property<string>("Ambito")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("character varying(20)")
                        .HasColumnName("ambito");

                    b.Property<string>("Codigo")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("character varying(30)")
                        .HasColumnName("codigo");

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(60)
                        .HasColumnType("character varying(60)")
                        .HasColumnName("nombre");

                    b.Property<short>("OrdenSecuencia")
                        .HasColumnType("smallint")
                        .HasColumnName("orden_secuencia");

                    b.HasKey("EstadoId")
                        .HasName("pk_estados_pedidos");

                    b.HasIndex("Codigo")
                        .IsUnique()
                        .HasDatabaseName("uq_estados_pedidos_codigo");

                    b.ToTable("estados_pedidos", null, t =>
                        {
                            t.HasCheckConstraint("ck_estados_pedidos_ambito", "ambito IN ('GLOBAL', 'SUBPEDIDO', 'AMBOS')");
                        });
                });

            modelBuilder.Entity("Backend.Modules.PedidosPromociones.Entities.HistorialPedido", b =>
                {
                    b.Property<long>("HistorialId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("historial_id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("HistorialId"));

                    b.Property<string>("Comentario")
                        .HasMaxLength(500)
                        .HasColumnType("character varying(500)")
                        .HasColumnName("comentario");

                    b.Property<short?>("EstadoAnteriorId")
                        .HasColumnType("smallint")
                        .HasColumnName("estado_anterior_id");

                    b.Property<short>("EstadoNuevoId")
                        .HasColumnType("smallint")
                        .HasColumnName("estado_nuevo_id");

                    b.Property<DateTime>("FechaCambio")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("fecha_cambio")
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");

                    b.Property<long?>("PedidoEmpresaId")
                        .HasColumnType("bigint")
                        .HasColumnName("pedido_empresa_id");

                    b.Property<long>("PedidoId")
                        .HasColumnType("bigint")
                        .HasColumnName("pedido_id");

                    b.Property<long?>("UsuarioCambioId")
                        .HasColumnType("bigint")
                        .HasColumnName("usuario_cambio_id");

                    b.HasKey("HistorialId")
                        .HasName("pk_historial_pedidos");

                    b.HasIndex("EstadoAnteriorId");

                    b.HasIndex("EstadoNuevoId");

                    b.HasIndex("PedidoEmpresaId");

                    b.HasIndex("PedidoId");

                    b.HasIndex("UsuarioCambioId");

                    b.ToTable("historial_pedidos", (string)null);
                });

            modelBuilder.Entity("Backend.Modules.PedidosPromociones.Entities.Pedido", b =>
                {
                    b.Property<long>("PedidoId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("pedido_id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("PedidoId"));

                    b.Property<decimal>("CostoEnvioTotal")
                        .ValueGeneratedOnAdd()
                        .HasPrecision(12, 2)
                        .HasColumnType("numeric(12,2)")
                        .HasDefaultValue(0.00m)
                        .HasColumnName("costo_envio_total");

                    b.Property<DateTime>("CreadoEn")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("creado_en")
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");

                    b.Property<decimal>("DescuentoTotal")
                        .ValueGeneratedOnAdd()
                        .HasPrecision(12, 2)
                        .HasColumnType("numeric(12,2)")
                        .HasDefaultValue(0.00m)
                        .HasColumnName("descuento_total");

                    b.Property<string>("DireccionEnvio")
                        .IsRequired()
                        .HasColumnType("jsonb")
                        .HasColumnName("direccion_envio");

                    b.Property<short>("EstadoId")
                        .HasColumnType("smallint")
                        .HasColumnName("estado_id");

                    b.Property<decimal>("ImpuestosTotal")
                        .ValueGeneratedOnAdd()
                        .HasPrecision(12, 2)
                        .HasColumnType("numeric(12,2)")
                        .HasDefaultValue(0.00m)
                        .HasColumnName("impuestos_total");

                    b.Property<string>("Moneda")
                        .IsRequired()
                        .HasMaxLength(3)
                        .HasColumnType("char(3)")
                        .HasColumnName("moneda")
                        .IsFixedLength();

                    b.Property<string>("NumeroPedido")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("character varying(30)")
                        .HasColumnName("numero_pedido");

                    b.Property<long?>("PromocionId")
                        .HasColumnType("bigint")
                        .HasColumnName("promocion_id");

                    b.Property<decimal>("Subtotal")
                        .HasPrecision(12, 2)
                        .HasColumnType("numeric(12,2)")
                        .HasColumnName("subtotal");

                    b.Property<decimal>("TotalGeneral")
                        .HasPrecision(12, 2)
                        .HasColumnType("numeric(12,2)")
                        .HasColumnName("total_general");

                    b.Property<long>("UsuarioId")
                        .HasColumnType("bigint")
                        .HasColumnName("usuario_id");

                    b.HasKey("PedidoId")
                        .HasName("pk_pedidos");

                    b.HasIndex("EstadoId");

                    b.HasIndex("NumeroPedido")
                        .IsUnique()
                        .HasDatabaseName("uq_pedidos_numero_pedido");

                    b.HasIndex("PromocionId");

                    b.HasIndex("UsuarioId");

                    b.ToTable("pedidos", null, t =>
                        {
                            t.HasCheckConstraint("ck_pedidos_costo_envio_total", "costo_envio_total >= 0");

                            t.HasCheckConstraint("ck_pedidos_descuento_total", "descuento_total >= 0");

                            t.HasCheckConstraint("ck_pedidos_impuestos_total", "impuestos_total >= 0");

                            t.HasCheckConstraint("ck_pedidos_subtotal", "subtotal >= 0");

                            t.HasCheckConstraint("ck_pedidos_total_general", "total_general >= 0");
                        });
                });

            modelBuilder.Entity("Backend.Modules.PedidosPromociones.Entities.PedidoDetalle", b =>
                {
                    b.Property<long>("PedidoDetalleId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("pedido_detalle_id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("PedidoDetalleId"));

                    b.Property<long?>("AlmacenId")
                        .HasColumnType("bigint")
                        .HasColumnName("almacen_id");

                    b.Property<int>("Cantidad")
                        .HasColumnType("integer")
                        .HasColumnName("cantidad");

                    b.Property<decimal>("DescuentoLinea")
                        .ValueGeneratedOnAdd()
                        .HasPrecision(12, 2)
                        .HasColumnType("numeric(12,2)")
                        .HasDefaultValue(0.00m)
                        .HasColumnName("descuento_linea");

                    b.Property<decimal>("ImpuestoLinea")
                        .ValueGeneratedOnAdd()
                        .HasPrecision(12, 2)
                        .HasColumnType("numeric(12,2)")
                        .HasDefaultValue(0.00m)
                        .HasColumnName("impuesto_linea");

                    b.Property<string>("NombreProducto")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("character varying(200)")
                        .HasColumnName("nombre_producto");

                    b.Property<long>("PedidoEmpresaId")
                        .HasColumnType("bigint")
                        .HasColumnName("pedido_empresa_id");

                    b.Property<decimal>("PrecioUnitario")
                        .HasPrecision(12, 2)
                        .HasColumnType("numeric(12,2)")
                        .HasColumnName("precio_unitario");

                    b.Property<string>("Sku")
                        .IsRequired()
                        .HasMaxLength(60)
                        .HasColumnType("character varying(60)")
                        .HasColumnName("sku");

                    b.Property<decimal>("SubtotalLinea")
                        .HasPrecision(12, 2)
                        .HasColumnType("numeric(12,2)")
                        .HasColumnName("subtotal_linea");

                    b.Property<long>("VarianteId")
                        .HasColumnType("bigint")
                        .HasColumnName("variante_id");

                    b.HasKey("PedidoDetalleId")
                        .HasName("pk_pedidos_detalles");

                    b.HasIndex("AlmacenId")
                        .HasDatabaseName("ix_pedidos_detalles_almacen_id");

                    b.HasIndex("PedidoEmpresaId");

                    b.HasIndex("VarianteId")
                        .HasDatabaseName("ix_pedidos_detalles_variante_id");

                    b.ToTable("pedidos_detalles", null, t =>
                        {
                            t.HasCheckConstraint("ck_pedidos_detalles_cantidad", "cantidad > 0");

                            t.HasCheckConstraint("ck_pedidos_detalles_precio_unitario", "precio_unitario >= 0");
                        });
                });

            modelBuilder.Entity("Backend.Modules.PedidosPromociones.Entities.PedidoEmpresa", b =>
                {
                    b.Property<long>("PedidoEmpresaId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("pedido_empresa_id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("PedidoEmpresaId"));

                    b.Property<decimal>("CostoEnvio")
                        .ValueGeneratedOnAdd()
                        .HasPrecision(12, 2)
                        .HasColumnType("numeric(12,2)")
                        .HasDefaultValue(0.00m)
                        .HasColumnName("costo_envio");

                    b.Property<DateTime>("CreadoEn")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("creado_en")
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");

                    b.Property<decimal>("Descuento")
                        .ValueGeneratedOnAdd()
                        .HasPrecision(12, 2)
                        .HasColumnType("numeric(12,2)")
                        .HasDefaultValue(0.00m)
                        .HasColumnName("descuento");

                    b.Property<short>("EstadoId")
                        .HasColumnType("smallint")
                        .HasColumnName("estado_id");

                    b.Property<decimal>("Impuestos")
                        .ValueGeneratedOnAdd()
                        .HasPrecision(12, 2)
                        .HasColumnType("numeric(12,2)")
                        .HasDefaultValue(0.00m)
                        .HasColumnName("impuestos");

                    b.Property<decimal>("MontoComision")
                        .HasPrecision(12, 2)
                        .HasColumnType("numeric(12,2)")
                        .HasColumnName("monto_comision");

                    b.Property<decimal>("MontoNetoEmpresa")
                        .HasPrecision(12, 2)
                        .HasColumnType("numeric(12,2)")
                        .HasColumnName("monto_neto_empresa");

                    b.Property<long>("PedidoId")
                        .HasColumnType("bigint")
                        .HasColumnName("pedido_id");

                    b.Property<decimal>("PorcentajeComisionAplicado")
                        .HasPrecision(5, 2)
                        .HasColumnType("numeric(5,2)")
                        .HasColumnName("porcentaje_comision_aplicado");

                    b.Property<long?>("PromocionTiendaId")
                        .HasColumnType("bigint")
                        .HasColumnName("promocion_tienda_id");

                    b.Property<decimal>("Subtotal")
                        .HasPrecision(12, 2)
                        .HasColumnType("numeric(12,2)")
                        .HasColumnName("subtotal");

                    b.Property<long>("TiendaId")
                        .HasColumnType("bigint")
                        .HasColumnName("tienda_id");

                    b.Property<decimal>("TotalSubpedido")
                        .HasPrecision(12, 2)
                        .HasColumnType("numeric(12,2)")
                        .HasColumnName("total_subpedido");

                    b.HasKey("PedidoEmpresaId")
                        .HasName("pk_pedidos_empresas");

                    b.HasIndex("EstadoId");

                    b.HasIndex("PromocionTiendaId");

                    b.HasIndex("TiendaId")
                        .HasDatabaseName("ix_pedidos_empresas_tienda_id");

                    b.HasIndex("PedidoId", "TiendaId")
                        .IsUnique()
                        .HasDatabaseName("uq_pedidos_empresas_pedido_tienda");

                    b.ToTable("pedidos_empresas", (string)null);
                });

            modelBuilder.Entity("Backend.Modules.PedidosPromociones.Entities.Promocion", b =>
                {
                    b.Property<long>("PromocionId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("promocion_id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("PromocionId"));

                    b.Property<bool>("Activa")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("boolean")
                        .HasDefaultValue(true)
                        .HasColumnName("activa");

                    b.Property<string>("CodigoCupon")
                        .HasMaxLength(40)
                        .HasColumnType("character varying(40)")
                        .HasColumnName("codigo_cupon");

                    b.Property<DateTime>("FechaFin")
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("fecha_fin");

                    b.Property<DateTime>("FechaInicio")
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("fecha_inicio");

                    b.Property<decimal?>("MontoMinimoCompra")
                        .ValueGeneratedOnAdd()
                        .HasPrecision(12, 2)
                        .HasColumnType("numeric(12,2)")
                        .HasDefaultValue(0.00m)
                        .HasColumnName("monto_minimo_compra");

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(120)
                        .HasColumnType("character varying(120)")
                        .HasColumnName("nombre");

                    b.Property<long?>("TiendaId")
                        .HasColumnType("bigint")
                        .HasColumnName("tienda_id");

                    b.Property<string>("TipoDescuento")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("character varying(20)")
                        .HasColumnName("tipo_descuento");

                    b.Property<int>("UsosActuales")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("integer")
                        .HasDefaultValue(0)
                        .HasColumnName("usos_actuales");

                    b.Property<int?>("UsosMaximos")
                        .HasColumnType("integer")
                        .HasColumnName("usos_maximos");

                    b.Property<decimal>("ValorDescuento")
                        .HasPrecision(12, 2)
                        .HasColumnType("numeric(12,2)")
                        .HasColumnName("valor_descuento");

                    b.HasKey("PromocionId")
                        .HasName("pk_promociones");

                    b.HasIndex("CodigoCupon")
                        .IsUnique()
                        .HasDatabaseName("uq_promociones_codigo_cupon");

                    b.HasIndex("TiendaId")
                        .HasDatabaseName("ix_promociones_tienda_id");

                    b.ToTable("promociones", null, t =>
                        {
                            t.HasCheckConstraint("ck_promociones_fecha_fin", "fecha_fin > fecha_inicio");

                            t.HasCheckConstraint("ck_promociones_monto_minimo_compra", "monto_minimo_compra >= 0");

                            t.HasCheckConstraint("ck_promociones_tipo_descuento", "tipo_descuento IN ('PORCENTAJE', 'MONTO_FIJO', 'ENVIO_GRATIS')");

                            t.HasCheckConstraint("ck_promociones_valor_descuento", "valor_descuento >= 0");
                        });
                });

            modelBuilder.Entity("Backend.Modules.UsuariosSeguridad.Entities.Auditoria", b =>
                {
                    b.Property<long>("AuditoriaId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("auditoria_id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("AuditoriaId"));

                    b.Property<string>("Accion")
                        .IsRequired()
                        .HasMaxLength(15)
                        .HasColumnType("character varying(15)")
                        .HasColumnName("accion");

                    b.Property<string>("DatosAnteriores")
                        .HasColumnType("jsonb")
                        .HasColumnName("datos_anteriores");

                    b.Property<string>("DatosNuevos")
                        .HasColumnType("jsonb")
                        .HasColumnName("datos_nuevos");

                    b.Property<DateTime>("FechaEvento")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("fecha_evento")
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");

                    b.Property<string>("IpOrigen")
                        .HasMaxLength(45)
                        .HasColumnType("character varying(45)")
                        .HasColumnName("ip_origen");

                    b.Property<string>("RegistroId")
                        .IsRequired()
                        .HasMaxLength(60)
                        .HasColumnType("character varying(60)")
                        .HasColumnName("registro_id");

                    b.Property<string>("TablaAfectada")
                        .IsRequired()
                        .HasMaxLength(60)
                        .HasColumnType("character varying(60)")
                        .HasColumnName("tabla_afectada");

                    b.Property<string>("UserAgent")
                        .HasMaxLength(255)
                        .HasColumnType("character varying(255)")
                        .HasColumnName("user_agent");

                    b.Property<long?>("UsuarioId")
                        .HasColumnType("bigint")
                        .HasColumnName("usuario_id");

                    b.HasKey("AuditoriaId")
                        .HasName("pk_auditorias");

                    b.HasIndex("UsuarioId");

                    b.ToTable("auditorias", (string)null);
                });

            modelBuilder.Entity("Backend.Modules.UsuariosSeguridad.Entities.Direccion", b =>
                {
                    b.Property<long>("DireccionId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("direccion_id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("DireccionId"));

                    b.Property<string>("Alias")
                        .HasMaxLength(50)
                        .HasColumnType("character varying(50)")
                        .HasColumnName("alias");

                    b.Property<string>("Ciudad")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("character varying(100)")
                        .HasColumnName("ciudad");

                    b.Property<string>("CodigoPostal")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("character varying(20)")
                        .HasColumnName("codigo_postal");

                    b.Property<string>("DepartamentoEstado")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("character varying(100)")
                        .HasColumnName("departamento_estado");

                    b.Property<bool>("EsPrincipal")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("boolean")
                        .HasDefaultValue(false)
                        .HasColumnName("es_principal");

                    b.Property<decimal?>("Latitud")
                        .HasPrecision(9, 6)
                        .HasColumnType("numeric(9,6)")
                        .HasColumnName("latitud");

                    b.Property<string>("LineaDireccion1")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("character varying(200)")
                        .HasColumnName("linea_direccion_1");

                    b.Property<string>("LineaDireccion2")
                        .HasMaxLength(200)
                        .HasColumnType("character varying(200)")
                        .HasColumnName("linea_direccion_2");

                    b.Property<decimal?>("Longitud")
                        .HasPrecision(9, 6)
                        .HasColumnType("numeric(9,6)")
                        .HasColumnName("longitud");

                    b.Property<string>("PaisIso")
                        .IsRequired()
                        .HasMaxLength(2)
                        .HasColumnType("char(2)")
                        .HasColumnName("pais_iso")
                        .IsFixedLength();

                    b.Property<string>("Referencia")
                        .HasMaxLength(255)
                        .HasColumnType("character varying(255)")
                        .HasColumnName("referencia");

                    b.Property<long?>("UsuarioId")
                        .HasColumnType("bigint")
                        .HasColumnName("usuario_id");

                    b.HasKey("DireccionId")
                        .HasName("pk_direcciones");

                    b.HasIndex("UsuarioId");

                    b.ToTable("direcciones", (string)null);
                });

            modelBuilder.Entity("Backend.Modules.UsuariosSeguridad.Entities.Permiso", b =>
                {
                    b.Property<int>("PermisoId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("integer")
                        .HasColumnName("permiso_id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("PermisoId"));

                    b.Property<string>("Codigo")
                        .IsRequired()
                        .HasMaxLength(80)
                        .HasColumnType("character varying(80)")
                        .HasColumnName("codigo");

                    b.Property<string>("Descripcion")
                        .HasMaxLength(255)
                        .HasColumnType("character varying(255)")
                        .HasColumnName("descripcion");

                    b.Property<string>("Modulo")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("character varying(50)")
                        .HasColumnName("modulo");

                    b.HasKey("PermisoId")
                        .HasName("pk_permisos");

                    b.HasIndex("Codigo")
                        .IsUnique()
                        .HasDatabaseName("uq_permisos_codigo");

                    b.ToTable("permisos", (string)null);
                });

            modelBuilder.Entity("Backend.Modules.UsuariosSeguridad.Entities.Rol", b =>
                {
                    b.Property<int>("RolId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("integer")
                        .HasColumnName("rol_id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("RolId"));

                    b.Property<string>("Ambito")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("character varying(20)")
                        .HasColumnName("ambito");

                    b.Property<string>("Descripcion")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("character varying(255)")
                        .HasColumnName("descripcion");

                    b.Property<string>("Nombre")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("character varying(50)")
                        .HasColumnName("nombre");

                    b.HasKey("RolId")
                        .HasName("pk_roles");

                    b.HasIndex("Nombre")
                        .IsUnique()
                        .HasDatabaseName("uq_roles_nombre");

                    b.ToTable("roles", null, t =>
                        {
                            t.HasCheckConstraint("ck_roles_ambito", "ambito IN ('PLATAFORMA', 'EMPRESA')");
                        });
                });

            modelBuilder.Entity("Backend.Modules.UsuariosSeguridad.Entities.RolPermiso", b =>
                {
                    b.Property<int>("RolId")
                        .HasColumnType("integer")
                        .HasColumnName("rol_id");

                    b.Property<int>("PermisoId")
                        .HasColumnType("integer")
                        .HasColumnName("permiso_id");

                    b.HasKey("RolId", "PermisoId")
                        .HasName("pk_roles_permisos");

                    b.HasIndex("PermisoId");

                    b.ToTable("roles_permisos", (string)null);
                });

            modelBuilder.Entity("Backend.Modules.UsuariosSeguridad.Entities.Usuario", b =>
                {
                    b.Property<long>("UsuarioId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("bigint")
                        .HasColumnName("usuario_id");

                    NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<long>("UsuarioId"));

                    b.Property<DateTime>("ActualizadoEn")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("actualizado_en")
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");

                    b.Property<string>("Apellidos")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("character varying(100)")
                        .HasColumnName("apellidos");

                    b.Property<DateTime>("CreadoEn")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("creado_en")
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");

                    b.Property<string>("Email")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("character varying(150)")
                        .HasColumnName("email");

                    b.Property<bool>("EmailVerificado")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("boolean")
                        .HasDefaultValue(false)
                        .HasColumnName("email_verificado");

                    b.Property<string>("Estado")
                        .IsRequired()
                        .ValueGeneratedOnAdd()
                        .HasMaxLength(20)
                        .HasColumnType("character varying(20)")
                        .HasDefaultValue("ACTIVO")
                        .HasColumnName("estado");

                    b.Property<string>("Nombres")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("character varying(100)")
                        .HasColumnName("nombres");

                    b.Property<string>("PasswordHash")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("character varying(255)")
                        .HasColumnName("password_hash");

                    b.Property<string>("Telefono")
                        .HasMaxLength(25)
                        .HasColumnType("character varying(25)")
                        .HasColumnName("telefono");

                    b.Property<DateTime?>("UltimoAcceso")
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("ultimo_acceso");

                    b.HasKey("UsuarioId")
                        .HasName("pk_usuarios");

                    b.HasIndex("Email")
                        .IsUnique()
                        .HasDatabaseName("uq_usuarios_email");

                    b.ToTable("usuarios", null, t =>
                        {
                            t.HasCheckConstraint("ck_usuarios_estado", "estado IN ('ACTIVO', 'INACTIVO', 'SUSPENDIDO')");
                        });
                });

            modelBuilder.Entity("Backend.Modules.UsuariosSeguridad.Entities.UsuarioRol", b =>
                {
                    b.Property<long>("UsuarioId")
                        .HasColumnType("bigint")
                        .HasColumnName("usuario_id");

                    b.Property<int>("RolId")
                        .HasColumnType("integer")
                        .HasColumnName("rol_id");

                    b.Property<DateTime>("AsignadoEn")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("timestamp with time zone")
                        .HasColumnName("asignado_en")
                        .HasDefaultValueSql("CURRENT_TIMESTAMP");

                    b.HasKey("UsuarioId", "RolId")
                        .HasName("pk_usuarios_roles");

                    b.HasIndex("RolId");

                    b.ToTable("usuarios_roles", (string)null);
                });

            modelBuilder.Entity("Backend.Modules.EmpresasTiendas.Entities.Almacen", b =>
                {
                    b.HasOne("Backend.Modules.UsuariosSeguridad.Entities.Direccion", "Direccion")
                        .WithMany()
                        .HasForeignKey("DireccionId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("Backend.Modules.EmpresasTiendas.Entities.Empresa", "Empresa")
                        .WithMany("Almacenes")
                        .HasForeignKey("EmpresaId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("Backend.Modules.EmpresasTiendas.Entities.Sucursal", "Sucursal")
                        .WithMany("Almacenes")
                        .HasForeignKey("SucursalId")
                        .OnDelete(DeleteBehavior.SetNull);

                    b.Navigation("Direccion");

                    b.Navigation("Empresa");

                    b.Navigation("Sucursal");
                });

            modelBuilder.Entity("Backend.Modules.EmpresasTiendas.Entities.DocumentoEmpresa", b =>
                {
                    b.HasOne("Backend.Modules.EmpresasTiendas.Entities.Empresa", "Empresa")
                        .WithMany("DocumentosEmpresas")
                        .HasForeignKey("EmpresaId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("Backend.Modules.UsuariosSeguridad.Entities.Usuario", "Revisor")
                        .WithMany()
                        .HasForeignKey("RevisadoPor")
                        .OnDelete(DeleteBehavior.SetNull);

                    b.Navigation("Empresa");

                    b.Navigation("Revisor");
                });

            modelBuilder.Entity("Backend.Modules.EmpresasTiendas.Entities.EmpresaUsuario", b =>
                {
                    b.HasOne("Backend.Modules.EmpresasTiendas.Entities.Empresa", "Empresa")
                        .WithMany("EmpresasUsuarios")
                        .HasForeignKey("EmpresaId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("Backend.Modules.UsuariosSeguridad.Entities.Rol", "Rol")
                        .WithMany()
                        .HasForeignKey("RolId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("Backend.Modules.UsuariosSeguridad.Entities.Usuario", "Usuario")
                        .WithMany()
                        .HasForeignKey("UsuarioId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Empresa");

                    b.Navigation("Rol");

                    b.Navigation("Usuario");
                });

            modelBuilder.Entity("Backend.Modules.EmpresasTiendas.Entities.Sucursal", b =>
                {
                    b.HasOne("Backend.Modules.UsuariosSeguridad.Entities.Direccion", "Direccion")
                        .WithMany()
                        .HasForeignKey("DireccionId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("Backend.Modules.EmpresasTiendas.Entities.Empresa", "Empresa")
                        .WithMany("Sucursales")
                        .HasForeignKey("EmpresaId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Direccion");

                    b.Navigation("Empresa");
                });

            modelBuilder.Entity("Backend.Modules.PedidosPromociones.Entities.HistorialPedido", b =>
                {
                    b.HasOne("Backend.Modules.PedidosPromociones.Entities.EstadoPedido", "EstadoAnterior")
                        .WithMany("HistorialesEstadoAnterior")
                        .HasForeignKey("EstadoAnteriorId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .HasConstraintName("fk_historial_pedidos_estado_anterior_id");

                    b.HasOne("Backend.Modules.PedidosPromociones.Entities.EstadoPedido", "EstadoNuevo")
                        .WithMany("HistorialesEstadoNuevo")
                        .HasForeignKey("EstadoNuevoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_historial_pedidos_estado_nuevo_id");

                    b.HasOne("Backend.Modules.PedidosPromociones.Entities.PedidoEmpresa", "PedidoEmpresa")
                        .WithMany("HistorialPedidos")
                        .HasForeignKey("PedidoEmpresaId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .HasConstraintName("fk_historial_pedidos_pedido_empresa_id");

                    b.HasOne("Backend.Modules.PedidosPromociones.Entities.Pedido", "Pedido")
                        .WithMany("HistorialPedidos")
                        .HasForeignKey("PedidoId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_historial_pedidos_pedido_id");

                    b.HasOne("Backend.Modules.UsuariosSeguridad.Entities.Usuario", "UsuarioCambio")
                        .WithMany()
                        .HasForeignKey("UsuarioCambioId")
                        .OnDelete(DeleteBehavior.SetNull)
                        .HasConstraintName("fk_historial_pedidos_usuario_cambio_id");

                    b.Navigation("EstadoAnterior");

                    b.Navigation("EstadoNuevo");

                    b.Navigation("Pedido");

                    b.Navigation("PedidoEmpresa");

                    b.Navigation("UsuarioCambio");
                });

            modelBuilder.Entity("Backend.Modules.PedidosPromociones.Entities.Pedido", b =>
                {
                    b.HasOne("Backend.Modules.PedidosPromociones.Entities.EstadoPedido", "Estado")
                        .WithMany("Pedidos")
                        .HasForeignKey("EstadoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_pedidos_estado_id");

                    b.HasOne("Backend.Modules.PedidosPromociones.Entities.Promocion", "Promocion")
                        .WithMany("Pedidos")
                        .HasForeignKey("PromocionId")
                        .OnDelete(DeleteBehavior.SetNull)
                        .HasConstraintName("fk_pedidos_promocion_id");

                    b.HasOne("Backend.Modules.UsuariosSeguridad.Entities.Usuario", "Usuario")
                        .WithMany()
                        .HasForeignKey("UsuarioId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_pedidos_usuario_id");

                    b.Navigation("Estado");

                    b.Navigation("Promocion");

                    b.Navigation("Usuario");
                });

            modelBuilder.Entity("Backend.Modules.PedidosPromociones.Entities.PedidoDetalle", b =>
                {
                    b.HasOne("Backend.Modules.PedidosPromociones.Entities.PedidoEmpresa", "PedidoEmpresa")
                        .WithMany("Detalles")
                        .HasForeignKey("PedidoEmpresaId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_pedidos_detalles_pedido_empresa_id");

                    b.Navigation("PedidoEmpresa");
                });

            modelBuilder.Entity("Backend.Modules.PedidosPromociones.Entities.PedidoEmpresa", b =>
                {
                    b.HasOne("Backend.Modules.PedidosPromociones.Entities.EstadoPedido", "Estado")
                        .WithMany("PedidosEmpresas")
                        .HasForeignKey("EstadoId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired()
                        .HasConstraintName("fk_pedidos_empresas_estado_id");

                    b.HasOne("Backend.Modules.PedidosPromociones.Entities.Pedido", "Pedido")
                        .WithMany("PedidosEmpresas")
                        .HasForeignKey("PedidoId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_pedidos_empresas_pedido_id");

                    b.HasOne("Backend.Modules.PedidosPromociones.Entities.Promocion", "PromocionTienda")
                        .WithMany("PedidosEmpresas")
                        .HasForeignKey("PromocionTiendaId")
                        .OnDelete(DeleteBehavior.SetNull)
                        .HasConstraintName("fk_pedidos_empresas_promocion_tienda_id");

                    b.Navigation("Estado");

                    b.Navigation("Pedido");

                    b.Navigation("PromocionTienda");
                });

            modelBuilder.Entity("Backend.Modules.UsuariosSeguridad.Entities.Auditoria", b =>
                {
                    b.HasOne("Backend.Modules.UsuariosSeguridad.Entities.Usuario", "Usuario")
                        .WithMany("Auditorias")
                        .HasForeignKey("UsuarioId")
                        .OnDelete(DeleteBehavior.SetNull)
                        .HasConstraintName("fk_auditorias_usuario_id");

                    b.Navigation("Usuario");
                });

            modelBuilder.Entity("Backend.Modules.UsuariosSeguridad.Entities.Direccion", b =>
                {
                    b.HasOne("Backend.Modules.UsuariosSeguridad.Entities.Usuario", "Usuario")
                        .WithMany("Direcciones")
                        .HasForeignKey("UsuarioId")
                        .OnDelete(DeleteBehavior.SetNull)
                        .HasConstraintName("fk_direcciones_usuario_id");

                    b.Navigation("Usuario");
                });

            modelBuilder.Entity("Backend.Modules.UsuariosSeguridad.Entities.RolPermiso", b =>
                {
                    b.HasOne("Backend.Modules.UsuariosSeguridad.Entities.Permiso", "Permiso")
                        .WithMany("RolesPermisos")
                        .HasForeignKey("PermisoId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_roles_permisos_permiso_id");

                    b.HasOne("Backend.Modules.UsuariosSeguridad.Entities.Rol", "Rol")
                        .WithMany("RolesPermisos")
                        .HasForeignKey("RolId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_roles_permisos_rol_id");

                    b.Navigation("Permiso");

                    b.Navigation("Rol");
                });

            modelBuilder.Entity("Backend.Modules.UsuariosSeguridad.Entities.UsuarioRol", b =>
                {
                    b.HasOne("Backend.Modules.UsuariosSeguridad.Entities.Rol", "Rol")
                        .WithMany("UsuariosRoles")
                        .HasForeignKey("RolId")
                        .OnDelete(DeleteBehavior.NoAction)
                        .IsRequired()
                        .HasConstraintName("fk_usuarios_roles_rol_id");

                    b.HasOne("Backend.Modules.UsuariosSeguridad.Entities.Usuario", "Usuario")
                        .WithMany("UsuariosRoles")
                        .HasForeignKey("UsuarioId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_usuarios_roles_usuario_id");

                    b.Navigation("Rol");

                    b.Navigation("Usuario");
                });

            modelBuilder.Entity("Backend.Modules.EmpresasTiendas.Entities.Empresa", b =>
                {
                    b.Navigation("Almacenes");

                    b.Navigation("DocumentosEmpresas");

                    b.Navigation("EmpresasUsuarios");

                    b.Navigation("Sucursales");
                });

            modelBuilder.Entity("Backend.Modules.EmpresasTiendas.Entities.Sucursal", b =>
                {
                    b.Navigation("Almacenes");
                });

            modelBuilder.Entity("Backend.Modules.PedidosPromociones.Entities.EstadoPedido", b =>
                {
                    b.Navigation("HistorialesEstadoAnterior");

                    b.Navigation("HistorialesEstadoNuevo");

                    b.Navigation("Pedidos");

                    b.Navigation("PedidosEmpresas");
                });

            modelBuilder.Entity("Backend.Modules.PedidosPromociones.Entities.Pedido", b =>
                {
                    b.Navigation("HistorialPedidos");

                    b.Navigation("PedidosEmpresas");
                });

            modelBuilder.Entity("Backend.Modules.PedidosPromociones.Entities.PedidoEmpresa", b =>
                {
                    b.Navigation("Detalles");

                    b.Navigation("HistorialPedidos");
                });

            modelBuilder.Entity("Backend.Modules.PedidosPromociones.Entities.Promocion", b =>
                {
                    b.Navigation("Pedidos");

                    b.Navigation("PedidosEmpresas");
                });

            modelBuilder.Entity("Backend.Modules.UsuariosSeguridad.Entities.Permiso", b =>
                {
                    b.Navigation("RolesPermisos");
                });

            modelBuilder.Entity("Backend.Modules.UsuariosSeguridad.Entities.Rol", b =>
                {
                    b.Navigation("RolesPermisos");

                    b.Navigation("UsuariosRoles");
                });

            modelBuilder.Entity("Backend.Modules.UsuariosSeguridad.Entities.Usuario", b =>
                {
                    b.Navigation("Auditorias");

                    b.Navigation("Direcciones");

                    b.Navigation("UsuariosRoles");
                });
#pragma warning restore 612, 618
        }
    }
}