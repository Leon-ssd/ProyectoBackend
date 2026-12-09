using Backend.Modules.InventarioCompra.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Modules.InventarioCompra.Configurations;

public class CarritoConfigurations : IEntityTypeConfiguration<Carrito>
{
    public void Configure(EntityTypeBuilder<Carrito> builder)
    {
        builder.ToTable("carritos", table =>
            table.HasCheckConstraint(
                "ck_carritos_estado",
                "estado IN ('ACTIVO', 'CONVERTIDO', 'ABANDONADO')"));

        builder.HasKey(x => x.CarritoId)
            .HasName("pk_carritos");

        builder.Property(x => x.CarritoId)
            .HasColumnName("carrito_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.UsuarioId)
            .HasColumnName("usuario_id");

        builder.Property(x => x.TokenSesion)
            .HasColumnName("token_sesion")
            .HasMaxLength(120)
            .IsRequired();

        builder.HasIndex(x => x.TokenSesion)
            .IsUnique()
            .HasDatabaseName("uq_carritos_token_sesion");

        builder.Property(x => x.Estado)
            .HasColumnName("estado")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.CreadoEn)
            .HasColumnName("creado_en")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(x => x.ActualizadoEn)
            .HasColumnName("actualizado_en")
            .IsRequired();

        builder.HasOne(x => x.Usuario)
            .WithMany()
            .HasForeignKey(x => x.UsuarioId)
            .HasConstraintName("fk_carritos_usuario_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Detalles)
            .WithOne(x => x.Carrito)
            .HasForeignKey(x => x.CarritoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}