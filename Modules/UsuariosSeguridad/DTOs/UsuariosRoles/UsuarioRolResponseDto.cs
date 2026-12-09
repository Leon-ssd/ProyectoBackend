namespace Backend.Modules.UsuariosSeguridad.DTOs.UsuariosRoles;

public class UsuarioRolResponseDto
{
    public long UsuarioId { get; set; }
    public int RolId { get; set; }
    public string NombreRol { get; set; } = string.Empty;
    public string Ambito { get; set; } = string.Empty;
    public DateTime AsignadoEn { get; set; }
}
