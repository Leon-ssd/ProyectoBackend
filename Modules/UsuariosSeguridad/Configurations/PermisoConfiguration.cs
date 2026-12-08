using Backend.Modules.UsuariosSeguridad.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Modules.UsuariosSeguridad.Configurations;

public class PermisoConfiguration : IEntityTypeConfiguration<Permiso>
{
    public void Configure(EntityTypeBuilder<Permiso> builder)
    {
        builder.ToTable("permisos");

        builder.HasKey(x => x.PermisoId)
            .HasName("pk_permisos");

        builder.Property(x => x.PermisoId)
            .HasColumnName("permiso_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Codigo)
            .HasColumnName("codigo")
            .HasMaxLength(80)
            .IsRequired();

        builder.HasIndex(x => x.Codigo)
            .IsUnique()
            .HasDatabaseName("uq_permisos_codigo");

        builder.Property(x => x.Modulo)
            .HasColumnName("modulo")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Descripcion)
            .HasColumnName("descripcion")
            .HasMaxLength(255);
    }
}
