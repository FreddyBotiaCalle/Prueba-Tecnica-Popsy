using System.ComponentModel.DataAnnotations;
using Popsy.Domain.Enums;

namespace Popsy.Domain.Entities;

public class Tarea
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Titulo { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    [Required]
    public DateTime FechaCreacion { get; set; }

    [Required]
    public DateTime FechaVencimiento { get; set; }

    [Required]
    public EstadoTarea Estado { get; set; } = EstadoTarea.Pendiente;

    public int UsuarioId { get; set; }

    [Required]
    public Usuario Usuario { get; set; } = null!;
}
