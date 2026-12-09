namespace Backend.Modules.PagosEnvios.Entities;

public class MetodoPago
{
    public short MetodoPagoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Proveedor { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}