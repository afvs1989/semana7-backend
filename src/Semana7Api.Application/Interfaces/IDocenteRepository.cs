using Semana7Api.Domain.Entities;

namespace Semana7Api.Application.Interfaces;

public interface IDocenteRepository
{
    Task<IReadOnlyList<Docente>> ObtenerTodosAsync();
    Task<Docente?> ObtenerPorIdAsync(int id);
    Task<bool> ExisteDocumentoAsync(string documento, int? excluirId = null);
    Task<bool> ExisteEmailAsync(string email, int? excluirId = null);
    Task<Docente> CrearAsync(Docente docente);
    Task ActualizarAsync(Docente docente);
    Task EliminarAsync(Docente docente);
}
