
using Backend.Data;
using Backend.Modules.PagosEnvios.DTOs;
using Backend.Modules.PagosEnvios.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.PagosEnvios.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SeguimientoEnviosController : ControllerBase
{
    private readonly AppDbContext _context;

    public SeguimientoEnviosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SeguimientoEnvioResponseDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        var seguimientos = await _context.SeguimientosEnvios
            .AsNoTracking()
            .OrderByDescending(s => s.FechaEvento)
            .Select(s => ToResponse(s))
            .ToListAsync(cancellationToken);

        return Ok(seguimientos);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<SeguimientoEnvioResponseDto>> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        var seguimiento = await _context.SeguimientosEnvios
            .AsNoTracking()
            .FirstOrDefaultAsync(
                s => s.SeguimientoId == id,
                cancellationToken);

        if (seguimiento is null)
            return NotFound(new { mensaje = "Registro de seguimiento no encontrado." });

        return Ok(ToResponse(seguimiento));
    }

    [HttpGet("envio/{envioId:long}")]
    public async Task<ActionResult<IEnumerable<SeguimientoEnvioResponseDto>>> GetByEnvio(
        long envioId,
        CancellationToken cancellationToken)
    {
        var existeEnvio = await _context.Envios
            .AnyAsync(e => e.EnvioId == envioId, cancellationToken);

        if (!existeEnvio)
            return NotFound(new { mensaje = "El envío no existe." });

        var seguimientos = await _context.SeguimientosEnvios
            .AsNoTracking()
            .Where(s => s.EnvioId == envioId)
            .OrderByDescending(s => s.FechaEvento)
            .Select(s => ToResponse(s))
            .ToListAsync(cancellationToken);

        return Ok(seguimientos);
    }

    [HttpPost]
    public async Task<ActionResult<SeguimientoEnvioResponseDto>> Create(
        [FromBody] SeguimientoEnvioCreateDto input,
        CancellationToken cancellationToken)
    {
        var envioExiste = await _context.Envios
            .AnyAsync(e => e.EnvioId == input.EnvioId, cancellationToken);

        if (!envioExiste)
            return NotFound(new { mensaje = "El envío indicado no existe." });

        var seguimiento = new SeguimientoEnvio
        {
            EnvioId = input.EnvioId,
            Estado = input.Estado.Trim().ToUpperInvariant(),
            Ubicacion = input.Ubicacion?.Trim(),
            Descripcion = input.Descripcion.Trim(),
            FechaEvento = DateTime.UtcNow
        };

        _context.SeguimientosEnvios.Add(seguimiento);
        await _context.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = seguimiento.SeguimientoId },
            ToResponse(seguimiento));
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<SeguimientoEnvioResponseDto>> Update(
        long id,
        [FromBody] SeguimientoEnvioUpdateDto input,
        CancellationToken cancellationToken)
    {
        var seguimiento = await _context.SeguimientosEnvios
            .FirstOrDefaultAsync(
                s => s.SeguimientoId == id,
                cancellationToken);

        if (seguimiento is null)
            return NotFound(new { mensaje = "Registro de seguimiento no encontrado." });

        seguimiento.Estado = input.Estado.Trim().ToUpperInvariant();
        seguimiento.Ubicacion = input.Ubicacion?.Trim();
        seguimiento.Descripcion = input.Descripcion.Trim();

        await _context.SaveChangesAsync(cancellationToken);

        return Ok(ToResponse(seguimiento));
    }

    private static SeguimientoEnvioResponseDto ToResponse(SeguimientoEnvio s)
    {
        return new SeguimientoEnvioResponseDto(
            s.SeguimientoId,
            s.EnvioId,
            s.Estado,
            s.Ubicacion,
            s.Descripcion,
            s.FechaEvento);
    }
}
