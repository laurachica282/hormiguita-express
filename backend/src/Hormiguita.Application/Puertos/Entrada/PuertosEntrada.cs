using Hormiguita.Application.Auth;
using Hormiguita.Application.Configuracion;
using Hormiguita.Application.Envios;

namespace Hormiguita.Application.Puertos.Entrada;

public interface IRegistrarEnvio
{
    Task<EnvioResponse> EjecutarAsync(RegistrarEnvioRequest request, string usuario, CancellationToken ct);
}

public interface IObtenerEnvio
{
    Task<EnvioResponse> EjecutarAsync(long numeroRemesa, CancellationToken ct);
}

public interface IListarEnvios
{
    Task<IReadOnlyList<EnvioResumenResponse>> EjecutarAsync(CancellationToken ct);
}

public interface IAutenticarUsuario
{
    Task<LoginResponse> EjecutarAsync(LoginRequest request, CancellationToken ct);
}

public interface IObtenerConfiguracionTarifas
{
    Task<ConfiguracionTarifasResponse> EjecutarAsync(CancellationToken ct);
}

public interface IListarCiudades
{
    Task<IReadOnlyList<CiudadResponse>> EjecutarAsync(CancellationToken ct);
}