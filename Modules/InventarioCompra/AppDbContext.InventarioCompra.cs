using Backend.Modules.InventarioCompra.Entities;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public partial class AppDbContext
{
    public DbSet<Carrito> Carritos => Set<Carrito>();
    public DbSet<CarritoDetalle> CarritosDetalles => Set<CarritoDetalle>();
    public DbSet<ListaDeseo> ListasDeseos => Set<ListaDeseo>();
    public DbSet<Inventario> Inventarios => Set<Inventario>();
    public DbSet<MovimientoInventario> MovimientosInventario => Set<MovimientoInventario>();
}
