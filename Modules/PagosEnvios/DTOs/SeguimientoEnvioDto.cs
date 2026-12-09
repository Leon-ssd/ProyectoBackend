using System.ComponentModel.DataAnnotations;

namespace Backend.Modules.PagosEnvios.DTOs;

public class SeguimientoEnvioCreateDto
{
    [Required]
    public long EnvioId { get; set; }

    [Required, StringLength(50)]
    public string Estado { get; set; } = string.Empty;

    [StringLength(150)]
    public string? Ubicacion { get; set; }

    [Required, StringLength(300)]
    public string Descripcion { get; set; } = string.Empty;
}

public class SeguimientoEnvioUpdateDto
{
    [Required, StringLength(50)]
    public string Estado { get; set; } = string.Empty;

    [StringLength(150)]
    public string? Ubicacion { get; set; }

    [Required, StringLength(300)]
    public string Descripcion { get; set; } = string.Empty;
}

public record SeguimientoEnvioResponseDto(
    long SeguimientoId,
    long EnvioId,
    string Estado,
    string? Ubicacion,
    string Descripcion,
    DateTime FechaEvento
);