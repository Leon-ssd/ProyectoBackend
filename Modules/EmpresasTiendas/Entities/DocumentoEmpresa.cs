using Backend.Modules.UsuariosSeguridad.Entities;

namespace Backend.Modules.EmpresasTiendas.Entities;

public class DocumentoEmpresa
{
    public long DocumentoId { get; set; }

    public long EmpresaId { get; set; }
    public Empresa Empresa { get; set; } = null!;

    public string TipoDocumento { get; set; } = string.Empty;
    public string UrlArchivo { get; set; } = string.Empty;
    public string EstadoRevision { get; set; } = "PENDIENTE";
    public string? Observaciones { get; set; }

    public long? RevisadoPor { get; set; }
    public Usuario? Revisor { get; set; }

    public DateTime SubidoEn { get; set; } = DateTime.UtcNow;
}