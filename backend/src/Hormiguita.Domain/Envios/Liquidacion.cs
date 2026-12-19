namespace Hormiguita.Domain.Envios;

public sealed class Liquidacion
{
    private Liquidacion() { }

    internal Liquidacion(
        decimal volumenM3, decimal kgAdicionales, decimal valorBruto, decimal porcentajeRecargo,
        decimal cargoValorDeclarado, decimal subtotal, decimal porcentajeIva, decimal iva, decimal total)
    {
        VolumenM3 = volumenM3;
        KgAdicionales = kgAdicionales;
        ValorBruto = valorBruto;
        PorcentajeRecargo = porcentajeRecargo;
        CargoValorDeclarado = cargoValorDeclarado;
        Subtotal = subtotal;
        PorcentajeIva = porcentajeIva;
        Iva = iva;
        Total = total;
    }

    public decimal VolumenM3 { get; private set; }
    public decimal KgAdicionales { get; private set; }
    public decimal ValorBruto { get; private set; }
    public decimal PorcentajeRecargo { get; private set; }
    public decimal CargoValorDeclarado { get; private set; }
    public decimal Subtotal { get; private set; }
    public decimal PorcentajeIva { get; private set; }
    public decimal Iva { get; private set; }
    public decimal Total { get; private set; }
}