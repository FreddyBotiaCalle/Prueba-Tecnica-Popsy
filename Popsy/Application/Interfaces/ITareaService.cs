using Popsy.Application.DTOs;


namespace Popsy.Application.Interfaces;

public interface ITareaService
{
    Task<IEnumerable<TareaDto>> GetAllAsync(int page, int pageSize, string? search, string? sortBy, bool descending);
    Task<TareaDto?> GetByIdAsync(int id);
    Task<TareaDto> CreateAsync(CreateTareaDto dto);
    Task<TareaDto> UpdateAsync(int id, UpdateTareaDto dto);
    Task DeleteAsync(int id);
    Task<TareaDto> AsignarUsuarioAsync(int tareaId, AsignarTareaUsuarioDto dto);
    Task<TareaDto> CambiarEstadoAsync(int tareaId, CambiarEstadoTareaDto dto);
    Task<int> GetTotalAsync();
}