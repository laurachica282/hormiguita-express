using Hormiguita.Application.Auth;
using Hormiguita.Application.Configuracion;
using Hormiguita.Application.Envios;
using Hormiguita.Application.Puertos.Entrada;
using Microsoft.Extensions.DependencyInjection;

namespace Hormiguita.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddAplicacion(this IServiceCollection services)
    {
        services.AddScoped<IAutenticarUsuario, AutenticarUsuarioCasoUso>();
        services.AddScoped<IRegistrarEnvio, RegistrarEnvioCasoUso>();
        services.AddScoped<IObtenerEnvio, ObtenerEnvioCasoUso>();
        services.AddScoped<IListarEnvios, ListarEnviosCasoUso>();
        services.AddScoped<IObtenerConfiguracionTarifas, ObtenerConfiguracionTarifasCasoUso>();
        services.AddScoped<IListarCiudades, ListarCiudadesCasoUso>();
        return services;
    }
}