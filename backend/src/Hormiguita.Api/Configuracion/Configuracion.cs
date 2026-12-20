using Hormiguita.Application.Puertos.Entrada;
using Hormiguita.Application.Puertos.Salida;

namespace Hormiguita.Application.Configuracion;

public sealed record RangoValorDeclaradoResponse(decimal Desde, decimal Hasta, decimal Porcentaje);

public sealed record ConfiguracionTarifasResponse(
    decimal TarifaBase, decimal PesoBaseKg, decimal ValorKgAdicional, decimal VolumenMaximoM3,
    decimal ValorDeclaradoMaximo, decimal TasaIva, IReadOnlyList<RangoValorDeclaradoResponse> RangosValorDeclarado);

public sealed record CiudadResponse(string Codigo, string Nombre, string Departamento);

public sealed class ObtenerConfiguracionTarifasCasoUso(IParametrosTarifaRepository parametros) : IObtenerConfiguracionTarifas
{
    public async Task<ConfiguracionTarifasResponse> EjecutarAsync(CancellationToken ct)
    {
        var p = await parametros.ObtenerPoliticaAsync(ct);
        return new ConfiguracionTarifasResponse(p.TarifaBase, p.PesoBaseKg, p.ValorKgAdicional, p.VolumenMaximoM3,
            p.ValorDeclaradoMaximo, p.TasaIvaPorcentaje,
            p.Rangos.Select(r => new RangoValorDeclaradoResponse(r.Desde, r.Hasta, r.Porcentaje)).ToList());
    }
}

public sealed class ListarCiudadesCasoUso(ICiudadRepository ciudades) : IListarCiudades
{
    public async Task<IReadOnlyList<CiudadResponse>> EjecutarAsync(CancellationToken ct) =>
        (await ciudades.ListarAsync(ct)).Select(c => new CiudadResponse(c.Codigo, c.Nombre, c.Departamento)).ToList();
}