namespace Backend.Modules.PagosEnvios.DTOs;

public record AuditoriaResponseDto(
    long AuditoriaId,
    long? UsuarioId,
    string TablaAfectada,
    string RegistroId,
    string Accion,
    string? DatosAnteriores,
    string? DatosNuevos,
    string? IpOrigen,
    string? UserAgent,
    DateTime FechaEvento
);