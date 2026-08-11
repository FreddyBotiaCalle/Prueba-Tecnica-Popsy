using Microsoft.AspNetCore.Mvc;
using Popsy.Application.DTOs;
using Popsy.Application.Interfaces;

namespace Popsy.Presentation.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class TareasController : ControllerBase
{
    private readonly ITareaService _tareaService;

    public TareasController(ITareaService tareaService)
    {
        _tareaService = tareaService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null, [FromQuery] string? sortBy = "fechaCreacion", [FromQuery] bool descending = false)
    {
        var tareas = await _tareaService.GetAllAsync(page, pageSize, search, sortBy, descending);
        var total = await _tareaService.GetTotalAsync();
        return Ok(new { total, page, pageSize, items = tareas });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var tarea = await _tareaService.GetByIdAsync(id);
        return tarea is null ? NotFound() : Ok(tarea);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTareaDto dto)
    {
        var tarea = await _tareaService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = tarea.Id }, tarea);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTareaDto dto)
    {
        var tarea = await _tareaService.UpdateAsync(id, dto);
        return Ok(tarea);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _tareaService.DeleteAsync(id);
        return NoContent();
    }

    [HttpPatch("{id:int}/asignar-usuario")]
    public async Task<IActionResult> AsignarUsuario(int id, [FromBody] AsignarTareaUsuarioDto dto)
    {
        var tarea = await _tareaService.AsignarUsuarioAsync(id, dto);
        return Ok(tarea);
    }

    [HttpPatch("{id:int}/estado")]
    public async Task<IActionResult> CambiarEstado(int id, [FromBody] CambiarEstadoTareaDto dto)
    {
        var tarea = await _tareaService.CambiarEstadoAsync(id, dto);
        return Ok(tarea);
    }
}
