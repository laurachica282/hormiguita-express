using Hormiguita.Application.Puertos.Salida;
using Hormiguita.Domain.Catalogos;
using Hormiguita.Domain.Envios;
using Hormiguita.Domain.Tarifas;
using Hormiguita.Domain.Usuarios;
using Hormiguita.Infrastructure.Persistencia.Modelos;
using Microsoft.EntityFrameworkCore;

namespace Hormiguita.Infrastructure.Persistencia.Repositorios;

internal sealed class ParametrosTarifaRepositorio(HormiguitaDbContext db) : IParametrosTarifaRepository
{
    public async Task<PoliticaTarifaria> ObtenerPoliticaAsync(CancellationToken ct)
    {
        var valores = await db.ParametrosTarifa.AsNoTracking().ToDictionaryAsync(p => p.Codigo, p => p.Valor, ct);
        var rangos = await db.RangosValorDeclarado.AsNoTracking().OrderBy(r => r.Desde).ToListAsync(ct);

        decimal Leer(string codigo) => valores.TryGetValue(codigo, out var v)
            ? v
            : throw new InvalidOperationException($"Falta el parámetro '{codigo}' en la tabla parametros_tarifa.");

        return new PoliticaTarifaria(
            Leer(CodigosParametro.TarifaBase),
            Leer(CodigosParametro.PesoBaseKg),
            Leer(CodigosParametro.ValorKgAdicional),
            Leer(CodigosParametro.VolumenMaximoM3),
            Leer(CodigosParametro.ValorDeclaradoMaximo),
            Leer(CodigosParametro.TasaIva),
            rangos.Select(r => new RangoValorDeclarado(r.Desde, r.Hasta, r.Porcentaje)));
    }
}

internal sealed class EnvioRepositorio(HormiguitaDbContext db) : IEnvioRepository
{
    public async Task<Envio> RegistrarAsync(Envio envio, CancellationToken ct)
    {
        db.Envios.Add(envio);
        await db.SaveChangesAsync(ct);
        return envio;
    }

    public Task<Envio?> ObtenerPorRemesaAsync(long numeroRemesa, CancellationToken ct) =>
        db.Envios.AsNoTracking().FirstOrDefaultAsync(e => e.NumeroRemesa == numeroRemesa, ct);

    public async Task<IReadOnlyList<Envio>> ListarAsync(CancellationToken ct) =>
        await db.Envios.AsNoTracking().OrderByDescending(e => e.NumeroRemesa).ToListAsync(ct);
}

internal sealed class CiudadRepositorio(HormiguitaDbContext db) : ICiudadRepository
{
    public async Task<IReadOnlyList<Ciudad>> ListarAsync(CancellationToken ct) =>
        await db.Ciudades.AsNoTracking().OrderBy(c => c.Nombre).ToListAsync(ct);

    public Task<Ciudad?> ObtenerPorCodigoAsync(string codigo, CancellationToken ct) =>
        db.Ciudades.AsNoTracking().FirstOrDefaultAsync(c => c.Codigo == codigo, ct);
}

internal sealed class UsuarioRepositorio(HormiguitaDbContext db) : IUsuarioRepository
{
    public Task<Usuario?> ObtenerPorNombreUsuarioAsync(string nombreUsuario, CancellationToken ct) =>
        db.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario, ct);
}