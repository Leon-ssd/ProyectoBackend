using System.ComponentModel.DataAnnotations;

namespace Backend.Modules.UsuariosSeguridad.DTOs.Auditorias;

public class AuditoriaFiltroDto
{
    [Range(1, long.MaxValue, ErrorMessage = "El UsuarioId debe ser mayor a 0.")]
    public long? UsuarioId { get; set; }

    [StringLength(60, ErrorMessage = "La tabla afectada no puede exceder los 60 caracteres.")]
    public string? TablaAfectada { get; set; }

    [StringLength(15, ErrorMessage = "La acción no puede exceder los 15 caracteres.")]
    public string? Accion { get; set; }

    public DateTime? FechaDesde { get; set; }

    public DateTime? FechaHasta { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La página debe ser mayor o igual a 1.")]
    public int Pagina { get; set; } = 1;

    [Range(1, 200, ErrorMessage = "El tamaño de página debe estar entre 1 y 200.")]
    public int TamanoPagina { get; set; } = 20;
}
