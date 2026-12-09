namespace Backend.Modules.UsuariosSeguridad.DTOs.Auditorias;

public class AuditoriaResponseDto
{
    public long AuditoriaId { get; set; }
    public long? UsuarioId { get; set; }
    public string TablaAfectada { get; set; } = string.Empty;
    public string RegistroId { get; set; } = string.Empty;
    public string Accion { get; set; } = string.Empty;
    public string? DatosAnteriores { get; set; }
    public string? DatosNuevos { get; set; }
    public string? IpOrigen { get; set; }
    public string? UserAgent { get; set; }
    public DateTime FechaEvento { get; set; }
}
