using Backend.Modules.PedidosPromociones.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Modules.PedidosPromociones.Configurations;

public class EstadoPedidoConfiguration : IEntityTypeConfiguration<EstadoPedido>
{
    public void Configure(EntityTypeBuilder<EstadoPedido> builder)
    {
        builder.ToTable("estados_pedidos", t =>
        {
            t.HasCheckConstraint("ck_estados_pedidos_ambito", "ambito IN ('GLOBAL', 'SUBPEDIDO', 'AMBOS')");
        });

        builder.HasKey(x => x.EstadoId)
            .HasName("pk_estados_pedidos");

        builder.Property(x => x.EstadoId)
            .HasColumnName("estado_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Codigo)
            .HasColumnName("codigo")
            .HasMaxLength(30)
            .IsRequired();

        builder.HasIndex(x => x.Codigo)
            .IsUnique()
            .HasDatabaseName("uq_estados_pedidos_codigo");

        builder.Property(x => x.Nombre)
            .HasColumnName("nombre")
            .HasMaxLength(60)
            .IsRequired();

        builder.Property(x => x.Ambito)
            .HasColumnName("ambito")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.OrdenSecuencia)
            .HasColumnName("orden_secuencia")
            .IsRequired();
    }
}
