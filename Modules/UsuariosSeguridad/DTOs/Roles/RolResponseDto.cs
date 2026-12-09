using Backend.Modules.UsuariosSeguridad.DTOs.Permisos;

namespace Backend.Modules.UsuariosSeguridad.DTOs.Roles;

public class RolResponseDto
{
    public int RolId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Ambito { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;

    public List<PermisoResponseDto> Permisos { get; set; } = [];
}
