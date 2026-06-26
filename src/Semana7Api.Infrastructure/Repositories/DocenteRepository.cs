using Microsoft.EntityFrameworkCore;
using Semana7Api.Application.Interfaces;
using Semana7Api.Domain.Entities;
using Semana7Api.Infrastructure.Data;

namespace Semana7Api.Infrastructure.Repositories;

public class DocenteRepository(AppDbContext context) : IDocenteRepository
{
    public async Task<IReadOnlyList<Docente>> ObtenerTodosAsync() =>
        await context.Docentes
            .OrderBy(d => d.Apellidos)
            .ThenBy(d => d.Nombres)
            .ToListAsync();

    public async Task<Docente?> ObtenerPorIdAsync(int id) =>
        await context.Docentes.FindAsync(id);

    public async Task<bool> ExisteDocumentoAsync(string documento, int? excluirId = null) =>
        await context.Docentes.AnyAsync(d =>
            d.Documento == documento.Trim() && (!excluirId.HasValue || d.Id != excluirId));

    public async Task<bool> ExisteEmailAsync(string email, int? excluirId = null) =>
        await context.Docentes.AnyAsync(d =>
            d.Email == email.Trim() && (!excluirId.HasValue || d.Id != excluirId));

    public async Task<Docente> CrearAsync(Docente docente)
    {
        context.Docentes.Add(docente);
        await context.SaveChangesAsync();
        return docente;
    }

    public async Task ActualizarAsync(Docente docente)
    {
        context.Docentes.Update(docente);
        await context.SaveChangesAsync();
    }

    public async Task EliminarAsync(Docente docente)
    {
        context.Docentes.Remove(docente);
        await context.SaveChangesAsync();
    }
}
