using System.ComponentModel.DataAnnotations;

namespace Backend.Modules.EmpresasTiendas.DTOs.Sucursales;

public class SucursalCreateDto
{
    [Required]
    public long DireccionId { get; set; }

    [Required, MaxLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string CodigoSucursal { get; set; } = string.Empty;

    [MaxLength(25)]
    public string? Telefono { get; set; }
}

public class SucursalUpdateDto
{
    [Required, MaxLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(25)]
    public string? Telefono { get; set; }

    public bool Activa { get; set; }
}

public class SucursalResponseDto
{
    public long SucursalId { get; set; }
    public long EmpresaId { get; set; }
    public long DireccionId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string CodigoSucursal { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public bool Activa { get; set; }
}