using Backend.Modules.PedidosPromociones.Entities;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public partial class AppDbContext
{
    public DbSet<EstadoPedido> EstadosPedidos => Set<EstadoPedido>();
    public DbSet<Promocion> Promociones => Set<Promocion>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<PedidoEmpresa> PedidosEmpresas => Set<PedidoEmpresa>();
    public DbSet<PedidoDetalle> PedidosDetalles => Set<PedidoDetalle>();
    public DbSet<HistorialPedido> HistorialPedidos => Set<HistorialPedido>();
}
