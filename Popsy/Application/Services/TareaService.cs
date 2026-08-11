using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Popsy.Application.DTOs;
using Popsy.Application.Interfaces;
using Popsy.Domain.Entities;
using Popsy.Domain.Enums;
using Popsy.Infrastructure.Persistence;

namespace Popsy.Application.Services;

public class TareaService : ITareaService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public TareaService(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<TareaDto>> GetAllAsync(int page, int pageSize, string? search, string? sortBy, bool descending)
    {
        var query = _context.Tareas
            .Include(t => t.Usuario)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(t => t.Titulo.Contains(search) || (t.Descripcion != null && t.Descripcion.Contains(search)));
        }

        query = sortBy?.ToLowerInvariant() switch
        {
            "titulo" => descending ? query.OrderByDescending(t => t.Titulo) : query.OrderBy(t => t.Titulo),
            "fechaVencimiento" => descending ? query.OrderByDescending(t => t.FechaVencimiento) : query.OrderBy(t => t.FechaVencimiento),
            "estado" => descending ? query.OrderByDescending(t => t.Estado) : query.OrderBy(t => t.Estado),
            _ => descending ? query.OrderByDescending(t => t.FechaCreacion) : query.OrderBy(t => t.FechaCreacion)
        };

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return _mapper.Map<IEnumerable<TareaDto>>(items);
    }

    public async Task<TareaDto?> GetByIdAsync(int id)
    {
        var tarea = await _context.Tareas
            .Include(t => t.Usuario)
            .FirstOrDefaultAsync(t => t.Id == id);

        return tarea is null ? null : _mapper.Map<TareaDto>(tarea);
    }

    public async Task<TareaDto> CreateAsync(CreateTareaDto dto)
    {
        var usuario = await _context.Usuarios.FindAsync(dto.UsuarioId)
            ?? throw new KeyNotFoundException("El usuario especificado no existe.");

        ValidarTarea(dto.Titulo, dto.FechaCreacion, dto.FechaVencimiento, dto.Estado, usuario.Id);
        await ValidarLimitePendientesAsync(dto.UsuarioId, dto.Estado, null);

        var tarea = _mapper.Map<Tarea>(dto);
        tarea.Usuario = usuario;

        await _context.Tareas.AddAsync(tarea);
        await _context.SaveChangesAsync();

        return _mapper.Map<TareaDto>(tarea);
    }

    public async Task<TareaDto> UpdateAsync(int id, UpdateTareaDto dto)
    {
        var tarea = await _context.Tareas
            .Include(t => t.Usuario)
            .FirstOrDefaultAsync(t => t.Id == id)
            ?? throw new KeyNotFoundException("La tarea no existe.");

        ValidarTarea(dto.Titulo, dto.FechaCreacion, dto.FechaVencimiento, dto.Estado, dto.UsuarioId);
        await ValidarLimitePendientesAsync(dto.UsuarioId, dto.Estado, id);

        var usuario = await _context.Usuarios.FindAsync(dto.UsuarioId)
            ?? throw new KeyNotFoundException("El usuario especificado no existe.");

        tarea.Titulo = dto.Titulo;
        tarea.Descripcion = dto.Descripcion;
        tarea.FechaCreacion = dto.FechaCreacion;
        tarea.FechaVencimiento = dto.FechaVencimiento;
        tarea.Estado = dto.Estado;
        tarea.UsuarioId = dto.UsuarioId;
        tarea.Usuario = usuario;

        _context.Tareas.Update(tarea);
        await _context.SaveChangesAsync();

        return _mapper.Map<TareaDto>(tarea);
    }

    public async Task DeleteAsync(int id)
    {
        var tarea = await _context.Tareas.FindAsync(id)
            ?? throw new KeyNotFoundException("La tarea no existe.");

        _context.Tareas.Remove(tarea);
        await _context.SaveChangesAsync();
    }

    public async Task<TareaDto> AsignarUsuarioAsync(int tareaId, AsignarTareaUsuarioDto dto)
    {
        var tarea = await _context.Tareas
            .Include(t => t.Usuario)
            .FirstOrDefaultAsync(t => t.Id == tareaId)
            ?? throw new KeyNotFoundException("La tarea no existe.");

        var usuario = await _context.Usuarios.FindAsync(dto.UsuarioId)
            ?? throw new KeyNotFoundException("El usuario especificado no existe.");

        await ValidarLimitePendientesAsync(dto.UsuarioId, tarea.Estado, tareaId);

        tarea.UsuarioId = usuario.Id;
        tarea.Usuario = usuario;

        _context.Tareas.Update(tarea);
        await _context.SaveChangesAsync();

        return _mapper.Map<TareaDto>(tarea);
    }

    public async Task<TareaDto> CambiarEstadoAsync(int tareaId, CambiarEstadoTareaDto dto)
    {
        var tarea = await _context.Tareas
            .Include(t => t.Usuario)
            .FirstOrDefaultAsync(t => t.Id == tareaId)
            ?? throw new KeyNotFoundException("La tarea no existe.");

        if (dto.Estado == EstadoTarea.Completada && tarea.FechaVencimiento > DateTime.Now)
        {
            throw new InvalidOperationException("No se puede marcar como completada antes de la fecha de vencimiento.");
        }

        if (dto.Estado == EstadoTarea.Pendiente)
        {
            await ValidarLimitePendientesAsync(tarea.UsuarioId, dto.Estado, tareaId);
        }

        tarea.Estado = dto.Estado;
        _context.Tareas.Update(tarea);
        await _context.SaveChangesAsync();

        return _mapper.Map<TareaDto>(tarea);
    }

    public async Task<int> GetTotalAsync()
    {
        return await _context.Tareas.CountAsync();
    }

    private static void ValidarTarea(string titulo, DateTime fechaCreacion, DateTime fechaVencimiento, EstadoTarea estado, int usuarioId)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("El título es obligatorio.");

        if (titulo.Length > 100)
            throw new ArgumentException("El título no puede superar 100 caracteres.");

        if (fechaVencimiento < fechaCreacion)
            throw new InvalidOperationException("La fecha de vencimiento no puede ser anterior a la fecha de creación.");

        if (estado == EstadoTarea.Completada && fechaVencimiento > DateTime.Now)
            throw new InvalidOperationException("No se puede completar una tarea antes de su fecha de vencimiento.");
    }

    private async Task ValidarLimitePendientesAsync(int usuarioId, EstadoTarea nuevoEstado, int? tareaActualId)
    {
        if (nuevoEstado != EstadoTarea.Pendiente)
        {
            return;
        }

        var pendientes = await _context.Tareas
            .CountAsync(t => t.UsuarioId == usuarioId
                && t.Estado == EstadoTarea.Pendiente
                && (!tareaActualId.HasValue || t.Id != tareaActualId.Value));

        if (pendientes >= 5)
        {
            throw new InvalidOperationException("Un usuario no puede tener más de 5 tareas pendientes al mismo tiempo.");
        }
    }
}
