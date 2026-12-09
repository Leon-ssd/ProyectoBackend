
using Backend.Modules.PagosEnvios.Entities;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public partial class AppDbContext
{
    public DbSet<MetodoPago> MetodosPago => Set<MetodoPago>();
    public DbSet<Pago> Pagos => Set<Pago>();
    public DbSet<Envio> Envios => Set<Envio>();
    public DbSet<SeguimientoEnvio> SeguimientosEnvios => Set<SeguimientoEnvio>();
}
