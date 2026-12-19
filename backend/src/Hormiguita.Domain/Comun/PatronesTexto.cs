using System.Text.RegularExpressions;
using Hormiguita.Domain.Excepciones;

namespace Hormiguita.Domain.Comun;

public static class PatronesTexto
{
    private const string Letras = "A-Za-zÁÉÍÓÚÜÑáéíóúüñ";

    public const string SoloLetras = "^[" + Letras + "]+( [" + Letras + "]+)*$";
    public const string SoloDigitos = "^[0-9]+$";
    public const string Direccion = "^[A-Za-z0-9ÁÉÍÓÚÜÑáéíóúüñ#\\- ]+$";
    public const string CodigoCiudad = "^[0-9]{5}$";

    public static string PatronDocumento(TipoDocumento tipo) => tipo switch
    {
        TipoDocumento.CC => "^[0-9]{6,10}$",
        TipoDocumento.CE => "^[A-Za-z0-9]{6,12}$",
        TipoDocumento.NIT => "^[0-9]{9,10}$",
        TipoDocumento.Pasaporte => "^[A-Za-z0-9]{5,15}$",
        _ => throw new ArgumentOutOfRangeException(nameof(tipo))
    };

    public static string DescripcionDocumento(TipoDocumento tipo) => tipo switch
    {
        TipoDocumento.CC => "La cédula debe tener entre 6 y 10 dígitos.",
        TipoDocumento.CE => "La cédula de extranjería debe tener entre 6 y 12 letras o números.",
        TipoDocumento.NIT => "El NIT debe tener 9 o 10 dígitos, sin puntos ni guion.",
        TipoDocumento.Pasaporte => "El pasaporte debe tener entre 5 y 15 letras o números.",
        _ => "Documento inválido."
    };

    public static bool Cumple(string? valor, string patron) =>
        valor is not null && Regex.IsMatch(valor, patron, RegexOptions.None, TimeSpan.FromMilliseconds(100));

    internal static void Exigir(string? valor, string patron, string campo, string mensaje)
    {
        if (!Cumple(valor, patron)) throw new DatoInvalidoException(campo, mensaje);
    }
}