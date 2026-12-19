using Hormiguita.Domain.Excepciones;
using Hormiguita.Domain.Tarifas;

namespace Hormiguita.Domain.Envios;

public static class CalculadoraLiquidacion
{
    public static Liquidacion Liquidar(decimal pesoKg, Dimensiones dimensiones, decimal valorDeclarado, PoliticaTarifaria politica)
    {
        ArgumentNullException.ThrowIfNull(dimensiones);
        ArgumentNullException.ThrowIfNull(politica);

        if (pesoKg <= 0) throw new DatoInvalidoException("paquete.pesoKg", "El peso debe ser mayor que 0.");
        if (valorDeclarado <= 0) throw new DatoInvalidoException("paquete.valorDeclarado", "El valor declarado debe ser mayor que 0.");

        var volumen = dimensiones.VolumenM3;
        if (volumen > politica.VolumenMaximoM3)
            throw new VolumenExcedidoException(volumen, politica.VolumenMaximoM3);

        if (valorDeclarado > politica.ValorDeclaradoMaximo)
            throw new ValorDeclaradoExcedidoException(valorDeclarado, politica.ValorDeclaradoMaximo);

        var rango = politica.Rangos.FirstOrDefault(r => r.Contiene(valorDeclarado))
                    ?? throw new ValorDeclaradoSinRangoException(valorDeclarado);

        var kgAdicionales = pesoKg > politica.PesoBaseKg ? Math.Ceiling(pesoKg - politica.PesoBaseKg) : 0m;
        var valorBruto = Redondear(politica.TarifaBase + kgAdicionales * politica.ValorKgAdicional);

        var cargo = Redondear(valorBruto * rango.Porcentaje / 100m);
        var subtotal = valorBruto + cargo;
        var iva = Redondear(subtotal * politica.TasaIvaPorcentaje / 100m);
        var total = subtotal + iva;

        return new Liquidacion(volumen, kgAdicionales, valorBruto, rango.Porcentaje, cargo,
            subtotal, politica.TasaIvaPorcentaje, iva, total);
    }

    private static decimal Redondear(decimal valor) => Math.Round(valor, 2, MidpointRounding.AwayFromZero);
}