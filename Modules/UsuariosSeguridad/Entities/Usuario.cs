namespace Backend.Modules.UsuariosSeguridad.Entities;

public class Usuario
{
    public long UsuarioId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string Estado { get; set; } = "ACTIVO";
    public bool EmailVerificado { get; set; } = false;
    public DateTime? UltimoAcceso { get; set; }
    public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
    public DateTime ActualizadoEn { get; set; } = DateTime.UtcNow;

    public ICollection<UsuarioRol> UsuariosRoles { get; set; } = [];
    public ICollection<Direccion> Direcciones { get; set; } = [];
    public ICollection<Auditoria> Auditorias { get; set; } = [];
}
