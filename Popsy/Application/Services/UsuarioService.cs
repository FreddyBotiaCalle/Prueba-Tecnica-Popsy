using System.Text.RegularExpressions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Popsy.Application.DTOs;
using Popsy.Domain.Entities;
using Popsy.Infrastructure.Persistence;

namespace Popsy.Application.Services;

public class UsuarioService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public UsuarioService(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<UsuarioDto>> GetAllAsync()
    {
        var usuarios = await _context.Usuarios
            .Include(u => u.Tareas)
            .ToListAsync();

        return _mapper.Map<IEnumerable<UsuarioDto>>(usuarios);
    }

    public async Task<UsuarioDto?> GetByIdAsync(int id)
    {
        var usuario = await _context.Usuarios
            .Include(u => u.Tareas)
            .FirstOrDefaultAsync(u => u.Id == id);

        return usuario is null ? null : _mapper.Map<UsuarioDto>(usuario);
    }

    public async Task<UsuarioDto> CreateAsync(CreateUsuarioDto dto)
    {
        ValidarUsuario(dto);

        if (await _context.Usuarios.AnyAsync(u => u.Email == dto.Email))
            throw new InvalidOperationException("Ya existe un usuario con ese email.");

        var usuario = _mapper.Map<Usuario>(dto);
        await _context.Usuarios.AddAsync(usuario);
        await _context.SaveChangesAsync();

        return _mapper.Map<UsuarioDto>(usuario);
    }

    public async Task<UsuarioDto> UpdateAsync(int id, UpdateUsuarioDto dto)
    {
        var usuario = await _context.Usuarios.FindAsync(id)
            ?? throw new KeyNotFoundException("El usuario no existe.");

        ValidarUsuario(dto);

        if (await _context.Usuarios.AnyAsync(u => u.Email == dto.Email && u.Id != id))
            throw new InvalidOperationException("Ya existe un usuario con ese email.");

        usuario.Nombre = dto.Nombre;
        usuario.Email = dto.Email;

        _context.Usuarios.Update(usuario);
        await _context.SaveChangesAsync();

        return _mapper.Map<UsuarioDto>(usuario);
    }

    public async Task DeleteAsync(int id)
    {
        var usuario = await _context.Usuarios
            .Include(u => u.Tareas)
            .FirstOrDefaultAsync(u => u.Id == id)
            ?? throw new KeyNotFoundException("El usuario no existe.");

        if (usuario.Tareas.Any())
            throw new InvalidOperationException("No se puede eliminar un usuario que tiene tareas asociadas.");

        _context.Usuarios.Remove(usuario);
        await _context.SaveChangesAsync();
    }

    private static void ValidarUsuario(CreateUsuarioDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            throw new ArgumentException("El nombre es obligatorio.");

        if (string.IsNullOrWhiteSpace(dto.Email) || !Regex.IsMatch(dto.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            throw new ArgumentException("El email debe tener un formato válido.");
    }

    private static void ValidarUsuario(UpdateUsuarioDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            throw new ArgumentException("El nombre es obligatorio.");

        if (string.IsNullOrWhiteSpace(dto.Email) || !Regex.IsMatch(dto.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            throw new ArgumentException("El email debe tener un formato válido.");
    }
}
