using System.ComponentModel.DataAnnotations;

namespace Backend.Modules.PagosEnvios.DTOs;

public class PagoCreateDto
{
    [Required]
    public long PedidoId { get; set; }

    [Required]
    public short MetodoPagoId { get; set; }

    [StringLength(150)]
    public string? TransaccionExternaId { get; set; }

    [Range(typeof(decimal), "0.01", "9999999999.99")]
    public decimal Monto { get; set; }

    [Required, StringLength(3, MinimumLength = 3)]
    public string Moneda { get; set; } = string.Empty;
}

public class PagoUpdateDto
{
    [Required, StringLength(20)]
    public string EstadoPago { get; set; } = string.Empty;

    public string? RespuestaPasarela { get; set; }
}

public record PagoResponseDto(
    long PagoId,
    long PedidoId,
    short MetodoPagoId,
    string? TransaccionExternaId,
    decimal Monto,
    string Moneda,
    string EstadoPago,
    string? RespuestaPasarela,
    DateTime FechaPago
);