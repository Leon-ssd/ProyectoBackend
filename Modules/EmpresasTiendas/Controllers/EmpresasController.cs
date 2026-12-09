using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Backend.Data;
using Backend.Modules.EmpresasTiendas.Entities;
using Backend.Modules.EmpresasTiendas.DTOs.Empresas;

namespace Backend.Modules.EmpresasTiendas.Controllers;

[ApiController]
[Route("api/empresas")]
public class EmpresasController : ControllerBase
{
    private readonly AppDbContext _context;

    public EmpresasController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmpresaResponseDto>>> GetAll()
    {
        var empresas = await _context.Empresas
            .Select(e => ToDto(e))
            .ToListAsync();

        return Ok(empresas);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<EmpresaResponseDto>> GetById(long id)
    {
        var empresa = await _context.Empresas.FindAsync(id);
        if (empresa is null) return NotFound();

        return Ok(ToDto(empresa));
    }

    [HttpPost]
    public async Task<ActionResult<EmpresaResponseDto>> Create(EmpresaCreateDto dto)
    {
        var yaExiste = await _context.Empresas
            .AnyAsync(e => e.IdentificacionFiscal == dto.IdentificacionFiscal);

        if (yaExiste)
            return Conflict($"Ya existe una empresa registrada con la identificación fiscal '{dto.IdentificacionFiscal}'.");

        var empresa = new Empresa
        {
            RazonSocial = dto.RazonSocial,
            NombreComercial = dto.NombreComercial,
            IdentificacionFiscal = dto.IdentificacionFiscal,
            EmailCorporativo = dto.EmailCorporativo,
            TelefonoCorporativo = dto.TelefonoCorporativo
            // EstadoVerificacion queda en 'PENDIENTE' por defecto
        };

        _context.Empresas.Add(empresa);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = empresa.EmpresaId }, ToDto(empresa));
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, EmpresaUpdateDto dto)
    {
        var empresa = await _context.Empresas.FindAsync(id);
        if (empresa is null) return NotFound();

        empresa.RazonSocial = dto.RazonSocial;
        empresa.NombreComercial = dto.NombreComercial;
        empresa.EmailCorporativo = dto.EmailCorporativo;
        empresa.TelefonoCorporativo = dto.TelefonoCorporativo;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // Endpoint separado para el flujo de verificación (admin general),
    // no se mezcla con la edición normal de datos de la empresa.
    [HttpPatch("{id:long}/verificacion")]
    public async Task<IActionResult> CambiarEstadoVerificacion(long id, EmpresaVerificacionDto dto)
    {
        var empresa = await _context.Empresas.FindAsync(id);
        if (empresa is null) return NotFound();

        empresa.EstadoVerificacion = dto.EstadoVerificacion;
        await _context.SaveChangesAsync();

        return Ok(ToDto(empresa));
    }

    [HttpPatch("{id:long}/comision")]
    public async Task<IActionResult> CambiarComision(long id, EmpresaComisionDto dto)
    {
        var empresa = await _context.Empresas.FindAsync(id);
        if (empresa is null) return NotFound();

        empresa.TasaComisionBase = dto.TasaComisionBase;
        await _context.SaveChangesAsync();

        return Ok(ToDto(empresa));
    }

    private static EmpresaResponseDto ToDto(Empresa e) => new()
    {
        EmpresaId = e.EmpresaId,
        RazonSocial = e.RazonSocial,
        NombreComercial = e.NombreComercial,
        IdentificacionFiscal = e.IdentificacionFiscal,
        EmailCorporativo = e.EmailCorporativo,
        TelefonoCorporativo = e.TelefonoCorporativo,
        EstadoVerificacion = e.EstadoVerificacion,
        TasaComisionBase = e.TasaComisionBase,
        CreadoEn = e.CreadoEn
    };
}