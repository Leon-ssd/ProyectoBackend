using System.ComponentModel.DataAnnotations;

namespace Backend.Modules.EmpresasTiendas.DTOs.Empresas;

public class EmpresaCreateDto
{
    [Required, MaxLength(200)]
    public string RazonSocial { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string NombreComercial { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string IdentificacionFiscal { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string EmailCorporativo { get; set; } = string.Empty;

    [MaxLength(25)]
    public string? TelefonoCorporativo { get; set; }
}

public class EmpresaUpdateDto
{
    [Required, MaxLength(200)]
    public string RazonSocial { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string NombreComercial { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string EmailCorporativo { get; set; } = string.Empty;

    [MaxLength(25)]
    public string? TelefonoCorporativo { get; set; }
}

public class EmpresaVerificacionDto
{
    [Required]
    [RegularExpression("PENDIENTE|VERIFICADA|RECHAZADA|BLOQUEADA")]
    public string EstadoVerificacion { get; set; } = string.Empty;
}

public class EmpresaComisionDto
{
    [Range(0, 100)]
    public decimal TasaComisionBase { get; set; }
}

public class EmpresaResponseDto
{
    public long EmpresaId { get; set; }
    public string RazonSocial { get; set; } = string.Empty;
    public string NombreComercial { get; set; } = string.Empty;
    public string IdentificacionFiscal { get; set; } = string.Empty;
    public string EmailCorporativo { get; set; } = string.Empty;
    public string? TelefonoCorporativo { get; set; }
    public string EstadoVerificacion { get; set; } = string.Empty;
    public decimal TasaComisionBase { get; set; }
    public DateTime CreadoEn { get; set; }
}