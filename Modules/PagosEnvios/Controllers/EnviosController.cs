
using Backend.Data;
using Backend.Modules.PagosEnvios.DTOs;
using Backend.Modules.PagosEnvios.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.PagosEnvios.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnviosController : ControllerBase
{
    private readonly AppDbContext _context;

    public EnviosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EnvioResponseDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        var envios = await _context.Envios
            .AsNoTracking()
            .Select(e => ToResponse(e))
            .ToListAsync(cancellationToken);

        return Ok(envios);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<EnvioResponseDto>> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        var envio = await _context.Envios
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.EnvioId == id, cancellationToken);

        if (envio is null)
            return NotFound(new { mensaje = "Envío no encontrado." });

        return Ok(ToResponse(envio));
    }

    [HttpGet("pedido-empresa/{pedidoEmpresaId:long}")]
    public async Task<ActionResult<IEnumerable<EnvioResponseDto>>> GetByPedidoEmpresa(
        long pedidoEmpresaId,
        CancellationToken cancellationToken)
    {
        var existe = await _context.PedidosEmpresas
            .AnyAsync(
                p => p.PedidoEmpresaId == pedidoEmpresaId,
                cancellationToken);

        if (!existe)
            return NotFound(new { mensaje = "El pedido de empresa no existe." });

        var envios = await _context.Envios
            .AsNoTracking()
            .Where(e => e.PedidoEmpresaId == pedidoEmpresaId)
            .Select(e => ToResponse(e))
            .ToListAsync(cancellationToken);

        return Ok(envios);
    }

    [HttpPost]
    public async Task<ActionResult<EnvioResponseDto>> Create(
        [FromBody] EnvioCreateDto input,
        CancellationToken cancellationToken)
    {
        var pedidoExiste = await _context.PedidosEmpresas
            .AnyAsync(
                p => p.PedidoEmpresaId == input.PedidoEmpresaId,
                cancellationToken);

        if (!pedidoExiste)
            return NotFound(new { mensaje = "El pedido de empresa no existe." });

        if (input.AlmacenOrigenId.HasValue)
        {
            var almacenExiste = await _context.Almacenes
                .AnyAsync(
                    a => a.AlmacenId == input.AlmacenOrigenId.Value,
                    cancellationToken);

            if (!almacenExiste)
                return NotFound(new { mensaje = "El almacén de origen no existe." });
        }

        var envio = new Envio
        {
            PedidoEmpresaId = input.PedidoEmpresaId,
            AlmacenOrigenId = input.AlmacenOrigenId,
            Transportadora = input.Transportadora.Trim(),
            NumeroGuia = input.NumeroGuia?.Trim(),
            UrlRastreo = input.UrlRastreo?.Trim(),
            CostoEnvio = input.CostoEnvio,
            EstadoEnvio = "PENDIENTE",
            FechaEstimadaEntrega = input.FechaEstimadaEntrega
        };

        _context.Envios.Add(envio);
        await _context.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = envio.EnvioId },
            ToResponse(envio));
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<EnvioResponseDto>> Update(
        long id,
        [FromBody] EnvioUpdateDto input,
        CancellationToken cancellationToken)
    {
        var envio = await _context.Envios
            .FirstOrDefaultAsync(e => e.EnvioId == id, cancellationToken);

        if (envio is null)
            return NotFound(new { mensaje = "Envío no encontrado." });

        var estadosPermitidos = new[]
        {
            "PENDIENTE",
            "ETIQUETA_CREADA",
            "EN_TRANSITO",
            "ENTREGADO",
            "DEVUELTO"
        };

        var nuevoEstado = input.EstadoEnvio.Trim().ToUpperInvariant();

        if (!estadosPermitidos.Contains(nuevoEstado))
            return BadRequest(new { mensaje = "El estado del envío no es válido." });

        if (input.FechaEntregaReal.HasValue &&
            nuevoEstado != "ENTREGADO")
        {
            return BadRequest(new
            {
                mensaje = "La fecha de entrega real solo corresponde al estado ENTREGADO."
            });
        }

        envio.Transportadora = input.Transportadora.Trim();
        envio.NumeroGuia = input.NumeroGuia?.Trim();
        envio.UrlRastreo = input.UrlRastreo?.Trim();
        envio.CostoEnvio = input.CostoEnvio;
        envio.EstadoEnvio = nuevoEstado;
        envio.FechaDespacho = input.FechaDespacho;
        envio.FechaEstimadaEntrega = input.FechaEstimadaEntrega;
        envio.FechaEntregaReal = input.FechaEntregaReal;

        await _context.SaveChangesAsync(cancellationToken);

        return Ok(ToResponse(envio));
    }

    private static EnvioResponseDto ToResponse(Envio e)
    {
        return new EnvioResponseDto(
            e.EnvioId,
            e.PedidoEmpresaId,
            e.AlmacenOrigenId,
            e.Transportadora,
            e.NumeroGuia,
            e.UrlRastreo,
            e.CostoEnvio,
            e.EstadoEnvio,
            e.FechaDespacho,
            e.FechaEstimadaEntrega,
            e.FechaEntregaReal);
    }
}
