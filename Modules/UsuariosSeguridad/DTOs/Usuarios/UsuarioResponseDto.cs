using Backend.Modules.UsuariosSeguridad.DTOs.UsuariosRoles;

namespace Backend.Modules.UsuariosSeguridad.DTOs.Usuarios;

public class UsuarioResponseDto
{
    public long UsuarioId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string Estado { get; set; } = string.Empty;
    public bool EmailVerificado { get; set; }
    public DateTime? UltimoAcceso { get; set; }
    public DateTime CreadoEn { get; set; }
    public DateTime ActualizadoEn { get; set; }

    public List<UsuarioRolResponseDto> Roles { get; set; } = [];
}
