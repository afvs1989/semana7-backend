namespace Semana7Api.Application.DTOs;

public record DocenteDto(
    int Id,
    string Nombres,
    string Apellidos,
    string Documento,
    string Email,
    string Telefono,
    string Departamento,
    string TituloAcademico,
    DateOnly FechaContratacion,
    decimal Salario,
    bool Activo);

public record CrearDocenteRequest(
    string Nombres,
    string Apellidos,
    string Documento,
    string Email,
    string Telefono,
    string Departamento,
    string TituloAcademico,
    DateOnly FechaContratacion,
    decimal Salario,
    bool Activo = true);

public record ActualizarDocenteRequest(
    string Nombres,
    string Apellidos,
    string Documento,
    string Email,
    string Telefono,
    string Departamento,
    string TituloAcademico,
    DateOnly FechaContratacion,
    decimal Salario,
    bool Activo);
