using Microsoft.EntityFrameworkCore;
using Semana7Api.Domain.Entities;

namespace Semana7Api.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Docente> Docentes => Set<Docente>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.NombreUsuario).HasMaxLength(50).IsRequired();
            entity.HasIndex(u => u.NombreUsuario).IsUnique();
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.Property(u => u.Rol).HasMaxLength(20).IsRequired();
        });

        modelBuilder.Entity<Docente>(entity =>
        {
            entity.HasKey(d => d.Id);
            entity.Property(d => d.Nombres).HasMaxLength(80).IsRequired();
            entity.Property(d => d.Apellidos).HasMaxLength(80).IsRequired();
            entity.Property(d => d.Documento).HasMaxLength(20).IsRequired();
            entity.HasIndex(d => d.Documento).IsUnique();
            entity.Property(d => d.Email).HasMaxLength(120).IsRequired();
            entity.HasIndex(d => d.Email).IsUnique();
            entity.Property(d => d.Telefono).HasMaxLength(20);
            entity.Property(d => d.Departamento).HasMaxLength(60).IsRequired();
            entity.Property(d => d.TituloAcademico).HasMaxLength(80);
            entity.Property(d => d.Salario).HasColumnType("decimal(12,2)");
        });
    }
}
