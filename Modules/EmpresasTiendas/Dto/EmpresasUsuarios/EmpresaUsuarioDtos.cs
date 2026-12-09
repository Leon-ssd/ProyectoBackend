using System.ComponentModel.DataAnnotations;

namespace Backend.Modules.EmpresasTiendas.DTOs.EmpresasUsuarios;

public class EmpresaUsuarioCreateDto
{
    [Required]
    public long UsuarioId { get; set; }

    [Required]
    public int RolId { get; set; }
}

public class EmpresaUsuarioResponseDto
{
    public long EmpresaUsuarioId { get; set; }
    public long EmpresaId { get; set; }
    public long UsuarioId { get; set; }
    public int RolId { get; set; }
    public bool Activo { get; set; }
    public DateTime CreadoEn { get; set; }
}