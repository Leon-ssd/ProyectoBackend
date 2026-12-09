using Backend.Modules.UsuariosSeguridad.Entities;

namespace Backend.Modules.PedidosPromociones.Entities;

public class HistorialPedido
{
    public long HistorialId { get; set; }
    public long PedidoId { get; set; }
    public long? PedidoEmpresaId { get; set; }
    public short? EstadoAnteriorId { get; set; }
    public short EstadoNuevoId { get; set; }
    public long? UsuarioCambioId { get; set; }
    public string? Comentario { get; set; }
    public DateTime FechaCambio { get; set; } = DateTime.UtcNow;

    public Pedido Pedido { get; set; } = null!;
    public PedidoEmpresa? PedidoEmpresa { get; set; }
    public EstadoPedido? EstadoAnterior { get; set; }
    public EstadoPedido EstadoNuevo { get; set; } = null!;
    public Usuario? UsuarioCambio { get; set; }
}
