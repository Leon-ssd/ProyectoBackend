namespace Backend.Modules.UsuariosSeguridad.DTOs.Permisos;

public class PermisoResponseDto
{
    public int PermisoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Modulo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
}
