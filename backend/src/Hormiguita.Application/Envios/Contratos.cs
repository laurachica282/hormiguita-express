using System.ComponentModel.DataAnnotations;
using Hormiguita.Domain.Comun;

namespace Hormiguita.Application.Envios;

public sealed class IntervinienteRequest : IValidatableObject
{
    [Required(ErrorMessage = "El tipo de documento es obligatorio.")]
    public TipoDocumento? TipoDocumento { get; init; }

    [Required(ErrorMessage = "El número de documento es obligatorio."), StringLength(15)]
    public string NumeroDocumento { get; init; } = string.Empty;

    [Required(ErrorMessage = "El primer nombre es obligatorio."), StringLength(40)]
    [RegularExpression(PatronesTexto.SoloLetras, ErrorMessage = "El primer nombre solo admite letras.")]
    public string PrimerNombre { get; init; } = string.Empty;

    [StringLength(40)]
    [RegularExpression(PatronesTexto.SoloLetras, ErrorMessage = "El segundo nombre solo admite letras.")]
    public string? SegundoNombre { get; init; }

    [Required(ErrorMessage = "El primer apellido es obligatorio."), StringLength(40)]
    [RegularExpression(PatronesTexto.SoloLetras, ErrorMessage = "El primer apellido solo admite letras.")]
    public string PrimerApellido { get; init; } = string.Empty;

    [StringLength(40)]
    [RegularExpression(PatronesTexto.SoloLetras, ErrorMessage = "El segundo apellido solo admite letras.")]
    public string? SegundoApellido { get; init; }

    [Required(ErrorMessage = "La ciudad es obligatoria.")]
    [RegularExpression(PatronesTexto.CodigoCiudad, ErrorMessage = "Código de ciudad inválido.")]
    public string CiudadCodigo { get; init; } = string.Empty;

    [Required(ErrorMessage = "La dirección es obligatoria."), StringLength(120)]
    [RegularExpression(PatronesTexto.Direccion, ErrorMessage = "La dirección solo admite letras, números, espacios, # y -.")]
    public string Direccion { get; init; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [StringLength(15, MinimumLength = 7, ErrorMessage = "El teléfono debe tener entre 7 y 15 dígitos.")]
    [RegularExpression(PatronesTexto.SoloDigitos, ErrorMessage = "El teléfono solo admite dígitos.")]
    public string Telefono { get; init; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (TipoDocumento is { } tipo && !PatronesTexto.Cumple(NumeroDocumento, PatronesTexto.PatronDocumento(tipo)))
            yield return new ValidationResult(PatronesTexto.DescripcionDocumento(tipo), [nameof(NumeroDocumento)]);
    }
}

public sealed class PaqueteRequest
{
    [Range(0.001, 100000, ErrorMessage = "El peso debe ser mayor que 0.")]
    public decimal PesoKg { get; init; }

    [Range(0.001, 100, ErrorMessage = "El largo debe ser mayor que 0.")]
    public decimal LargoM { get; init; }

    [Range(0.001, 100, ErrorMessage = "El ancho debe ser mayor que 0.")]
    public decimal AnchoM { get; init; }

    [Range(0.001, 100, ErrorMessage = "El alto debe ser mayor que 0.")]
    public decimal AltoM { get; init; }

    [Range(1, double.MaxValue, ErrorMessage = "El valor declarado debe ser mayor que 0.")]
    public decimal ValorDeclarado { get; init; }
}

public sealed class RegistrarEnvioRequest
{
    [Required] public IntervinienteRequest Remitente { get; init; } = null!;
    [Required] public IntervinienteRequest Destinatario { get; init; } = null!;
    [Required] public PaqueteRequest Paquete { get; init; } = null!;
}

public sealed record IntervinienteResponse(
    string TipoDocumento, string NumeroDocumento, string PrimerNombre, string? SegundoNombre,
    string PrimerApellido, string? SegundoApellido, string NombreCompleto,
    string CiudadCodigo, string CiudadNombre, string Direccion, string Telefono);

public sealed record PaqueteResponse(
    decimal PesoKg, decimal LargoM, decimal AnchoM, decimal AltoM, decimal VolumenM3, decimal ValorDeclarado);

public sealed record LiquidacionResponse(
    decimal KgAdicionales, decimal ValorBruto, decimal PorcentajeRecargo, decimal CargoValorDeclarado,
    decimal Subtotal, decimal PorcentajeIva, decimal Iva, decimal Total);

public sealed record EnvioResponse(
    long NumeroRemesa, DateTimeOffset FechaRegistro, string RegistradoPor,
    IntervinienteResponse Remitente, IntervinienteResponse Destinatario,
    PaqueteResponse Paquete, LiquidacionResponse Liquidacion);

public sealed record EnvioResumenResponse(
    long NumeroRemesa, DateTimeOffset FechaRegistro,
    string OrigenCiudad, string OrigenDireccion, string DestinoCiudad, string DestinoDireccion,
    decimal PesoKg, decimal ValorDeclarado, decimal Total);