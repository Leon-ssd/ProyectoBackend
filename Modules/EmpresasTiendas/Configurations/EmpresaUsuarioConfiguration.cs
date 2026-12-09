using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Backend.Modules.EmpresasTiendas.Entities;

namespace Backend.Modules.EmpresasTiendas.Configurations;

public class EmpresaUsuarioConfiguration : IEntityTypeConfiguration<EmpresaUsuario>
{
    public void Configure(EntityTypeBuilder<EmpresaUsuario> builder)
    {
        builder.ToTable("empresas_usuarios");
        builder.HasKey(eu => eu.EmpresaUsuarioId);

        // UQ(empresa_id, usuario_id)
        builder.HasIndex(eu => new { eu.EmpresaId, eu.UsuarioId }).IsUnique();

        builder.Property(eu => eu.Activo).HasDefaultValue(true);
        builder.Property(eu => eu.CreadoEn).HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasOne(eu => eu.Empresa)
            .WithMany(e => e.EmpresasUsuarios)
            .HasForeignKey(eu => eu.EmpresaId)
            .OnDelete(DeleteBehavior.Cascade);

        // Usuario y Rol no tienen navegación inversa declarada: .WithMany() sin argumento
        builder.HasOne(eu => eu.Usuario)
            .WithMany()
            .HasForeignKey(eu => eu.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(eu => eu.Rol)
            .WithMany()
            .HasForeignKey(eu => eu.RolId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}