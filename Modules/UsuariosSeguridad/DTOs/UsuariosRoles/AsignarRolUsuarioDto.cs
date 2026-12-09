using System.ComponentModel.DataAnnotations;

namespace Backend.Modules.UsuariosSeguridad.DTOs.UsuariosRoles;

public class AsignarRolUsuarioDto
{
    [Required(ErrorMessage = "El UsuarioId es obligatorio.")]
    [Range(1, long.MaxValue, ErrorMessage = "El UsuarioId debe ser mayor a 0.")]
    public long UsuarioId { get; set; }

    [Required(ErrorMessage = "El RolId es obligatorio.")]
    [Range(1, int.MaxValue, ErrorMessage = "El RolId debe ser mayor a 0.")]
    public int RolId { get; set; }
}
