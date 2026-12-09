using Backend.Data;
using Backend.Modules.PedidosPromociones.DTOs;
using Backend.Modules.PedidosPromociones.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.PedidosPromociones.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HistorialPedidosController : ControllerBase
{
    private readonly AppDbContext _context;

    public HistorialPedidosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("pedido/{pedidoId:long}")]
    public async Task<ActionResult<IEnumerable<HistorialPedido>>> GetByPedido(
        long pedidoId,
        CancellationToken cancellationToken)
    {
        var pedidoExiste = await _context.Pedidos
            .AnyAsync(p => p.PedidoId == pedidoId, cancellationToken);

        if (!pedidoExiste)
            return NotFound(new { mensaje = $"Pedido con ID {pedidoId} no encontrado." });

        var historial = await _context.HistorialPedidos
            .AsNoTracking()
            .Include(h => h.EstadoAnterior)
            .Include(h => h.EstadoNuevo)
            .Where(h => h.PedidoId == pedidoId)
            .OrderBy(h => h.FechaCambio)
            .ThenBy(h => h.HistorialId)
            .ToListAsync(cancellationToken);

        return Ok(historial);
    }

    [HttpGet("subpedido/{pedidoEmpresaId:long}")]
    public async Task<ActionResult<IEnumerable<HistorialPedido>>> GetBySubpedido(
        long pedidoEmpresaId,
        CancellationToken cancellationToken)
    {
        var subpedidoExiste = await _context.PedidosEmpresas
            .AnyAsync(pe => pe.PedidoEmpresaId == pedidoEmpresaId, cancellationToken);

        if (!subpedidoExiste)
            return NotFound(new { mensaje = $"Sub-pedido con ID {pedidoEmpresaId} no encontrado." });

        var historial = await _context.HistorialPedidos
            .AsNoTracking()
            .Include(h => h.EstadoAnterior)
            .Include(h => h.EstadoNuevo)
            .Where(h => h.PedidoEmpresaId == pedidoEmpresaId)
            .OrderBy(h => h.FechaCambio)
            .ThenBy(h => h.HistorialId)
            .ToListAsync(cancellationToken);

        return Ok(historial);
    }

    [HttpPost]
    public async Task<ActionResult<HistorialPedido>> Create(
        [FromBody] RegistrarHistorialDto input,
        CancellationToken cancellationToken)
    {
        var pedidoExiste = await _context.Pedidos
            .AnyAsync(p => p.PedidoId == input.PedidoId, cancellationToken);

        if (!pedidoExiste)
            return NotFound(new { mensaje = $"Pedido con ID {input.PedidoId} no encontrado." });

        if (input.PedidoEmpresaId.HasValue)
        {
            var subpedidoValido = await _context.PedidosEmpresas
                .AnyAsync(pe => pe.PedidoEmpresaId == input.PedidoEmpresaId.Value
                    && pe.PedidoId == input.PedidoId, cancellationToken);

            if (!subpedidoValido)
            {
                return BadRequest(new
                {
                    mensaje = $"El sub-pedido {input.PedidoEmpresaId.Value} no existe o no pertenece al pedido {input.PedidoId}."
                });
            }
        }

        if (input.EstadoAnteriorId.HasValue)
        {
            var anteriorExiste = await _context.EstadosPedidos
                .AnyAsync(e => e.EstadoId == input.EstadoAnteriorId.Value, cancellationToken);

            if (!anteriorExiste)
                return NotFound(new { mensaje = $"Estado anterior con ID {input.EstadoAnteriorId.Value} no encontrado." });
        }

        var nuevoExiste = await _context.EstadosPedidos
            .AnyAsync(e => e.EstadoId == input.EstadoNuevoId, cancellationToken);

        if (!nuevoExiste)
            return NotFound(new { mensaje = $"Estado nuevo con ID {input.EstadoNuevoId} no encontrado." });

        if (input.UsuarioCambioId.HasValue)
        {
            var usuarioExiste = await _context.Usuarios
                .AnyAsync(u => u.UsuarioId == input.UsuarioCambioId.Value, cancellationToken);

            if (!usuarioExiste)
                return NotFound(new { mensaje = $"Usuario con ID {input.UsuarioCambioId.Value} no encontrado." });
        }

        var historial = new HistorialPedido
        {
            PedidoId = input.PedidoId,
            PedidoEmpresaId = input.PedidoEmpresaId,
            EstadoAnteriorId = input.EstadoAnteriorId,
            EstadoNuevoId = input.EstadoNuevoId,
            UsuarioCambioId = input.UsuarioCambioId,
            Comentario = input.Comentario?.Trim(),
            FechaCambio = DateTime.UtcNow
        };

        _context.HistorialPedidos.Add(historial);
        await _context.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetByPedido), new { pedidoId = historial.PedidoId }, historial);
    }
}
