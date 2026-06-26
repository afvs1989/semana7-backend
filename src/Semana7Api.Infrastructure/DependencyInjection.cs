using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Semana7Api.Application.Interfaces;
using Semana7Api.Infrastructure.Data;
using Semana7Api.Infrastructure.Data.Seeders;
using Semana7Api.Infrastructure.Repositories;
using Semana7Api.Infrastructure.Services;

namespace Semana7Api.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IUsuarioService, UsuarioService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IDocenteRepository, DocenteRepository>();
        services.AddScoped<IDocenteService, DocenteService>();

        return services;
    }

    public static async Task SeedDatabaseAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await context.Database.MigrateAsync();
        await UsuarioSeeder.SeedAsync(context);
        await DocenteSeeder.SeedAsync(context);
    }
}
