using Backend.Modules.UsuariosSeguridad.Entities;

namespace Backend.Modules.EmpresasTiendas.Entities;

public class Almacen
{
    public long AlmacenId { get; set; }

    public long EmpresaId { get; set; }
    public Empresa Empresa { get; set; } = null!;

    public long? SucursalId { get; set; }
    public Sucursal? Sucursal { get; set; }

    public long DireccionId { get; set; }
    public Direccion Direccion { get; set; } = null!;

    public string Nombre { get; set; } = string.Empty;
    public string CodigoAlmacen { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}