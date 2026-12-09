using System.ComponentModel.DataAnnotations;

namespace Backend.Modules.PagosEnvios.DTOs;

public class EnvioCreateDto
{
    [Required]
    public long PedidoEmpresaId { get; set; }

    public long? AlmacenOrigenId { get; set; }

    [Required, StringLength(80)]
    public string Transportadora { get; set; } = string.Empty;

    [StringLength(100)]
    public string? NumeroGuia { get; set; }

    [StringLength(500)]
    public string? UrlRastreo { get; set; }

    [Range(typeof(decimal), "0", "9999999999.99")]
    public decimal CostoEnvio { get; set; }

    public DateOnly? FechaEstimadaEntrega { get; set; }
}

public class EnvioUpdateDto
{
    [Required, StringLength(80)]
    public string Transportadora { get; set; } = string.Empty;

    [StringLength(100)]
    public string? NumeroGuia { get; set; }

    [StringLength(500)]
    public string? UrlRastreo { get; set; }

    [Range(typeof(decimal), "0", "9999999999.99")]
    public decimal CostoEnvio { get; set; }

    [Required, StringLength(30)]
    public string EstadoEnvio { get; set; } = string.Empty;

    public DateTime? FechaDespacho { get; set; }
    public DateOnly? FechaEstimadaEntrega { get; set; }
    public DateTime? FechaEntregaReal { get; set; }
}

public record EnvioResponseDto(
    long EnvioId,
    long PedidoEmpresaId,
    long? AlmacenOrigenId,
    string Transportadora,
    string? NumeroGuia,
    string? UrlRastreo,
    decimal CostoEnvio,
    string EstadoEnvio,
    DateTime? FechaDespacho,
    DateOnly? FechaEstimadaEntrega,
    DateTime? FechaEntregaReal
);