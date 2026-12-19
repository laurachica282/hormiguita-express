using Hormiguita.Domain.Tarifas;

namespace Hormiguita.Domain.Envios;

public sealed class Envio
{
    private Envio() { }

    public Guid Id { get; private set; }
    public long NumeroRemesa { get; private set; }
    public Interviniente Remitente { get; private set; } = null!;
    public Interviniente Destinatario { get; private set; } = null!;
    public decimal PesoKg { get; private set; }
    public Dimensiones Dimensiones { get; private set; } = null!;
    public decimal ValorDeclarado { get; private set; }
    public Liquidacion Liquidacion { get; private set; } = null!;
    public DateTimeOffset FechaRegistro { get; private set; }
    public string RegistradoPor { get; private set; } = string.Empty;

    public static Envio Registrar(
        Interviniente remitente, Interviniente destinatario, decimal pesoKg, Dimensiones dimensiones,
        decimal valorDeclarado, PoliticaTarifaria politica, string registradoPor, DateTimeOffset ahora)
    {
        ArgumentNullException.ThrowIfNull(remitente);
        ArgumentNullException.ThrowIfNull(destinatario);

        var liquidacion = CalculadoraLiquidacion.Liquidar(pesoKg, dimensiones, valorDeclarado, politica);

        return new Envio
        {
            Id = Guid.CreateVersion7(),
            Remitente = remitente,
            Destinatario = destinatario,
            PesoKg = pesoKg,
            Dimensiones = dimensiones,
            ValorDeclarado = valorDeclarado,
            Liquidacion = liquidacion,
            FechaRegistro = ahora,
            RegistradoPor = registradoPor
        };
    }
}