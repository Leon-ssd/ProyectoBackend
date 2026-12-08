using Backend.Modules.UsuariosSeguridad.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Modules.UsuariosSeguridad.Configurations;

public class UsuarioRolConfiguration : IEntityTypeConfiguration<UsuarioRol>
{
    public void Configure(EntityTypeBuilder<UsuarioRol> builder)
    {
        builder.ToTable("usuarios_roles");

        builder.HasKey(x => new { x.UsuarioId, x.RolId })
            .HasName("pk_usuarios_roles");

        builder.Property(x => x.UsuarioId)
            .HasColumnName("usuario_id");

        builder.Property(x => x.RolId)
            .HasColumnName("rol_id");

        builder.Property(x => x.AsignadoEn)
            .HasColumnName("asignado_en")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasOne(x => x.Usuario)
            .WithMany(u => u.UsuariosRoles)
            .HasForeignKey(x => x.UsuarioId)
            .HasConstraintName("fk_usuarios_roles_usuario_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Rol)
            .WithMany(r => r.UsuariosRoles)
            .HasForeignKey(x => x.RolId)
            .HasConstraintName("fk_usuarios_roles_rol_id")
            .OnDelete(DeleteBehavior.NoAction);
    }
}
