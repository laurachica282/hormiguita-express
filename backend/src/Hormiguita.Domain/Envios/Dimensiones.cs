using Hormiguita.Domain.Excepciones;

namespace Hormiguita.Domain.Envios;

public sealed class Dimensiones
{
    private Dimensiones() { }

    public decimal LargoM { get; private set; }
    public decimal AnchoM { get; private set; }
    public decimal AltoM { get; private set; }

    public decimal VolumenM3 => Math.Round(LargoM * AnchoM * AltoM, 6, MidpointRounding.AwayFromZero);

    public static Dimensiones Crear(decimal largoM, decimal anchoM, decimal altoM)
    {
        if (largoM <= 0) throw new DatoInvalidoException("paquete.largoM", "El largo debe ser mayor que 0.");
        if (anchoM <= 0) throw new DatoInvalidoException("paquete.anchoM", "El ancho debe ser mayor que 0.");
        if (altoM <= 0) throw new DatoInvalidoException("paquete.altoM", "El alto debe ser mayor que 0.");
        return new Dimensiones { LargoM = largoM, AnchoM = anchoM, AltoM = altoM };
    }
}