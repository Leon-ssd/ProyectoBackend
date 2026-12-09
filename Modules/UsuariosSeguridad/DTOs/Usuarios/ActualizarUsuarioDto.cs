using System.ComponentModel.DataAnnotations;

namespace Backend.Modules.UsuariosSeguridad.DTOs.Usuarios;

public class ActualizarUsuarioDto
{
    [Required(ErrorMessage = "Los nombres son obligatorios.")]
    [StringLength(100, ErrorMessage = "Los nombres no pueden exceder los 100 caracteres.")]
    public string Nombres { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los apellidos son obligatorios.")]
    [StringLength(100, ErrorMessage = "Los apellidos no pueden exceder los 100 caracteres.")]
    public string Apellidos { get; set; } = string.Empty;

    [StringLength(25, ErrorMessage = "El teléfono no puede exceder los 25 caracteres.")]
    public string? Telefono { get; set; }
}
