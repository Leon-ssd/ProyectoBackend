namespace Backend.Modules.PedidosPromociones.Entities;

public class PedidoDetalle
{
    public long PedidoDetalleId { get; set; }
    public long PedidoEmpresaId { get; set; }

    // TODO: Agregar FK hacia productos_variantes(variante_id) ON DELETE RESTRICT cuando se integre Módulo 3 (Catalogo)
    public long VarianteId { get; set; }

    // TODO: Agregar FK hacia almacenes(almacen_id) ON DELETE SET NULL cuando se integre Módulo 2 (EmpresasTiendas)
    public long? AlmacenId { get; set; }

    public string NombreProducto { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal DescuentoLinea { get; set; } = 0.00m;
    public decimal ImpuestoLinea { get; set; } = 0.00m;
    public decimal SubtotalLinea { get; set; }

    public PedidoEmpresa PedidoEmpresa { get; set; } = null!;
}
