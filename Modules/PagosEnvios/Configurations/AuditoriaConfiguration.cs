using AuditoriaPagosEnvios = Backend.Modules.PagosEnvios.Entities.Auditoria;
using Backend.Modules.UsuariosSeguridad.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Modules.PagosEnvios.Configurations;

public class AuditoriaConfiguration : IEntityTypeConfiguration<AuditoriaPagosEnvios>
{
    public void Configure(EntityTypeBuilder<AuditoriaPagosEnvios> builder)
    {
        builder.ToTable("auditoria", table =>
        {
            table.HasCheckConstraint(
                "CK_auditoria_accion",
                "accion IN ('INSERT', 'UPDATE', 'DELETE')");
        });

        builder.HasKey(a => a.AuditoriaId);

        builder.Property(a => a.AuditoriaId)
            .HasColumnName("auditoria_id")
            .ValueGeneratedOnAdd();

        builder.Property(a => a.UsuarioId)
            .HasColumnName("usuario_id");

        builder.Property(a => a.TablaAfectada)
            .HasColumnName("tabla_afectada")
            .HasMaxLength(60)
            .IsRequired();

        builder.Property(a => a.RegistroId)
            .HasColumnName("registro_id")
            .HasMaxLength(60)
            .IsRequired();

        builder.Property(a => a.Accion)
            .HasColumnName("accion")
            .HasMaxLength(15)
            .IsRequired();

        builder.Property(a => a.DatosAnteriores)
            .HasColumnName("datos_anteriores")
            .HasColumnType("jsonb");

        builder.Property(a => a.DatosNuevos)
            .HasColumnName("datos_nuevos")
            .HasColumnType("jsonb");

        builder.Property(a => a.IpOrigen)
            .HasColumnName("ip_origen")
            .HasMaxLength(45);

        builder.Property(a => a.UserAgent)
            .HasColumnName("user_agent")
            .HasMaxLength(255);

        builder.Property(a => a.FechaEvento)
            .HasColumnName("fecha_evento")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();

        builder.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(a => a.UsuarioId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}