namespace Backend.Modules.UsuariosSeguridad.Entities;

public class UsuarioRol
{
    public long UsuarioId { get; set; }
    public int RolId { get; set; }
    public DateTime AsignadoEn { get; set; } = DateTime.UtcNow;

    public Usuario Usuario { get; set; } = null!;
    public Rol Rol { get; set; } = null!;
}
