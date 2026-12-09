using System.ComponentModel.DataAnnotations;

namespace Backend.Modules.UsuariosSeguridad.DTOs.Roles;

public class ActualizarRolDto
{
    [Required(ErrorMessage = "El nombre del rol es obligatorio.")]
    [StringLength(50, ErrorMessage = "El nombre del rol no puede exceder los 50 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El ámbito del rol es obligatorio.")]
    [StringLength(20, ErrorMessage = "El ámbito no puede exceder los 20 caracteres.")]
    [RegularExpression("^(PLATAFORMA|EMPRESA)$", ErrorMessage = "El ámbito debe ser PLATAFORMA o EMPRESA.")]
    public string Ambito { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción del rol es obligatoria.")]
    [StringLength(255, ErrorMessage = "La descripción no puede exceder los 255 caracteres.")]
    public string Descripcion { get; set; } = string.Empty;
}
