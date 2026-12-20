using Hormiguita.Domain.Catalogos;
using Hormiguita.Domain.Envios;
using Hormiguita.Domain.Usuarios;
using Hormiguita.Infrastructure.Persistencia.Modelos;
using Microsoft.EntityFrameworkCore;

namespace Hormiguita.Infrastructure.Persistencia;

public sealed class HormiguitaDbContext(DbContextOptions<HormiguitaDbContext> options) : DbContext(options)
{
    public const string SecuenciaRemesa = "seq_numero_remesa";

    public DbSet<Envio> Envios => Set<Envio>();
    public DbSet<Ciudad> Ciudades => Set<Ciudad>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<ParametroTarifa> ParametrosTarifa => Set<ParametroTarifa>();
    public DbSet<RangoValorDeclaradoRegistro> RangosValorDeclarado => Set<RangoValorDeclaradoRegistro>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasSequence<long>(SecuenciaRemesa).StartsAt(1000001).IncrementsBy(1);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HormiguitaDbContext).Assembly);
    }
}