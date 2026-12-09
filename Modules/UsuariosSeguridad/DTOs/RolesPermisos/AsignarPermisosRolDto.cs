using System.ComponentModel.DataAnnotations;

namespace Backend.Modules.UsuariosSeguridad.DTOs.RolesPermisos;

public class AsignarPermisosRolDto
{
    [Required(ErrorMessage = "La lista de permisos es obligatoria.")]
    [MinLength(1, ErrorMessage = "Debe incluir al menos un permiso para asignar al rol.")]
    public List<int> PermisoIds { get; set; } = [];
}
