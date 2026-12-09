using Backend.Data;
using Backend.Modules.PedidosPromociones.DTOs;
using Backend.Modules.PedidosPromociones.Entities;
using Backend.Modules.PedidosPromociones.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.PedidosPromociones.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidosDetallesController : ControllerBase
{
    private readonly AppDbContext _context;

    public PedidosDetallesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("subpedido/{pedidoEmpresaId:long}")]
    public async Task<ActionResult<IEnumerable<PedidoDetalle>>> GetBySubpedido(
        long pedidoEmpresaId,
        CancellationToken cancellationToken)
    {
        var subpedidoExiste = await _context.PedidosEmpresas
            .AnyAsync(pe => pe.PedidoEmpresaId == pedidoEmpresaId, cancellationToken);

        if (!subpedidoExiste)
            return NotFound(new { mensaje = $"Sub-pedido con ID {pedidoEmpresaId} no encontrado." });

        var detalles = await _context.PedidosDetalles
            .AsNoTracking()
            .Where(d => d.PedidoEmpresaId == pedidoEmpresaId)
            .ToListAsync(cancellationToken);

        return Ok(detalles);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<PedidoDetalle>> GetById(long id, CancellationToken cancellationToken)
    {
        var detalle = await _context.PedidosDetalles
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.PedidoDetalleId == id, cancellationToken);

        if (detalle is null)
            return NotFound(new { mensaje = $"Detalle con ID {id} no encontrado." });

        return Ok(detalle);
    }

    [HttpPost]
    public async Task<ActionResult<PedidoDetalle>> Create(
        [FromBody] CrearDetalleIndividualDto input,
        CancellationToken cancellationToken)
    {
        var subpedido = await _context.PedidosEmpresas
            .Include(pe => pe.Detalles)
            .Include(pe => pe.PromocionTienda)
            .Include(pe => pe.Pedido)
                .ThenInclude(p => p.PedidosEmpresas)
            .Include(pe => pe.Pedido)
                .ThenInclude(p => p.Promocion)
            .FirstOrDefaultAsync(pe => pe.PedidoEmpresaId == input.PedidoEmpresaId, cancellationToken);

        if (subpedido is null)
            return NotFound(new { mensaje = $"Sub-pedido con ID {input.PedidoEmpresaId} no encontrado." });

        var (valido, errDet, detalle) = PedidosPromocionesHelper.ConstruirDetalle(input);
        if (!valido || detalle is null)
            return BadRequest(new { mensaje = errDet });

        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        subpedido.Detalles.Add(detalle);

        var subtotalSub = subpedido.Detalles.Sum(d => d.SubtotalLinea);
        if (subpedido.PromocionTienda is not null)
        {
            subpedido.Descuento = PedidosPromocionesHelper.CalcularDescuentoPromocion(
                subpedido.PromocionTienda,
                subtotalSub,
                subpedido.CostoEnvio);
        }

        PedidosPromocionesHelper.RecalcularMontosSubpedido(subpedido);
        PedidosEmpresasController.RecalcularTotalesPedido(subpedido.Pedido);

        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = detalle.PedidoDetalleId }, detalle);
    }
}
