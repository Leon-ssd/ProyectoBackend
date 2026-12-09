using Backend.Modules.UsuariosSeguridad.Entities;

namespace Backend.Modules.InventarioCompra.Entities;

public class MovimientoInventario
{
    public long MovimientoId { get; set; }
    public long InventarioId { get; set; }
    public long? UsuarioId { get; set; }
    public string TipoMovimiento { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public int StockAnterior { get; set; }
    public int StockNuevo { get; set; }
    public string? ReferenciaTipo { get; set; }
    public long? ReferenciaId { get; set; }
    public string? Motivo { get; set; }
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;

    public Inventario Inventario { get; set; } = null!;
    public Usuario? Usuario { get; set; }
}
