namespace Backend.Modules.UsuariosSeguridad.Entities;

public class Direccion
{
    public long DireccionId { get; set; }
    public long? UsuarioId { get; set; }
    public string? Alias { get; set; }
    public string PaisIso { get; set; } = string.Empty;
    public string DepartamentoEstado { get; set; } = string.Empty;
    public string Ciudad { get; set; } = string.Empty;
    public string CodigoPostal { get; set; } = string.Empty;
    public string LineaDireccion1 { get; set; } = string.Empty;
    public string? LineaDireccion2 { get; set; }
    public string? Referencia { get; set; }
    public decimal? Latitud { get; set; }
    public decimal? Longitud { get; set; }
    public bool EsPrincipal { get; set; } = false;

    public Usuario? Usuario { get; set; }
}
