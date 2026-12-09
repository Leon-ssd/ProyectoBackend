using Backend.Data;
using Backend.Modules.PedidosPromociones.DTOs;
using Backend.Modules.PedidosPromociones.Entities;
using Backend.Modules.PedidosPromociones.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.PedidosPromociones.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidosEmpresasController : ControllerBase
{
    private readonly AppDbContext _context;

    public PedidosEmpresasController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("pedido/{pedidoId:long}")]
    public async Task<ActionResult<IEnumerable<PedidoEmpresa>>> GetByPedido(
        long pedidoId,
        CancellationToken cancellationToken)
    {
        var pedidoExiste = await _context.Pedidos
            .AnyAsync(p => p.PedidoId == pedidoId, cancellationToken);

        if (!pedidoExiste)
            return NotFound(new { mensaje = $"Pedido con ID {pedidoId} no encontrado." });

        var subpedidos = await _context.PedidosEmpresas
            .AsNoTracking()
            .Include(pe => pe.Estado)
            .Include(pe => pe.Detalles)
            .Where(pe => pe.PedidoId == pedidoId)
            .ToListAsync(cancellationToken);

        return Ok(subpedidos);
    }

    [HttpGet("tienda/{tiendaId:long}")]
    public async Task<ActionResult<IEnumerable<PedidoEmpresa>>> GetByTienda(
        long tiendaId,
        CancellationToken cancellationToken)
    {
        var subpedidos = await _context.PedidosEmpresas
            .AsNoTracking()
            .Include(pe => pe.Estado)
            .Include(pe => pe.Detalles)
            .Where(pe => pe.TiendaId == tiendaId)
            .OrderByDescending(pe => pe.CreadoEn)
            .ToListAsync(cancellationToken);

        return Ok(subpedidos);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<PedidoEmpresa>> GetById(long id, CancellationToken cancellationToken)
    {
        var subpedido = await _context.PedidosEmpresas
            .AsNoTracking()
            .Include(pe => pe.Estado)
            .Include(pe => pe.PromocionTienda)
            .Include(pe => pe.Detalles)
            .Include(pe => pe.HistorialPedidos.OrderBy(h => h.FechaCambio))
            .FirstOrDefaultAsync(pe => pe.PedidoEmpresaId == id, cancellationToken);

        if (subpedido is null)
            return NotFound(new { mensaje = $"Sub-pedido con ID {id} no encontrado." });

        return Ok(subpedido);
    }

    [HttpPost]
    public async Task<ActionResult<PedidoEmpresa>> Create(
        [FromBody] CrearSubpedidoIndividualDto input,
        CancellationToken cancellationToken)
    {
        if (input.Detalles.Count == 0)
            return BadRequest(new { mensaje = "El sub-pedido debe incluir al menos un detalle." });

        if (input.CostoEnvio < 0)
            return BadRequest(new { mensaje = "El costo de envío no puede ser negativo." });

        if (input.PorcentajeComisionAplicado < 0 || input.PorcentajeComisionAplicado > 100)
            return BadRequest(new { mensaje = "El porcentaje de comisión debe estar entre 0 y 100." });

        var pedido = await _context.Pedidos
            .Include(p => p.PedidosEmpresas)
            .Include(p => p.Promocion)
            .FirstOrDefaultAsync(p => p.PedidoId == input.PedidoId, cancellationToken);

        if (pedido is null)
            return NotFound(new { mensaje = $"Pedido con ID {input.PedidoId} no encontrado." });

        var tiendaDuplicada = pedido.PedidosEmpresas.Any(pe => pe.TiendaId == input.TiendaId);
        if (tiendaDuplicada)
            return Conflict(new { mensaje = $"El pedido {input.PedidoId} ya tiene un sub-pedido para la tienda {input.TiendaId}." });

        var estado = await _context.EstadosPedidos
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.EstadoId == input.EstadoId, cancellationToken);

        if (estado is null)
            return NotFound(new { mensaje = $"Estado de pedido con ID {input.EstadoId} no encontrado." });

        if (estado.Ambito != "SUBPEDIDO" && estado.Ambito != "AMBOS")
            return BadRequest(new { mensaje = $"El estado '{estado.Codigo}' no aplica al ámbito SUBPEDIDO." });

        if (input.UsuarioCambioId.HasValue)
        {
            var usuarioExiste = await _context.Usuarios
                .AnyAsync(u => u.UsuarioId == input.UsuarioCambioId.Value, cancellationToken);

            if (!usuarioExiste)
                return NotFound(new { mensaje = $"Usuario con ID {input.UsuarioCambioId.Value} no encontrado." });
        }

        var ahora = DateTime.UtcNow;
        var subpedido = new PedidoEmpresa
        {
            PedidoId = input.PedidoId,
            TiendaId = input.TiendaId,
            EstadoId = input.EstadoId,
            PromocionTiendaId = input.PromocionTiendaId,
            CostoEnvio = input.CostoEnvio,
            PorcentajeComisionAplicado = input.PorcentajeComisionAplicado,
            CreadoEn = ahora
        };

        foreach (var detDto in input.Detalles)
        {
            var (valido, errDet, detalle) = PedidosPromocionesHelper.ConstruirDetalle(detDto);
            if (!valido || detalle is null)
                return BadRequest(new { mensaje = errDet });

            subpedido.Detalles.Add(detalle);
        }

        var subtotalSub = subpedido.Detalles.Sum(d => d.SubtotalLinea);

        if (input.PromocionTiendaId.HasValue)
        {
            var promoTienda = await _context.Promociones
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PromocionId == input.PromocionTiendaId.Value, cancellationToken);

            if (promoTienda is null)
                return NotFound(new { mensaje = $"Promoción de tienda con ID {input.PromocionTiendaId.Value} no encontrada." });

            var (promoValida, errPromo) = PedidosPromocionesHelper.ValidarPromocionParaUso(
                promoTienda,
                subtotalSub,
                input.TiendaId,
                ahora);

            if (!promoValida)
                return BadRequest(new { mensaje = errPromo });

            subpedido.Descuento = PedidosPromocionesHelper.CalcularDescuentoPromocion(
                promoTienda,
                subtotalSub,
                subpedido.CostoEnvio);
        }

        PedidosPromocionesHelper.RecalcularMontosSubpedido(subpedido);

        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        if (input.PromocionTiendaId.HasValue)
        {
            var incrementado = await PedidosPromocionesHelper.TryIncrementarUsoPromocionAsync(
                _context,
                input.PromocionTiendaId.Value,
                ahora,
                cancellationToken);

            if (!incrementado)
            {
                await transaction.RollbackAsync(cancellationToken);
                return Conflict(new { mensaje = "La promoción de tienda no está vigente o agotó sus usos máximos." });
            }
        }

        pedido.PedidosEmpresas.Add(subpedido);
        RecalcularTotalesPedido(pedido);

        await _context.SaveChangesAsync(cancellationToken);

        _context.HistorialPedidos.Add(new HistorialPedido
        {
            PedidoId = pedido.PedidoId,
            PedidoEmpresaId = subpedido.PedidoEmpresaId,
            EstadoAnteriorId = null,
            EstadoNuevoId = subpedido.EstadoId,
            UsuarioCambioId = input.UsuarioCambioId ?? pedido.UsuarioId,
            Comentario = string.IsNullOrWhiteSpace(input.Comentario)
                ? $"Creación de sub-pedido para tienda {subpedido.TiendaId}."
                : input.Comentario.Trim(),
            FechaCambio = ahora
        });

        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = subpedido.PedidoEmpresaId }, subpedido);
    }

    [HttpPatch("{id:long}/estado")]
    public async Task<ActionResult<PedidoEmpresa>> UpdateEstado(
        long id,
        [FromBody] ActualizarEstadoPedidoDto input,
        CancellationToken cancellationToken)
    {
        var subpedido = await _context.PedidosEmpresas
            .FirstOrDefaultAsync(pe => pe.PedidoEmpresaId == id, cancellationToken);

        if (subpedido is null)
            return NotFound(new { mensaje = $"Sub-pedido con ID {id} no encontrado." });

        var estadoNuevo = await _context.EstadosPedidos
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.EstadoId == input.EstadoNuevoId, cancellationToken);

        if (estadoNuevo is null)
            return NotFound(new { mensaje = $"Estado de pedido con ID {input.EstadoNuevoId} no encontrado." });

        if (estadoNuevo.Ambito != "SUBPEDIDO" && estadoNuevo.Ambito != "AMBOS")
            return BadRequest(new { mensaje = $"El estado '{estadoNuevo.Codigo}' no aplica al ámbito SUBPEDIDO." });

        if (input.UsuarioCambioId.HasValue)
        {
            var usuarioExiste = await _context.Usuarios
                .AnyAsync(u => u.UsuarioId == input.UsuarioCambioId.Value, cancellationToken);

            if (!usuarioExiste)
                return NotFound(new { mensaje = $"Usuario con ID {input.UsuarioCambioId.Value} no encontrado." });
        }

        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        var estadoAnteriorId = subpedido.EstadoId;
        subpedido.EstadoId = input.EstadoNuevoId;

        _context.HistorialPedidos.Add(new HistorialPedido
        {
            PedidoId = subpedido.PedidoId,
            PedidoEmpresaId = subpedido.PedidoEmpresaId,
            EstadoAnteriorId = estadoAnteriorId,
            EstadoNuevoId = input.EstadoNuevoId,
            UsuarioCambioId = input.UsuarioCambioId,
            Comentario = input.Comentario?.Trim(),
            FechaCambio = DateTime.UtcNow
        });

        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return Ok(subpedido);
    }

    internal static void RecalcularTotalesPedido(Pedido pedido)
    {
        pedido.Subtotal = pedido.PedidosEmpresas.Sum(s => s.Subtotal);
        pedido.CostoEnvioTotal = pedido.PedidosEmpresas.Sum(s => s.CostoEnvio);
        pedido.ImpuestosTotal = pedido.PedidosEmpresas.Sum(s => s.Impuestos);

        var descuentoTiendas = pedido.PedidosEmpresas.Sum(s => s.Descuento);
        var descuentoGlobal = 0.00m;

        if (pedido.Promocion is not null)
        {
            var baseParaGlobal = Math.Max(0.00m, pedido.Subtotal - descuentoTiendas);
            descuentoGlobal = PedidosPromocionesHelper.CalcularDescuentoPromocion(
                pedido.Promocion,
                baseParaGlobal,
                pedido.CostoEnvioTotal);
        }

        pedido.DescuentoTotal = Math.Round(descuentoTiendas + descuentoGlobal, 2, MidpointRounding.AwayFromZero);
        pedido.TotalGeneral = Math.Round(
            Math.Max(0.00m, pedido.Subtotal + pedido.CostoEnvioTotal - pedido.DescuentoTotal) + pedido.ImpuestosTotal,
            2,
            MidpointRounding.AwayFromZero);
    }
}
