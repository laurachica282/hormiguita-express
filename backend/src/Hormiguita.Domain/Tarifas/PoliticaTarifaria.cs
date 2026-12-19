namespace Hormiguita.Domain.Tarifas;

public sealed record RangoValorDeclarado(decimal Desde, decimal Hasta, decimal Porcentaje)
{
    public bool Contiene(decimal valor) => valor > Desde && valor <= Hasta;
}

public sealed class PoliticaTarifaria
{
    public PoliticaTarifaria(
        decimal tarifaBase,
        decimal pesoBaseKg,
        decimal valorKgAdicional,
        decimal volumenMaximoM3,
        decimal valorDeclaradoMaximo,
        decimal tasaIvaPorcentaje,
        IEnumerable<RangoValorDeclarado> rangos)
    {
        if (tarifaBase <= 0 || pesoBaseKg <= 0 || valorKgAdicional < 0 ||
            volumenMaximoM3 <= 0 || valorDeclaradoMaximo <= 0 || tasaIvaPorcentaje < 0)
            throw new InvalidOperationException("La configuración de tarifas tiene valores inválidos.");

        var lista = rangos.OrderBy(r => r.Desde).ToList();
        if (lista.Count == 0)
            throw new InvalidOperationException("No hay rangos de valor declarado configurados.");

        TarifaBase = tarifaBase;
        PesoBaseKg = pesoBaseKg;
        ValorKgAdicional = valorKgAdicional;
        VolumenMaximoM3 = volumenMaximoM3;
        ValorDeclaradoMaximo = valorDeclaradoMaximo;
        TasaIvaPorcentaje = tasaIvaPorcentaje;
        Rangos = lista;
    }

    public decimal TarifaBase { get; }
    public decimal PesoBaseKg { get; }
    public decimal ValorKgAdicional { get; }
    public decimal VolumenMaximoM3 { get; }
    public decimal ValorDeclaradoMaximo { get; }
    public decimal TasaIvaPorcentaje { get; }
    public IReadOnlyList<RangoValorDeclarado> Rangos { get; }
}