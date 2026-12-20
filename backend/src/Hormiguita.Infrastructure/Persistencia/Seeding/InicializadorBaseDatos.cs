using System.Linq.Expressions;
using Hormiguita.Application.Puertos.Salida;
using Hormiguita.Domain.Catalogos;
using Hormiguita.Domain.Usuarios;
using Hormiguita.Infrastructure.Persistencia.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hormiguita.Infrastructure.Persistencia.Seeding;

public sealed class InicializadorBaseDatos(
    HormiguitaDbContext db,
    IServicioContrasenas contrasenas,
    ILogger<InicializadorBaseDatos> logger)
{
    public async Task EjecutarAsync(CancellationToken ct)
    {
        if (db.Database.GetMigrations().Any())
            await db.Database.MigrateAsync(ct);
        else
            await db.Database.EnsureCreatedAsync(ct);

        foreach (var p in DatosIniciales.Parametros)
            await InsertarSiNoExisteAsync(db.ParametrosTarifa, x => x.Codigo == p.Codigo, p, ct);

        foreach (var r in DatosIniciales.Rangos)
            await InsertarSiNoExisteAsync(db.RangosValorDeclarado, x => x.Codigo == r.Codigo, r, ct);

        foreach (var c in DatosIniciales.Ciudades)
            await InsertarSiNoExisteAsync(db.Ciudades, x => x.Codigo == c.Codigo, c, ct);

        await SembrarUsuariosAsync(ct);

        var insertados = await db.SaveChangesAsync(ct);
        logger.LogInformation("Seeding terminado. Registros nuevos: {Cantidad}", insertados);
    }

    private static async Task InsertarSiNoExisteAsync<T>(DbSet<T> tabla, Expression<Func<T, bool>> existe, T nuevo, CancellationToken ct)
        where T : class
    {
        if (!await tabla.AnyAsync(existe, ct)) tabla.Add(nuevo);
    }

    private async Task SembrarUsuariosAsync(CancellationToken ct)
    {
        foreach (var u in DatosIniciales.UsuariosPrueba)
        {
            if (await db.Usuarios.AnyAsync(x => x.NombreUsuario == u.NombreUsuario, ct)) continue;

            var usuario = new Usuario(Guid.CreateVersion7(), u.NombreUsuario, u.NombreCompleto, u.Rol);
            usuario.EstablecerHash(contrasenas.Hashear(usuario, u.Contrasena));
            db.Usuarios.Add(usuario);
        }
    }
}

internal static class DatosIniciales
{
    public static readonly (string NombreUsuario, string NombreCompleto, string Rol, string Contrasena)[] UsuariosPrueba =
        [
            ("operador", "Operador Logístico de Prueba", Roles.Operador, "Hormiga2026*"),
            ("coordinador", "Coordinadora Logística de Prueba", Roles.Coordinador, "Hormiga2026*")
        ];

    public static IEnumerable<ParametroTarifa> Parametros =>
    [
        new() { Codigo = CodigosParametro.TarifaBase, Valor = 45000m, Descripcion = "Tarifa base fija hasta el peso base (COP)" },
        new() { Codigo = CodigosParametro.PesoBaseKg, Valor = 5m, Descripcion = "Kilos incluidos en la tarifa base" },
        new() { Codigo = CodigosParametro.ValorKgAdicional, Valor = 2000m, Descripcion = "Valor por cada kg adicional (COP)" },
        new() { Codigo = CodigosParametro.VolumenMaximoM3, Valor = 1.2m, Descripcion = "Volumen máximo permitido (m³)" },
        new() { Codigo = CodigosParametro.ValorDeclaradoMaximo, Valor = 1500000m, Descripcion = "Tope de valor declarado (COP)" },
        new() { Codigo = CodigosParametro.TasaIva, Valor = 19m, Descripcion = "Tasa de IVA (%)" }
    ];

    public static IEnumerable<RangoValorDeclaradoRegistro> Rangos =>
    [
        new() { Codigo = "VD_01", Desde = 0m, Hasta = 100000m, Porcentaje = 1.0m },
        new() { Codigo = "VD_02", Desde = 100000m, Hasta = 500000m, Porcentaje = 1.5m },
        new() { Codigo = "VD_03", Desde = 500000m, Hasta = 750000m, Porcentaje = 2.5m },
        new() { Codigo = "VD_04", Desde = 750000m, Hasta = 1000000m, Porcentaje = 3.0m },
        new() { Codigo = "VD_05", Desde = 1000000m, Hasta = 1500000m, Porcentaje = 4.0m }
    ];

    public static IEnumerable<Ciudad> Ciudades =>
    [
        new("91001", "Leticia", "Amazonas"),
        new("05001", "Medellín", "Antioquia"),
        new("81001", "Arauca", "Arauca"),
        new("08001", "Barranquilla", "Atlántico"),
        new("11001", "Bogotá D.C.", "Bogotá D.C."),
        new("13001", "Cartagena", "Bolívar"),
        new("15001", "Tunja", "Boyacá"),
        new("17001", "Manizales", "Caldas"),
        new("18001", "Florencia", "Caquetá"),
        new("85001", "Yopal", "Casanare"),
        new("19001", "Popayán", "Cauca"),
        new("20001", "Valledupar", "Cesar"),
        new("27001", "Quibdó", "Chocó"),
        new("23001", "Montería", "Córdoba"),
        new("94001", "Inírida", "Guainía"),
        new("95001", "San José del Guaviare", "Guaviare"),
        new("41001", "Neiva", "Huila"),
        new("44001", "Riohacha", "La Guajira"),
        new("47001", "Santa Marta", "Magdalena"),
        new("50001", "Villavicencio", "Meta"),
        new("52001", "Pasto", "Nariño"),
        new("54001", "Cúcuta", "Norte de Santander"),
        new("86001", "Mocoa", "Putumayo"),
        new("63001", "Armenia", "Quindío"),
        new("66001", "Pereira", "Risaralda"),
        new("88001", "San Andrés", "San Andrés y Providencia"),
        new("68001", "Bucaramanga", "Santander"),
        new("70001", "Sincelejo", "Sucre"),
        new("73001", "Ibagué", "Tolima"),
        new("76001", "Cali", "Valle del Cauca"),
        new("97001", "Mitú", "Vaupés"),
        new("99001", "Puerto Carreño", "Vichada")
    ];
}