using System.ComponentModel.DataAnnotations;

namespace Backend.Modules.EmpresasTiendas.DTOs.Almacenes;

public class AlmacenCreateDto
{
    public long? SucursalId { get; set; }

    [Required]
    public long DireccionId { get; set; }

    [Required, MaxLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string CodigoAlmacen { get; set; } = string.Empty;
}

public class AlmacenUpdateDto
{
    [Required, MaxLength(120)]
    public string Nombre { get; set; } = string.Empty;

    public bool Activo { get; set; }
}

public class AlmacenResponseDto
{
    public long AlmacenId { get; set; }
    public long EmpresaId { get; set; }
    public long? SucursalId { get; set; }
    public long DireccionId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string CodigoAlmacen { get; set; } = string.Empty;
    public bool Activo { get; set; }
}