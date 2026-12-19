using Hormiguita.Domain.Envios;
using Hormiguita.Domain.Excepciones;
using Hormiguita.Domain.Tarifas;

namespace Hormiguita.Domain.Tests;

public class CalculadoraLiquidacionTests
{
    private static PoliticaTarifaria Politica(decimal tarifaBase = 45000m, decimal iva = 19m) => new(
        tarifaBase, 5m, 2000m, 1.2m, 1500000m, iva,
        [
            new RangoValorDeclarado(0m, 100000m, 1.0m),
            new RangoValorDeclarado(100000m, 500000m, 1.5m),
            new RangoValorDeclarado(500000m, 750000m, 2.5m),
            new RangoValorDeclarado(750000m, 1000000m, 3.0m),
            new RangoValorDeclarado(1000000m, 1500000m, 4.0m)
        ]);

    public static IEnumerable<object[]> EjemplosDelPdf =>
    [
        [4m,  0.4m, 0.3m, 0.2m, 80000m,   45000m, 450m,  8635.50m,  54085.50m],
        [8m,  0.5m, 0.5m, 0.4m, 600000m,  51000m, 1275m, 9932.25m,  62207.25m],
        [15m, 1.0m, 1.0m, 1.0m, 1200000m, 65000m, 2600m, 12844m,    80444m]
    ];

    [Theory]
    [MemberData(nameof(EjemplosDelPdf))]
    public void Liquidar_EjemplosDelPdf_DanExacto(
        decimal peso, decimal largo, decimal ancho, decimal alto, decimal valorDeclarado,
        decimal bruto, decimal cargo, decimal iva, decimal total)
    {
        var r = CalculadoraLiquidacion.Liquidar(peso, Dimensiones.Crear(largo, ancho, alto), valorDeclarado, Politica());

        Assert.Equal(bruto, r.ValorBruto);
        Assert.Equal(cargo, r.CargoValorDeclarado);
        Assert.Equal(iva, r.Iva);
        Assert.Equal(total, r.Total);
    }

    [Theory]
    [InlineData(100000, 1.0)]
    [InlineData(100001, 1.5)]
    [InlineData(1500000, 4.0)]
    public void Liquidar_LimitesDeRangos(double valorDeclarado, double porcentaje)
    {
        var r = CalculadoraLiquidacion.Liquidar(1m, Dimensiones.Crear(0.1m, 0.1m, 0.1m), (decimal)valorDeclarado, Politica());
        Assert.Equal((decimal)porcentaje, r.PorcentajeRecargo);
    }

    [Fact]
    public void Liquidar_FraccionDeKilo_SeCobraCompleta()
    {
        var r = CalculadoraLiquidacion.Liquidar(5.2m, Dimensiones.Crear(0.1m, 0.1m, 0.1m), 50000m, Politica());
        Assert.Equal(47000m, r.ValorBruto);
    }

    [Fact]
    public void Liquidar_ValorDeclaradoSobreElTope_Bloquea()
    {
        Assert.Throws<ValorDeclaradoExcedidoException>(() =>
            CalculadoraLiquidacion.Liquidar(1m, Dimensiones.Crear(0.1m, 0.1m, 0.1m), 1500001m, Politica()));
    }

    [Fact]
    public void Liquidar_VolumenSobreElLimite_Bloquea()
    {
        Assert.Throws<VolumenExcedidoException>(() =>
            CalculadoraLiquidacion.Liquidar(10m, Dimensiones.Crear(1.5m, 1.0m, 0.9m), 50000m, Politica()));
    }

    [Fact]
    public void Liquidar_VolumenExactoEnElLimite_SePermite()
    {
        var r = CalculadoraLiquidacion.Liquidar(10m, Dimensiones.Crear(1.2m, 1.0m, 1.0m), 50000m, Politica());
        Assert.Equal(1.2m, r.VolumenM3);
    }

    [Fact]
    public void Dimensiones_ConMedidaCero_EsInvalida()
    {
        Assert.Throws<DatoInvalidoException>(() => Dimensiones.Crear(0m, 1m, 1m));
    }

    [Fact]
    public void Liquidar_SiCambianLosParametros_CambiaElResultado()
    {
        var r = CalculadoraLiquidacion.Liquidar(4m, Dimensiones.Crear(0.4m, 0.3m, 0.2m), 80000m,
            Politica(tarifaBase: 50000m, iva: 10m));

        Assert.Equal(55550m, r.Total);
    }
}