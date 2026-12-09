
using Backend.Data;
using Backend.Modules.PagosEnvios.DTOs;
using Backend.Modules.PagosEnvios.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.PagosEnvios.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PagosController : ControllerBase
{
    private readonly AppDbContext _context;

    public PagosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PagoResponseDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        var pagos = await _context.Pagos
            .AsNoTracking()
            .Select(p => new PagoResponseDto(
                p.PagoId,
                p.PedidoId,
                p.MetodoPagoId,
                p.TransaccionExternaId,
                p.Monto,
                p.Moneda,
                p.EstadoPago,
                p.RespuestaPasarela,
                p.FechaPago))
            .ToListAsync(cancellationToken);

        return Ok(pagos);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<PagoResponseDto>> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        var pago = await _context.Pagos
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PagoId == id, cancellationToken);

        if (pago is null)
            return NotFound(new { mensaje = "Pago no encontrado." });

        return Ok(ToResponse(pago));
    }

    [HttpGet("pedido/{pedidoId:long}")]
    public async Task<ActionResult<IEnumerable<PagoResponseDto>>> GetByPedido(
        long pedidoId,
        CancellationToken cancellationToken)
    {
        var existePedido = await _context.Pedidos
            .AnyAsync(p => p.PedidoId == pedidoId, cancellationToken);

        if (!existePedido)
            return NotFound(new { mensaje = "Pedido no encontrado." });

        var pagos = await _context.Pagos
            .AsNoTracking()
            .Where(p => p.PedidoId == pedidoId)
            .Select(p => new PagoResponseDto(
                p.PagoId,
                p.PedidoId,
                p.MetodoPagoId,
                p.TransaccionExternaId,
                p.Monto,
                p.Moneda,
                p.EstadoPago,
                p.RespuestaPasarela,
                p.FechaPago))
            .ToListAsync(cancellationToken);

        return Ok(pagos);
    }

    [HttpPost]
    public async Task<ActionResult<PagoResponseDto>> Create(
        [FromBody] PagoCreateDto input,
        CancellationToken cancellationToken)
    {
        var pedidoExiste = await _context.Pedidos
            .AnyAsync(p => p.PedidoId == input.PedidoId, cancellationToken);

        if (!pedidoExiste)
            return NotFound(new { mensaje = "El pedido indicado no existe." });

        var metodo = await _context.MetodosPago
            .FirstOrDefaultAsync(
                m => m.MetodoPagoId == input.MetodoPagoId,
                cancellationToken);

        if (metodo is null || !metodo.Activo)
            return BadRequest(new { mensaje = "El método de pago no existe o está inactivo." });

        if (!string.IsNullOrWhiteSpace(input.TransaccionExternaId))
        {
            var transaccionExiste = await _context.Pagos
                .AnyAsync(
                    p => p.TransaccionExternaId == input.TransaccionExternaId,
                    cancellationToken);

            if (transaccionExiste)
                return Conflict(new { mensaje = "La transacción externa ya está registrada." });
        }

        if (input.Moneda.Trim().Length != 3)
            return BadRequest(new { mensaje = "La moneda debe tener exactamente 3 caracteres." });

        var pago = new Pago
        {
            PedidoId = input.PedidoId,
            MetodoPagoId = input.MetodoPagoId,
            TransaccionExternaId = string.IsNullOrWhiteSpace(input.TransaccionExternaId)
                ? null
                : input.TransaccionExternaId.Trim(),
            Monto = input.Monto,
            Moneda = input.Moneda.Trim().ToUpperInvariant(),
            EstadoPago = "PENDIENTE",
            FechaPago = DateTime.UtcNow
        };

        _context.Pagos.Add(pago);
        await _context.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = pago.PagoId },
            ToResponse(pago));
    }

    [HttpPut("{id:long}/estado")]
    public async Task<ActionResult<PagoResponseDto>> UpdateEstado(
        long id,
        [FromBody] PagoUpdateDto input,
        CancellationToken cancellationToken)
    {
        var pago = await _context.Pagos
            .FirstOrDefaultAsync(p => p.PagoId == id, cancellationToken);

        if (pago is null)
            return NotFound(new { mensaje = "Pago no encontrado." });

        var estadosPermitidos = new[]
        {
            "PENDIENTE",
            "AUTORIZADO",
            "CAPTURADO",
            "FALLIDO",
            "REEMBOLSADO"
        };

        var nuevoEstado = input.EstadoPago.Trim().ToUpperInvariant();

        if (!estadosPermitidos.Contains(nuevoEstado))
            return BadRequest(new { mensaje = "El estado de pago no es válido." });

        pago.EstadoPago = nuevoEstado;
        pago.RespuestaPasarela = input.RespuestaPasarela;

        await _context.SaveChangesAsync(cancellationToken);

        return Ok(ToResponse(pago));
    }

    private static PagoResponseDto ToResponse(Pago p)
    {
        return new PagoResponseDto(
            p.PagoId,
            p.PedidoId,
            p.MetodoPagoId,
            p.TransaccionExternaId,
            p.Monto,
            p.Moneda,
            p.EstadoPago,
            p.RespuestaPasarela,
            p.FechaPago);
    }
}
