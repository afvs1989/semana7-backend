using Microsoft.EntityFrameworkCore;
using Semana7Api.Domain.Entities;

namespace Semana7Api.Infrastructure.Data.Seeders;

public static class DocenteSeeder
{
    private static readonly Docente[] DocentesIniciales =
    [
        new()
        {
            Nombres = "María Fernanda", Apellidos = "García López", Documento = "1010203040",
            Email = "maria.garcia@uniandes.edu.co", Telefono = "3001112233", Departamento = "Ingeniería de Sistemas",
            TituloAcademico = "PhD en Ciencias de la Computación",
            FechaContratacion = new DateOnly(2018, 2, 1), Salario = 9500000m, Activo = true
        },
        new()
        {
            Nombres = "Carlos Andrés", Apellidos = "Rodríguez Pérez", Documento = "1020304050",
            Email = "carlos.rodriguez@uniandes.edu.co", Telefono = "3014445566", Departamento = "Matemáticas",
            TituloAcademico = "PhD en Matemáticas",
            FechaContratacion = new DateOnly(2015, 8, 15), Salario = 10200000m, Activo = true
        },
        new()
        {
            Nombres = "Ana Lucía", Apellidos = "Martínez Gómez", Documento = "1030405060",
            Email = "ana.martinez@uniandes.edu.co", Telefono = "3027778899", Departamento = "Física",
            TituloAcademico = "Magíster en Física Aplicada",
            FechaContratacion = new DateOnly(2020, 1, 20), Salario = 7800000m, Activo = true
        },
        new()
        {
            Nombres = "Juan David", Apellidos = "López Herrera", Documento = "1040506070",
            Email = "juan.lopez@uniandes.edu.co", Telefono = "3039990011", Departamento = "Ingeniería de Sistemas",
            TituloAcademico = "Magíster en Ingeniería de Software",
            FechaContratacion = new DateOnly(2021, 7, 5), Salario = 7200000m, Activo = true
        },
        new()
        {
            Nombres = "Laura Sofía", Apellidos = "Ramírez Castro", Documento = "1050607080",
            Email = "laura.ramirez@uniandes.edu.co", Telefono = "3042223344", Departamento = "Economía",
            TituloAcademico = "PhD en Economía",
            FechaContratacion = new DateOnly(2017, 3, 10), Salario = 8900000m, Activo = false
        }
    ];

    public static async Task SeedAsync(AppDbContext context)
    {
        var existentes = await context.Docentes
            .Select(d => d.Documento)
            .ToListAsync();

        var nuevos = DocentesIniciales
            .Where(seed => !existentes.Contains(seed.Documento))
            .ToList();

        if (nuevos.Count == 0)
            return;

        context.Docentes.AddRange(nuevos);
        await context.SaveChangesAsync();
    }
}
