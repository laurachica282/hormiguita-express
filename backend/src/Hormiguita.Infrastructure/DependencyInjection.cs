using Hormiguita.Application.Puertos.Salida;
using Hormiguita.Infrastructure.Persistencia;
using Hormiguita.Infrastructure.Persistencia.Repositorios;
using Hormiguita.Infrastructure.Persistencia.Seeding;
using Hormiguita.Infrastructure.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Hormiguita.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfraestructura(this IServiceCollection services, IConfiguration configuration)
    {
        var cadena = configuration.GetConnectionString("Hormiguita")
                     ?? throw new InvalidOperationException("Falta ConnectionStrings:Hormiguita en appsettings.");

        services.AddDbContext<HormiguitaDbContext>(o => o.UseNpgsql(cadena));

        services.AddScoped<IParametrosTarifaRepository, ParametrosTarifaRepositorio>();
        services.AddScoped<IEnvioRepository, EnvioRepositorio>();
        services.AddScoped<ICiudadRepository, CiudadRepositorio>();
        services.AddScoped<IUsuarioRepository, UsuarioRepositorio>();
        services.AddScoped<InicializadorBaseDatos>();

        services.AddSingleton<IServicioContrasenas, ServicioContrasenas>();
        services.AddSingleton<IGeneradorToken, GeneradorTokenJwt>();
        services.TryAddSingleton(TimeProvider.System);

        services.AddOptions<OpcionesJwt>()
            .Bind(configuration.GetSection(OpcionesJwt.Seccion))
            .Validate(o => o.ClaveFirma.Length >= 32, "Jwt:ClaveFirma debe tener al menos 32 caracteres.")
            .Validate(o => o.ExpiraEnMinutos > 0, "Jwt:ExpiraEnMinutos debe ser mayor que 0.")
            .ValidateOnStart();

        return services;
    }

    public static async Task InicializarBaseDatosAsync(this IServiceProvider proveedor, CancellationToken ct = default)
    {
        await using var scope = proveedor.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<InicializadorBaseDatos>().EjecutarAsync(ct);
    }
}