using Hormiguita.Application.Puertos.Entrada;
using Hormiguita.Application.Puertos.Salida;
using Hormiguita.Domain.Envios;
using Hormiguita.Domain.Excepciones;

namespace Hormiguita.Application.Envios;

public sealed class RegistrarEnvioCasoUso(
    IParametrosTarifaRepository parametros,
    ICiudadRepository ciudades,
    IEnvioRepository envios,
    TimeProvider reloj) : IRegistrarEnvio
{
    public async Task<EnvioResponse> EjecutarAsync(RegistrarEnvioRequest request, string usuario, CancellationToken ct)
    {
        var politica = await parametros.ObtenerPoliticaAsync(ct);
        var remitente = await CrearIntervinienteAsync(request.Remitente, "remitente", ct);
        var destinatario = await CrearIntervinienteAsync(request.Destinatario, "destinatario", ct);

        var p = request.Paquete;
        var dimensiones = Dimensiones.Crear(p.LargoM, p.AnchoM, p.AltoM);

        var envio = Envio.Registrar(remitente, destinatario, p.PesoKg, dimensiones, p.ValorDeclarado,
            politica, usuario, reloj.GetUtcNow());

        var guardado = await envios.RegistrarAsync(envio, ct);
        return EnvioMapper.ADetalle(guardado);
    }

    private async Task<Interviniente> CrearIntervinienteAsync(IntervinienteRequest r, string rol, CancellationToken ct)
    {
        var ciudad = await ciudades.ObtenerPorCodigoAsync(r.CiudadCodigo, ct)
                     ?? throw new DatoInvalidoException($"{rol}.ciudadCodigo",
                         $"La ciudad '{r.CiudadCodigo}' del {rol} no existe en el catálogo.");

        return Interviniente.Crear(rol, r.TipoDocumento!.Value, r.NumeroDocumento.Trim(),
            r.PrimerNombre.Trim(), r.SegundoNombre?.Trim(), r.PrimerApellido.Trim(), r.SegundoApellido?.Trim(),
            ciudad.Codigo, ciudad.Nombre, r.Direccion.Trim(), r.Telefono.Trim());
    }
}

public sealed class ObtenerEnvioCasoUso(IEnvioRepository envios) : IObtenerEnvio
{
    public async Task<EnvioResponse> EjecutarAsync(long numeroRemesa, CancellationToken ct)
    {
        var envio = await envios.ObtenerPorRemesaAsync(numeroRemesa, ct)
                    ?? throw new RecursoNoEncontradoException("una remesa", numeroRemesa);
        return EnvioMapper.ADetalle(envio);
    }
}

public sealed class ListarEnviosCasoUso(IEnvioRepository envios) : IListarEnvios
{
    public async Task<IReadOnlyList<EnvioResumenResponse>> EjecutarAsync(CancellationToken ct) =>
        (await envios.ListarAsync(ct)).Select(EnvioMapper.AResumen).ToList();
}