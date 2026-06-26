using System.Text.RegularExpressions;
using Semana7Api.Application.DTOs;
using Semana7Api.Application.Interfaces;
using Semana7Api.Domain.Entities;

namespace Semana7Api.Infrastructure.Services;

public partial class DocenteService(IDocenteRepository repository) : IDocenteService
{
    public async Task<IReadOnlyList<DocenteDto>> ObtenerTodosAsync()
    {
        var docentes = await repository.ObtenerTodosAsync();
        return docentes.Select(MapToDto).ToList();
    }

    public async Task<DocenteDto?> ObtenerPorIdAsync(int id)
    {
        var docente = await repository.ObtenerPorIdAsync(id);
        return docente is null ? null : MapToDto(docente);
    }

    public async Task<(DocenteDto? Docente, string? Error)> CrearAsync(CrearDocenteRequest request)
    {
        var error = Validar(request.Nombres, request.Apellidos, request.Documento, request.Email,
            request.Departamento, request.Salario);
        if (error is not null)
            return (null, error);

        if (await repository.ExisteDocumentoAsync(request.Documento))
            return (null, "Ya existe un docente con ese documento.");
        if (await repository.ExisteEmailAsync(request.Email))
            return (null, "Ya existe un docente con ese email.");

        var docente = new Docente
        {
            Nombres = request.Nombres.Trim(),
            Apellidos = request.Apellidos.Trim(),
            Documento = request.Documento.Trim(),
            Email = request.Email.Trim(),
            Telefono = request.Telefono.Trim(),
            Departamento = request.Departamento.Trim(),
            TituloAcademico = request.TituloAcademico.Trim(),
            FechaContratacion = request.FechaContratacion,
            Salario = request.Salario,
            Activo = request.Activo
        };

        var creado = await repository.CrearAsync(docente);
        return (MapToDto(creado), null);
    }

    public async Task<(DocenteDto? Docente, string? Error)> ActualizarAsync(int id, ActualizarDocenteRequest request)
    {
        var docente = await repository.ObtenerPorIdAsync(id);
        if (docente is null)
            return (null, "Docente no encontrado.");

        var error = Validar(request.Nombres, request.Apellidos, request.Documento, request.Email,
            request.Departamento, request.Salario);
        if (error is not null)
            return (null, error);

        if (await repository.ExisteDocumentoAsync(request.Documento, id))
            return (null, "Ya existe otro docente con ese documento.");
        if (await repository.ExisteEmailAsync(request.Email, id))
            return (null, "Ya existe otro docente con ese email.");

        docente.Nombres = request.Nombres.Trim();
        docente.Apellidos = request.Apellidos.Trim();
        docente.Documento = request.Documento.Trim();
        docente.Email = request.Email.Trim();
        docente.Telefono = request.Telefono.Trim();
        docente.Departamento = request.Departamento.Trim();
        docente.TituloAcademico = request.TituloAcademico.Trim();
        docente.FechaContratacion = request.FechaContratacion;
        docente.Salario = request.Salario;
        docente.Activo = request.Activo;

        await repository.ActualizarAsync(docente);
        return (MapToDto(docente), null);
    }

    public async Task<(bool Success, string? Error)> EliminarAsync(int id)
    {
        var docente = await repository.ObtenerPorIdAsync(id);
        if (docente is null)
            return (false, "Docente no encontrado.");

        await repository.EliminarAsync(docente);
        return (true, null);
    }

    private static string? Validar(string nombres, string apellidos, string documento, string email,
        string departamento, decimal salario)
    {
        if (string.IsNullOrWhiteSpace(nombres) || nombres.Trim().Length < 2)
            return "Los nombres deben tener al menos 2 caracteres.";
        if (string.IsNullOrWhiteSpace(apellidos) || apellidos.Trim().Length < 2)
            return "Los apellidos deben tener al menos 2 caracteres.";
        if (string.IsNullOrWhiteSpace(documento) || documento.Trim().Length < 4)
            return "El documento debe tener al menos 4 caracteres.";
        if (string.IsNullOrWhiteSpace(email) || !EmailRegex().IsMatch(email.Trim()))
            return "El email no es válido.";
        if (string.IsNullOrWhiteSpace(departamento))
            return "El departamento es obligatorio.";
        if (salario < 0)
            return "El salario no puede ser negativo.";

        return null;
    }

    private static DocenteDto MapToDto(Docente d) =>
        new(d.Id, d.Nombres, d.Apellidos, d.Documento, d.Email, d.Telefono, d.Departamento,
            d.TituloAcademico, d.FechaContratacion, d.Salario, d.Activo);

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();
}
