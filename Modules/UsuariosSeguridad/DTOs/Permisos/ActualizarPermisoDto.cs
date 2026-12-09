using System.ComponentModel.DataAnnotations;

namespace Backend.Modules.UsuariosSeguridad.DTOs.Permisos;

public class ActualizarPermisoDto
{
    [Required(ErrorMessage = "El código del permiso es obligatorio.")]
    [StringLength(80, ErrorMessage = "El código del permiso no puede exceder los 80 caracteres.")]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El módulo es obligatorio.")]
    [StringLength(50, ErrorMessage = "El módulo no puede exceder los 50 caracteres.")]
    public string Modulo { get; set; } = string.Empty;

    [StringLength(255, ErrorMessage = "La descripción no puede exceder los 255 caracteres.")]
    public string? Descripcion { get; set; }
}
