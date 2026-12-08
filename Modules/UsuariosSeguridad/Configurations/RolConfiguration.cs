using Backend.Modules.UsuariosSeguridad.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Modules.UsuariosSeguridad.Configurations;

public class RolConfiguration : IEntityTypeConfiguration<Rol>
{
    public void Configure(EntityTypeBuilder<Rol> builder)
    {
        builder.ToTable("roles", t =>
        {
            t.HasCheckConstraint("ck_roles_ambito", "ambito IN ('PLATAFORMA', 'EMPRESA')");
        });

        builder.HasKey(x => x.RolId)
            .HasName("pk_roles");

        builder.Property(x => x.RolId)
            .HasColumnName("rol_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Nombre)
            .HasColumnName("nombre")
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(x => x.Nombre)
            .IsUnique()
            .HasDatabaseName("uq_roles_nombre");

        builder.Property(x => x.Ambito)
            .HasColumnName("ambito")
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.Descripcion)
            .HasColumnName("descripcion")
            .HasMaxLength(255)
            .IsRequired();
    }
}
