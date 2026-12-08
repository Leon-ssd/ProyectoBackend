namespace Backend.Modules.UsuariosSeguridad.Entities;

public class Rol
{
    public int RolId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Ambito { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;

    public ICollection<UsuarioRol> UsuariosRoles { get; set; } = [];
    public ICollection<RolPermiso> RolesPermisos { get; set; } = [];
}
