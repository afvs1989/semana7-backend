using Semana7Api.Application.DTOs;

namespace Semana7Api.Application.Interfaces;

public interface IDocenteService
{
    Task<IReadOnlyList<DocenteDto>> ObtenerTodosAsync();
    Task<DocenteDto?> ObtenerPorIdAsync(int id);
    Task<(DocenteDto? Docente, string? Error)> CrearAsync(CrearDocenteRequest request);
    Task<(DocenteDto? Docente, string? Error)> ActualizarAsync(int id, ActualizarDocenteRequest request);
    Task<(bool Success, string? Error)> EliminarAsync(int id);
}
