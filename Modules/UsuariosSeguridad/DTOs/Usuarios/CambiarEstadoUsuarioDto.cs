using System.ComponentModel.DataAnnotations;

namespace Backend.Modules.UsuariosSeguridad.DTOs.Usuarios;

public class CambiarEstadoUsuarioDto
{
    [Required(ErrorMessage = "El estado es obligatorio.")]
    [StringLength(20, ErrorMessage = "El estado no puede exceder los 20 caracteres.")]
    [RegularExpression("^(ACTIVO|INACTIVO|SUSPENDIDO)$", ErrorMessage = "El estado debe ser ACTIVO, INACTIVO o SUSPENDIDO.")]
    public string Estado { get; set; } = string.Empty;
}
