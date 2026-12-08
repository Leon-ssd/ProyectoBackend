using Backend.Modules.UsuariosSeguridad.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Modules.UsuariosSeguridad.Configurations;

public class AuditoriaConfiguration : IEntityTypeConfiguration<Auditoria>
{
    public void Configure(EntityTypeBuilder<Auditoria> builder)
    {
        builder.ToTable("auditorias");

        builder.HasKey(x => x.AuditoriaId)
            .HasName("pk_auditorias");

        builder.Property(x => x.AuditoriaId)
            .HasColumnName("auditoria_id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.UsuarioId)
            .HasColumnName("usuario_id");

        builder.Property(x => x.TablaAfectada)
            .HasColumnName("tabla_afectada")
            .HasMaxLength(60)
            .IsRequired();

        builder.Property(x => x.RegistroId)
            .HasColumnName("registro_id")
            .HasMaxLength(60)
            .IsRequired();

        builder.Property(x => x.Accion)
            .HasColumnName("accion")
            .HasMaxLength(15)
            .IsRequired();

        builder.Property(x => x.DatosAnteriores)
            .HasColumnName("datos_anteriores")
            .HasColumnType("jsonb");

        builder.Property(x => x.DatosNuevos)
            .HasColumnName("datos_nuevos")
            .HasColumnType("jsonb");

        builder.Property(x => x.IpOrigen)
            .HasColumnName("ip_origen")
            .HasMaxLength(45);

        builder.Property(x => x.UserAgent)
            .HasColumnName("user_agent")
            .HasMaxLength(255);

        builder.Property(x => x.FechaEvento)
            .HasColumnName("fecha_evento")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasOne(x => x.Usuario)
            .WithMany(u => u.Auditorias)
            .HasForeignKey(x => x.UsuarioId)
            .HasConstraintName("fk_auditorias_usuario_id")
            .OnDelete(DeleteBehavior.SetNull);
    }
}
