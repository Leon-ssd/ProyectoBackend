using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Backend.Data;
using Backend.Modules.EmpresasTiendas.Entities;
using Backend.Modules.EmpresasTiendas.DTOs.Almacenes;

namespace Backend.Modules.EmpresasTiendas.Controllers;

[ApiController]
[Route("api/empresas/{empresaId:long}/almacenes")]
public class AlmacenesController : ControllerBase
{
    private readonly AppDbContext _context;

    public AlmacenesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AlmacenResponseDto>>> GetAll(long empresaId)
    {
        if (!await _context.Empresas.AnyAsync(e => e.EmpresaId == empresaId))
            return NotFound($"No existe la empresa {empresaId}.");

        var almacenes = await _context.Almacenes
            .Where(a => a.EmpresaId == empresaId)
            .Select(a => ToDto(a))
            .ToListAsync();

        return Ok(almacenes);
    }

    [HttpGet("{almacenId:long}")]
    public async Task<ActionResult<AlmacenResponseDto>> GetById(long empresaId, long almacenId)
    {
        var almacen = await _context.Almacenes
            .FirstOrDefaultAsync(a => a.AlmacenId == almacenId && a.EmpresaId == empresaId);

        if (almacen is null) return NotFound();

        return Ok(ToDto(almacen));
    }

    [HttpPost]
    public async Task<ActionResult<AlmacenResponseDto>> Create(long empresaId, AlmacenCreateDto dto)
    {
        if (!await _context.Empresas.AnyAsync(e => e.EmpresaId == empresaId))
            return NotFound($"No existe la empresa {empresaId}.");

        // Si viene sucursalId, validar que pertenezca a la misma empresa (evita mezclar tenants)
        if (dto.SucursalId is not null)
        {
            var sucursalValida = await _context.Sucursales
                .AnyAsync(s => s.SucursalId == dto.SucursalId && s.EmpresaId == empresaId);

            if (!sucursalValida)
                return BadRequest("La sucursal indicada no pertenece a esta empresa.");
        }

        var codigoRepetido = await _context.Almacenes
            .AnyAsync(a => a.EmpresaId == empresaId && a.CodigoAlmacen == dto.CodigoAlmacen);

        if (codigoRepetido)
            return Conflict($"Ya existe un almacén con el código '{dto.CodigoAlmacen}' en esta empresa.");

        var almacen = new Almacen
        {
            EmpresaId = empresaId,
            SucursalId = dto.SucursalId,
            DireccionId = dto.DireccionId,
            Nombre = dto.Nombre,
            CodigoAlmacen = dto.CodigoAlmacen
        };

        _context.Almacenes.Add(almacen);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { empresaId, almacenId = almacen.AlmacenId }, ToDto(almacen));
    }

    [HttpPut("{almacenId:long}")]
    public async Task<IActionResult> Update(long empresaId, long almacenId, AlmacenUpdateDto dto)
    {
        var almacen = await _context.Almacenes
            .FirstOrDefaultAsync(a => a.AlmacenId == almacenId && a.EmpresaId == empresaId);

        if (almacen is null) return NotFound();

        almacen.Nombre = dto.Nombre;
        almacen.Activo = dto.Activo;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    private static AlmacenResponseDto ToDto(Almacen a) => new()
    {
        AlmacenId = a.AlmacenId,
        EmpresaId = a.EmpresaId,
        SucursalId = a.SucursalId,
        DireccionId = a.DireccionId,
        Nombre = a.Nombre,
        CodigoAlmacen = a.CodigoAlmacen,
        Activo = a.Activo
    };
}