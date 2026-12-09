using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Backend.Data;
using Backend.Modules.EmpresasTiendas.Entities;
using Backend.Modules.EmpresasTiendas.DTOs.Sucursales;

namespace Backend.Modules.EmpresasTiendas.Controllers;

[ApiController]
[Route("api/empresas/{empresaId:long}/sucursales")]
public class SucursalesController : ControllerBase
{
    private readonly AppDbContext _context;

    public SucursalesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SucursalResponseDto>>> GetAll(long empresaId)
    {
        if (!await _context.Empresas.AnyAsync(e => e.EmpresaId == empresaId))
            return NotFound($"No existe la empresa {empresaId}.");

        var sucursales = await _context.Sucursales
            .Where(s => s.EmpresaId == empresaId)
            .Select(s => ToDto(s))
            .ToListAsync();

        return Ok(sucursales);
    }

    [HttpGet("{sucursalId:long}")]
    public async Task<ActionResult<SucursalResponseDto>> GetById(long empresaId, long sucursalId)
    {
        var sucursal = await _context.Sucursales
            .FirstOrDefaultAsync(s => s.SucursalId == sucursalId && s.EmpresaId == empresaId);

        if (sucursal is null) return NotFound();

        return Ok(ToDto(sucursal));
    }

    [HttpPost]
    public async Task<ActionResult<SucursalResponseDto>> Create(long empresaId, SucursalCreateDto dto)
    {
        if (!await _context.Empresas.AnyAsync(e => e.EmpresaId == empresaId))
            return NotFound($"No existe la empresa {empresaId}.");

        var codigoRepetido = await _context.Sucursales
            .AnyAsync(s => s.EmpresaId == empresaId && s.CodigoSucursal == dto.CodigoSucursal);

        if (codigoRepetido)
            return Conflict($"Ya existe una sucursal con el código '{dto.CodigoSucursal}' en esta empresa.");

        var sucursal = new Sucursal
        {
            EmpresaId = empresaId,
            DireccionId = dto.DireccionId,
            Nombre = dto.Nombre,
            CodigoSucursal = dto.CodigoSucursal,
            Telefono = dto.Telefono
        };

        _context.Sucursales.Add(sucursal);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { empresaId, sucursalId = sucursal.SucursalId }, ToDto(sucursal));
    }

    [HttpPut("{sucursalId:long}")]
    public async Task<IActionResult> Update(long empresaId, long sucursalId, SucursalUpdateDto dto)
    {
        var sucursal = await _context.Sucursales
            .FirstOrDefaultAsync(s => s.SucursalId == sucursalId && s.EmpresaId == empresaId);

        if (sucursal is null) return NotFound();

        sucursal.Nombre = dto.Nombre;
        sucursal.Telefono = dto.Telefono;
        sucursal.Activa = dto.Activa;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    private static SucursalResponseDto ToDto(Sucursal s) => new()
    {
        SucursalId = s.SucursalId,
        EmpresaId = s.EmpresaId,
        DireccionId = s.DireccionId,
        Nombre = s.Nombre,
        CodigoSucursal = s.CodigoSucursal,
        Telefono = s.Telefono,
        Activa = s.Activa
    };
}