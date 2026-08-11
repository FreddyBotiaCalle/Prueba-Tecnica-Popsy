using Popsy.Domain.Enums;

namespace Popsy.Application.DTOs;

public class TareaDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime FechaVencimiento { get; set; }
    public EstadoTarea Estado { get; set; } = EstadoTarea.Pendiente;
    public int UsuarioId { get; set; }
    public string UsuarioNombre { get; set; } = string.Empty;
}

public class CreateTareaDto
{
    public string Titulo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime FechaVencimiento { get; set; }
    public EstadoTarea Estado { get; set; } = EstadoTarea.Pendiente;
    public int UsuarioId { get; set; }
}

public class UpdateTareaDto
{
    public string Titulo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime FechaVencimiento { get; set; }
    public EstadoTarea Estado { get; set; } = EstadoTarea.Pendiente;
    public int UsuarioId { get; set; }
}

public class CambiarEstadoTareaDto
{
    public EstadoTarea Estado { get; set; }
}

public class AsignarTareaUsuarioDto
{
    public int UsuarioId { get; set; }
}