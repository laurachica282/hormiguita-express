using Hormiguita.Domain.Comun;

namespace Hormiguita.Domain.Envios;

public sealed class Interviniente
{
    private Interviniente() { }

    public TipoDocumento TipoDocumento { get; private set; }
    public string NumeroDocumento { get; private set; } = string.Empty;
    public string PrimerNombre { get; private set; } = string.Empty;
    public string? SegundoNombre { get; private set; }
    public string PrimerApellido { get; private set; } = string.Empty;
    public string? SegundoApellido { get; private set; }
    public string CiudadCodigo { get; private set; } = string.Empty;
    public string CiudadNombre { get; private set; } = string.Empty;
    public string Direccion { get; private set; } = string.Empty;
    public string Telefono { get; private set; } = string.Empty;

    public string NombreCompleto => string.Join(' ',
        new[] { PrimerNombre, SegundoNombre, PrimerApellido, SegundoApellido }
            .Where(s => !string.IsNullOrWhiteSpace(s)));

    public static Interviniente Crear(
        string rol, TipoDocumento tipo, string numeroDocumento,
        string primerNombre, string? segundoNombre, string primerApellido, string? segundoApellido,
        string ciudadCodigo, string ciudadNombre, string direccion, string telefono)
    {
        PatronesTexto.Exigir(numeroDocumento, PatronesTexto.PatronDocumento(tipo), $"{rol}.numeroDocumento",
            PatronesTexto.DescripcionDocumento(tipo));
        PatronesTexto.Exigir(primerNombre, PatronesTexto.SoloLetras, $"{rol}.primerNombre", "El primer nombre solo admite letras.");
        PatronesTexto.Exigir(primerApellido, PatronesTexto.SoloLetras, $"{rol}.primerApellido", "El primer apellido solo admite letras.");
        if (!string.IsNullOrWhiteSpace(segundoNombre))
            PatronesTexto.Exigir(segundoNombre, PatronesTexto.SoloLetras, $"{rol}.segundoNombre", "El segundo nombre solo admite letras.");
        if (!string.IsNullOrWhiteSpace(segundoApellido))
            PatronesTexto.Exigir(segundoApellido, PatronesTexto.SoloLetras, $"{rol}.segundoApellido", "El segundo apellido solo admite letras.");
        PatronesTexto.Exigir(ciudadCodigo, PatronesTexto.CodigoCiudad, $"{rol}.ciudadCodigo", "La ciudad es obligatoria.");
        PatronesTexto.Exigir(direccion, PatronesTexto.Direccion, $"{rol}.direccion", "La dirección solo admite letras, números, espacios, # y -.");
        PatronesTexto.Exigir(telefono, PatronesTexto.SoloDigitos, $"{rol}.telefono", "El teléfono solo admite dígitos.");

        return new Interviniente
        {
            TipoDocumento = tipo,
            NumeroDocumento = numeroDocumento,
            PrimerNombre = primerNombre,
            SegundoNombre = string.IsNullOrWhiteSpace(segundoNombre) ? null : segundoNombre,
            PrimerApellido = primerApellido,
            SegundoApellido = string.IsNullOrWhiteSpace(segundoApellido) ? null : segundoApellido,
            CiudadCodigo = ciudadCodigo,
            CiudadNombre = ciudadNombre,
            Direccion = direccion,
            Telefono = telefono
        };
    }
}