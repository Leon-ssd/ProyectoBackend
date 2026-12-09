using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Backend.Modules.EmpresasTiendas.Entities;

namespace Backend.Modules.EmpresasTiendas.Configurations;

public class SucursalConfiguration : IEntityTypeConfiguration<Sucursal>
{
    public void Configure(EntityTypeBuilder<Sucursal> builder)
    {
        builder.ToTable("sucursales");
        builder.HasKey(s => s.SucursalId);

        // UQ(empresa_id, codigo_sucursal)
        builder.HasIndex(s => new { s.EmpresaId, s.CodigoSucursal }).IsUnique();

        builder.Property(s => s.Nombre).HasMaxLength(120).IsRequired();
        builder.Property(s => s.CodigoSucursal).HasMaxLength(30).IsRequired();
        builder.Property(s => s.Telefono).HasMaxLength(25);
        builder.Property(s => s.Activa).HasDefaultValue(true);

        builder.HasOne(s => s.Empresa)
            .WithMany(e => e.Sucursales)
            .HasForeignKey(s => s.EmpresaId)
            .OnDelete(DeleteBehavior.Cascade);

        // Direccion no tiene navegación inversa declarada: .WithMany() sin argumento
        builder.HasOne(s => s.Direccion)
            .WithMany()
            .HasForeignKey(s => s.DireccionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}