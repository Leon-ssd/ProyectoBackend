using Backend.Modules.PedidosPromociones.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Modules.PedidosPromociones.Configurations;

public class HistorialPedidoConfiguration : IEntityTypeConfiguration<HistorialPedido>
{
    public void Configure(EntityTypeBuilder<HistorialPedido> builder)
    {
        builder.ToTable("historial_pedidos");

        builder.HasKey(x => x.HistorialId)
            .HasName("pk_historial_pedidos");

        builder.Property(x => x.HistorialId)
            .HasColumnName("historial_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.PedidoId)
            .HasColumnName("pedido_id")
            .IsRequired();

        builder.Property(x => x.PedidoEmpresaId)
            .HasColumnName("pedido_empresa_id");

        builder.Property(x => x.EstadoAnteriorId)
            .HasColumnName("estado_anterior_id");

        builder.Property(x => x.EstadoNuevoId)
            .HasColumnName("estado_nuevo_id")
            .IsRequired();

        builder.Property(x => x.UsuarioCambioId)
            .HasColumnName("usuario_cambio_id");

        builder.Property(x => x.Comentario)
            .HasColumnName("comentario")
            .HasMaxLength(500);

        builder.Property(x => x.FechaCambio)
            .HasColumnName("fecha_cambio")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasOne(x => x.Pedido)
            .WithMany(p => p.HistorialPedidos)
            .HasForeignKey(x => x.PedidoId)
            .HasConstraintName("fk_historial_pedidos_pedido_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.PedidoEmpresa)
            .WithMany(pe => pe.HistorialPedidos)
            .HasForeignKey(x => x.PedidoEmpresaId)
            .HasConstraintName("fk_historial_pedidos_pedido_empresa_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.EstadoAnterior)
            .WithMany(e => e.HistorialesEstadoAnterior)
            .HasForeignKey(x => x.EstadoAnteriorId)
            .HasConstraintName("fk_historial_pedidos_estado_anterior_id")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.EstadoNuevo)
            .WithMany(e => e.HistorialesEstadoNuevo)
            .HasForeignKey(x => x.EstadoNuevoId)
            .HasConstraintName("fk_historial_pedidos_estado_nuevo_id")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.UsuarioCambio)
            .WithMany()
            .HasForeignKey(x => x.UsuarioCambioId)
            .HasConstraintName("fk_historial_pedidos_usuario_cambio_id")
            .OnDelete(DeleteBehavior.SetNull);
    }
}
