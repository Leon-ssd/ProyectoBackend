using Backend.Modules.UsuariosSeguridad.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Modules.UsuariosSeguridad.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("usuarios", t =>
        {
            t.HasCheckConstraint("ck_usuarios_estado", "estado IN ('ACTIVO', 'INACTIVO', 'SUSPENDIDO')");
        });

        builder.HasKey(x => x.UsuarioId)
            .HasName("pk_usuarios");

        builder.Property(x => x.UsuarioId)
            .HasColumnName("usuario_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Email)
            .HasColumnName("email")
            .HasMaxLength(150)
            .IsRequired();

        builder.HasIndex(x => x.Email)
            .IsUnique()
            .HasDatabaseName("uq_usuarios_email");

        builder.Property(x => x.PasswordHash)
            .HasColumnName("password_hash")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(x => x.Nombres)
            .HasColumnName("nombres")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Apellidos)
            .HasColumnName("apellidos")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Telefono)
            .HasColumnName("telefono")
            .HasMaxLength(25);

        builder.Property(x => x.Estado)
            .HasColumnName("estado")
            .HasMaxLength(20)
            .IsRequired()
            .HasDefaultValue("ACTIVO");

        builder.Property(x => x.EmailVerificado)
            .HasColumnName("email_verificado")
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(x => x.UltimoAcceso)
            .HasColumnName("ultimo_acceso");

        builder.Property(x => x.CreadoEn)
            .HasColumnName("creado_en")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(x => x.ActualizadoEn)
            .HasColumnName("actualizado_en")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
    }
}
