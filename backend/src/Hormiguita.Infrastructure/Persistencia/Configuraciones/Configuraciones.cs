using Hormiguita.Domain.Catalogos;
using Hormiguita.Domain.Envios;
using Hormiguita.Domain.Usuarios;
using Hormiguita.Infrastructure.Persistencia.Modelos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hormiguita.Infrastructure.Persistencia.Configuraciones;

internal sealed class EnvioConfiguracion : IEntityTypeConfiguration<Envio>
{
    public void Configure(EntityTypeBuilder<Envio> b)
    {
        b.ToTable("envios");
        b.HasKey(e => e.Id);

        b.Property(e => e.NumeroRemesa)
            .HasDefaultValueSql($"nextval('{HormiguitaDbContext.SecuenciaRemesa}')")
            .ValueGeneratedOnAdd();
        b.HasIndex(e => e.NumeroRemesa).IsUnique();

        b.Property(e => e.PesoKg).HasPrecision(10, 3);
        b.Property(e => e.ValorDeclarado).HasPrecision(18, 2);
        b.Property(e => e.RegistradoPor).HasMaxLength(50).IsRequired();

        b.OwnsOne(e => e.Remitente, ConfigurarInterviniente);
        b.OwnsOne(e => e.Destinatario, ConfigurarInterviniente);
        b.Navigation(e => e.Remitente).IsRequired();
        b.Navigation(e => e.Destinatario).IsRequired();

        b.OwnsOne(e => e.Dimensiones, d =>
        {
            d.Property(x => x.LargoM).HasPrecision(10, 3);
            d.Property(x => x.AnchoM).HasPrecision(10, 3);
            d.Property(x => x.AltoM).HasPrecision(10, 3);
        });
        b.Navigation(e => e.Dimensiones).IsRequired();

        b.OwnsOne(e => e.Liquidacion, l =>
        {
            l.Property(x => x.VolumenM3).HasPrecision(14, 6);
            l.Property(x => x.KgAdicionales).HasPrecision(10, 3);
            l.Property(x => x.ValorBruto).HasPrecision(18, 2);
            l.Property(x => x.PorcentajeRecargo).HasPrecision(6, 3);
            l.Property(x => x.CargoValorDeclarado).HasPrecision(18, 2);
            l.Property(x => x.Subtotal).HasPrecision(18, 2);
            l.Property(x => x.PorcentajeIva).HasPrecision(6, 3);
            l.Property(x => x.Iva).HasPrecision(18, 2);
            l.Property(x => x.Total).HasPrecision(18, 2);
        });
        b.Navigation(e => e.Liquidacion).IsRequired();
    }

    private static void ConfigurarInterviniente(OwnedNavigationBuilder<Envio, Interviniente> o)
    {
        o.Property(x => x.TipoDocumento).HasConversion<string>().HasMaxLength(10);
        o.Property(x => x.NumeroDocumento).HasMaxLength(15).IsRequired();
        o.Property(x => x.PrimerNombre).HasMaxLength(40).IsRequired();
        o.Property(x => x.SegundoNombre).HasMaxLength(40);
        o.Property(x => x.PrimerApellido).HasMaxLength(40).IsRequired();
        o.Property(x => x.SegundoApellido).HasMaxLength(40);
        o.Property(x => x.CiudadCodigo).HasMaxLength(5).IsRequired();
        o.Property(x => x.CiudadNombre).HasMaxLength(60).IsRequired();
        o.Property(x => x.Direccion).HasMaxLength(120).IsRequired();
        o.Property(x => x.Telefono).HasMaxLength(15).IsRequired();
    }
}

internal sealed class CiudadConfiguracion : IEntityTypeConfiguration<Ciudad>
{
    public void Configure(EntityTypeBuilder<Ciudad> b)
    {
        b.ToTable("ciudades");
        b.HasKey(c => c.Codigo);
        b.Property(c => c.Codigo).HasColumnName("codigo").HasMaxLength(5);
        b.Property(c => c.Nombre).HasColumnName("nombre").HasMaxLength(60).IsRequired();
        b.Property(c => c.Departamento).HasColumnName("departamento").HasMaxLength(60).IsRequired();
    }
}

internal sealed class UsuarioConfiguracion : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> b)
    {
        b.ToTable("usuarios");
        b.HasKey(u => u.Id);
        b.HasIndex(u => u.NombreUsuario).IsUnique();
        b.Property(u => u.NombreUsuario).HasMaxLength(50).IsRequired();
        b.Property(u => u.NombreCompleto).HasMaxLength(100).IsRequired();
        b.Property(u => u.Rol).HasMaxLength(30).IsRequired();
        b.Property(u => u.PasswordHash).HasMaxLength(500).IsRequired();
    }
}

internal sealed class ParametroTarifaConfiguracion : IEntityTypeConfiguration<ParametroTarifa>
{
    public void Configure(EntityTypeBuilder<ParametroTarifa> b)
    {
        b.ToTable("parametros_tarifa");
        b.HasKey(p => p.Codigo);
        b.Property(p => p.Codigo).HasColumnName("codigo").HasMaxLength(50);
        b.Property(p => p.Valor).HasColumnName("valor").HasPrecision(18, 4);
        b.Property(p => p.Descripcion).HasColumnName("descripcion").HasMaxLength(200);
    }
}

internal sealed class RangoValorDeclaradoConfiguracion : IEntityTypeConfiguration<RangoValorDeclaradoRegistro>
{
    public void Configure(EntityTypeBuilder<RangoValorDeclaradoRegistro> b)
    {
        b.ToTable("rangos_valor_declarado");
        b.HasKey(r => r.Codigo);
        b.Property(r => r.Codigo).HasColumnName("codigo").HasMaxLength(20);
        b.Property(r => r.Desde).HasColumnName("desde").HasPrecision(18, 2);
        b.Property(r => r.Hasta).HasColumnName("hasta").HasPrecision(18, 2);
        b.Property(r => r.Porcentaje).HasColumnName("porcentaje").HasPrecision(6, 3);
    }
}