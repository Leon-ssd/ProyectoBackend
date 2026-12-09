using System.ComponentModel.DataAnnotations;

namespace Backend.Modules.PedidosPromociones.DTOs;

public class CrearPedidoRequestDto
{
    [MaxLength(30)]
    public string? NumeroPedido { get; set; }

    public long UsuarioId { get; set; }
    public short EstadoId { get; set; }
    public long? PromocionId { get; set; }

    [Required]
    public string DireccionEnvio { get; set; } = "{}";

    [Required]
    [MaxLength(3)]
    public string Moneda { get; set; } = "USD";

    public string? ComentarioInicial { get; set; }

    [Required]
    [MinLength(1)]
    public List<CrearSubpedidoItemDto> Subpedidos { get; set; } = [];
}

public class CrearSubpedidoItemDto
{
    public long TiendaId { get; set; }
    public short? EstadoId { get; set; }
    public long? PromocionTiendaId { get; set; }
    public decimal CostoEnvio { get; set; } = 0.00m;
    public decimal PorcentajeComisionAplicado { get; set; } = 10.00m;

    [Required]
    [MinLength(1)]
    public List<CrearDetalleItemDto> Detalles { get; set; } = [];
}

public class CrearSubpedidoIndividualDto
{
    public long PedidoId { get; set; }
    public long TiendaId { get; set; }
    public short EstadoId { get; set; }
    public long? PromocionTiendaId { get; set; }
    public decimal CostoEnvio { get; set; } = 0.00m;
    public decimal PorcentajeComisionAplicado { get; set; } = 10.00m;
    public long? UsuarioCambioId { get; set; }
    public string? Comentario { get; set; }

    [Required]
    [MinLength(1)]
    public List<CrearDetalleItemDto> Detalles { get; set; } = [];
}

public class CrearDetalleItemDto
{
    public long VarianteId { get; set; }
    public long? AlmacenId { get; set; }

    [Required]
    [MaxLength(200)]
    public string NombreProducto { get; set; } = string.Empty;

    [Required]
    [MaxLength(60)]
    public string Sku { get; set; } = string.Empty;

    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal DescuentoLinea { get; set; } = 0.00m;
    public decimal ImpuestoLinea { get; set; } = 0.00m;
}

public class CrearDetalleIndividualDto : CrearDetalleItemDto
{
    public long PedidoEmpresaId { get; set; }
}

public class ActualizarEstadoPedidoDto
{
    public short EstadoNuevoId { get; set; }
    public long? UsuarioCambioId { get; set; }

    [MaxLength(500)]
    public string? Comentario { get; set; }
}

public class RegistrarHistorialDto
{
    public long PedidoId { get; set; }
    public long? PedidoEmpresaId { get; set; }
    public short? EstadoAnteriorId { get; set; }
    public short EstadoNuevoId { get; set; }
    public long? UsuarioCambioId { get; set; }

    [MaxLength(500)]
    public string? Comentario { get; set; }
}
