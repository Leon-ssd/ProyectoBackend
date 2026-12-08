using Backend.Modules.UsuariosSeguridad.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Modules.UsuariosSeguridad.Configurations;

public class RolPermisoConfiguration : IEntityTypeConfiguration<RolPermiso>
{
    public void Configure(EntityTypeBuilder<RolPermiso> builder)
    {
        builder.ToTable("roles_permisos");

        builder.HasKey(x => new { x.RolId, x.PermisoId })
            .HasName("pk_roles_permisos");

        builder.Property(x => x.RolId)
            .HasColumnName("rol_id");

        builder.Property(x => x.PermisoId)
            .HasColumnName("permiso_id");

        builder.HasOne(x => x.Rol)
            .WithMany(r => r.RolesPermisos)
            .HasForeignKey(x => x.RolId)
            .HasConstraintName("fk_roles_permisos_rol_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Permiso)
            .WithMany(p => p.RolesPermisos)
            .HasForeignKey(x => x.PermisoId)
            .HasConstraintName("fk_roles_permisos_permiso_id")
            .OnDelete(DeleteBehavior.Cascade);
    }
}
