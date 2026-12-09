using Backend.Modules.PedidosPromociones.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Modules.PedidosPromociones.Configurations;

public class PedidoDetalleConfiguration : IEntityTypeConfiguration<PedidoDetalle>
{
    public void Configure(EntityTypeBuilder<PedidoDetalle> builder)
    {
        builder.ToTable("pedidos_detalles", t =>
        {
            t.HasCheckConstraint("ck_pedidos_detalles_cantidad", "cantidad > 0");
            t.HasCheckConstraint("ck_pedidos_detalles_precio_unitario", "precio_unitario >= 0");
        });

        builder.HasKey(x => x.PedidoDetalleId)
            .HasName("pk_pedidos_detalles");

        builder.Property(x => x.PedidoDetalleId)
            .HasColumnName("pedido_detalle_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.PedidoEmpresaId)
            .HasColumnName("pedido_empresa_id")
            .IsRequired();

        // TODO: Agregar FK hacia productos_variantes(variante_id) ON DELETE RESTRICT cuando se integre Módulo 3 (Catalogo)
        builder.Property(x => x.VarianteId)
            .HasColumnName("variante_id")
            .IsRequired();

        builder.HasIndex(x => x.VarianteId)
            .HasDatabaseName("ix_pedidos_detalles_variante_id");

        // TODO: Agregar FK hacia almacenes(almacen_id) ON DELETE SET NULL cuando se integre Módulo 2 (EmpresasTiendas)
        builder.Property(x => x.AlmacenId)
            .HasColumnName("almacen_id");

        builder.HasIndex(x => x.AlmacenId)
            .HasDatabaseName("ix_pedidos_detalles_almacen_id");

        builder.Property(x => x.NombreProducto)
            .HasColumnName("nombre_producto")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Sku)
            .HasColumnName("sku")
            .HasMaxLength(60)
            .IsRequired();

        builder.Property(x => x.Cantidad)
            .HasColumnName("cantidad")
            .IsRequired();

        builder.Property(x => x.PrecioUnitario)
            .HasColumnName("precio_unitario")
            .HasPrecision(12, 2)
            .IsRequired();

        builder.Property(x => x.DescuentoLinea)
            .HasColumnName("descuento_linea")
            .HasPrecision(12, 2)
            .IsRequired()
            .HasDefaultValue(0.00m);

        builder.Property(x => x.ImpuestoLinea)
            .HasColumnName("impuesto_linea")
            .HasPrecision(12, 2)
            .IsRequired()
            .HasDefaultValue(0.00m);

        builder.Property(x => x.SubtotalLinea)
            .HasColumnName("subtotal_linea")
            .HasPrecision(12, 2)
            .IsRequired();

        builder.HasOne(x => x.PedidoEmpresa)
            .WithMany(pe => pe.Detalles)
            .HasForeignKey(x => x.PedidoEmpresaId)
            .HasConstraintName("fk_pedidos_detalles_pedido_empresa_id")
            .OnDelete(DeleteBehavior.Cascade);
    }
}
