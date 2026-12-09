namespace Backend.Modules.PedidosPromociones.Entities;

public class EstadoPedido
{
    public short EstadoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Ambito { get; set; } = string.Empty;
    public short OrdenSecuencia { get; set; }

    public ICollection<Pedido> Pedidos { get; set; } = [];
    public ICollection<PedidoEmpresa> PedidosEmpresas { get; set; } = [];
    public ICollection<HistorialPedido> HistorialesEstadoAnterior { get; set; } = [];
    public ICollection<HistorialPedido> HistorialesEstadoNuevo { get; set; } = [];
}
