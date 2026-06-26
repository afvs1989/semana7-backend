using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Semana7Api.Application.DTOs;
using Semana7Api.Application.Interfaces;

namespace Semana7Api.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DocentesController(IDocenteService docenteService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var docentes = await docenteService.ObtenerTodosAsync();
        return Ok(docentes);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var docente = await docenteService.ObtenerPorIdAsync(id);
        if (docente is null)
            return NotFound(new { message = "Docente no encontrado." });

        return Ok(docente);
    }

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Crear([FromBody] CrearDocenteRequest request)
    {
        var (docente, error) = await docenteService.CrearAsync(request);
        if (error is not null)
            return BadRequest(new { message = error });

        return CreatedAtAction(nameof(ObtenerPorId), new { id = docente!.Id }, docente);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] ActualizarDocenteRequest request)
    {
        var (docente, error) = await docenteService.ActualizarAsync(id, request);
        if (error == "Docente no encontrado.")
            return NotFound(new { message = error });
        if (error is not null)
            return BadRequest(new { message = error });

        return Ok(docente);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var (success, error) = await docenteService.EliminarAsync(id);
        if (!success)
            return NotFound(new { message = error });

        return Ok(new { message = "Docente eliminado correctamente." });
    }
}
