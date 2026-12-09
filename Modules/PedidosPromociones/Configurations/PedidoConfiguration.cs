using Backend.Modules.PedidosPromociones.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Modules.PedidosPromociones.Configurations;

public class PedidoConfiguration : IEntityTypeConfiguration<Pedido>
{
    public void Configure(EntityTypeBuilder<Pedido> builder)
    {
        builder.ToTable("pedidos", t =>
        {
            t.HasCheckConstraint("ck_pedidos_subtotal", "subtotal >= 0");
            t.HasCheckConstraint("ck_pedidos_descuento_total", "descuento_total >= 0");
            t.HasCheckConstraint("ck_pedidos_costo_envio_total", "costo_envio_total >= 0");
            t.HasCheckConstraint("ck_pedidos_impuestos_total", "impuestos_total >= 0");
            t.HasCheckConstraint("ck_pedidos_total_general", "total_general >= 0");
        });

        builder.HasKey(x => x.PedidoId)
            .HasName("pk_pedidos");

        builder.Property(x => x.PedidoId)
            .HasColumnName("pedido_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.NumeroPedido)
            .HasColumnName("numero_pedido")
            .HasMaxLength(30)
            .IsRequired();

        builder.HasIndex(x => x.NumeroPedido)
            .IsUnique()
            .HasDatabaseName("uq_pedidos_numero_pedido");

        builder.Property(x => x.UsuarioId)
            .HasColumnName("usuario_id")
            .IsRequired();

        builder.Property(x => x.EstadoId)
            .HasColumnName("estado_id")
            .IsRequired();

        builder.Property(x => x.PromocionId)
            .HasColumnName("promocion_id");

        builder.Property(x => x.DireccionEnvio)
            .HasColumnName("direccion_envio")
            .HasColumnType("jsonb")
            .IsRequired();

        builder.Property(x => x.Moneda)
            .HasColumnName("moneda")
            .HasColumnType("char(3)")
            .IsFixedLength()
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(x => x.Subtotal)
            .HasColumnName("subtotal")
            .HasPrecision(12, 2)
            .IsRequired();

        builder.Property(x => x.DescuentoTotal)
            .HasColumnName("descuento_total")
            .HasPrecision(12, 2)
            .IsRequired()
            .HasDefaultValue(0.00m);

        builder.Property(x => x.CostoEnvioTotal)
            .HasColumnName("costo_envio_total")
            .HasPrecision(12, 2)
            .IsRequired()
            .HasDefaultValue(0.00m);

        builder.Property(x => x.ImpuestosTotal)
            .HasColumnName("impuestos_total")
            .HasPrecision(12, 2)
            .IsRequired()
            .HasDefaultValue(0.00m);

        builder.Property(x => x.TotalGeneral)
            .HasColumnName("total_general")
            .HasPrecision(12, 2)
            .IsRequired();

        builder.Property(x => x.CreadoEn)
            .HasColumnName("creado_en")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasOne(x => x.Usuario)
            .WithMany()
            .HasForeignKey(x => x.UsuarioId)
            .HasConstraintName("fk_pedidos_usuario_id")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Estado)
            .WithMany(e => e.Pedidos)
            .HasForeignKey(x => x.EstadoId)
            .HasConstraintName("fk_pedidos_estado_id")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Promocion)
            .WithMany(p => p.Pedidos)
            .HasForeignKey(x => x.PromocionId)
            .HasConstraintName("fk_pedidos_promocion_id")
            .OnDelete(DeleteBehavior.SetNull);
    }
}
