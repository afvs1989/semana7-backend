namespace Semana7Api.Domain.Entities;

public class Docente
{
    public int Id { get; set; }
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Documento { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Departamento { get; set; } = string.Empty;
    public string TituloAcademico { get; set; } = string.Empty;
    public DateOnly FechaContratacion { get; set; }
    public decimal Salario { get; set; }
    public bool Activo { get; set; } = true;
}
