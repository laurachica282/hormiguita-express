using Hormiguita.Domain.Catalogos;
using Hormiguita.Domain.Envios;
using Hormiguita.Domain.Tarifas;
using Hormiguita.Domain.Usuarios;

namespace Hormiguita.Application.Puertos.Salida;

public interface IParametrosTarifaRepository
{
    Task<PoliticaTarifaria> ObtenerPoliticaAsync(CancellationToken ct);
}

public interface IEnvioRepository
{
    Task<Envio> RegistrarAsync(Envio envio, CancellationToken ct);
    Task<Envio?> ObtenerPorRemesaAsync(long numeroRemesa, CancellationToken ct);
    Task<IReadOnlyList<Envio>> ListarAsync(CancellationToken ct);
}

public interface ICiudadRepository
{
    Task<IReadOnlyList<Ciudad>> ListarAsync(CancellationToken ct);
    Task<Ciudad?> ObtenerPorCodigoAsync(string codigo, CancellationToken ct);
}

public interface IUsuarioRepository
{
    Task<Usuario?> ObtenerPorNombreUsuarioAsync(string nombreUsuario, CancellationToken ct);
}

public interface IServicioContrasenas
{
    string Hashear(Usuario usuario, string contrasena);
    bool Verificar(Usuario usuario, string contrasena);
}

public sealed record TokenEmitido(string Token, DateTimeOffset ExpiraEn);

public interface IGeneradorToken
{
    TokenEmitido Generar(Usuario usuario);
}