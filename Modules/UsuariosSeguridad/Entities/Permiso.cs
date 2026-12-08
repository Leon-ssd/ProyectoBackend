namespace Backend.Modules.UsuariosSeguridad.Entities;

public class Permiso
{
    public int PermisoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Modulo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }

    public ICollection<RolPermiso> RolesPermisos { get; set; } = [];
}
