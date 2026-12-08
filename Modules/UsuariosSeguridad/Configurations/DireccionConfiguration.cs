using Backend.Modules.UsuariosSeguridad.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Modules.UsuariosSeguridad.Configurations;

public class DireccionConfiguration : IEntityTypeConfiguration<Direccion>
{
    public void Configure(EntityTypeBuilder<Direccion> builder)
    {
        builder.ToTable("direcciones");

        builder.HasKey(x => x.DireccionId)
            .HasName("pk_direcciones");

        builder.Property(x => x.DireccionId)
            .HasColumnName("direccion_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.UsuarioId)
            .HasColumnName("usuario_id");

        builder.Property(x => x.Alias)
            .HasColumnName("alias")
            .HasMaxLength(50);

        builder.Property(x => x.PaisIso)
            .HasColumnName("pais_iso")
            .HasColumnType("char(2)")
            .IsFixedLength()
            .HasMaxLength(2)
            .IsRequired();

        builder.Property(x => x.DepartamentoEstado)
            .HasColumnName("departamento_estado")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Ciudad)
            .HasColumnName("ciudad")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.CodigoPostal)
            .HasColumnName("codigo_postal")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.LineaDireccion1)
            .HasColumnName("linea_direccion_1")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.LineaDireccion2)
            .HasColumnName("linea_direccion_2")
            .HasMaxLength(200);

        builder.Property(x => x.Referencia)
            .HasColumnName("referencia")
            .HasMaxLength(255);

        builder.Property(x => x.Latitud)
            .HasColumnName("latitud")
            .HasPrecision(9, 6);

        builder.Property(x => x.Longitud)
            .HasColumnName("longitud")
            .HasPrecision(9, 6);

        builder.Property(x => x.EsPrincipal)
            .HasColumnName("es_principal")
            .IsRequired()
            .HasDefaultValue(false);

        builder.HasOne(x => x.Usuario)
            .WithMany(u => u.Direcciones)
            .HasForeignKey(x => x.UsuarioId)
            .HasConstraintName("fk_direcciones_usuario_id")
            .OnDelete(DeleteBehavior.SetNull);
    }
}
