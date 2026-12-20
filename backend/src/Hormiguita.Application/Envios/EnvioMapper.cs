using Hormiguita.Domain.Envios;

namespace Hormiguita.Application.Envios;

internal static class EnvioMapper
{
    public static EnvioResponse ADetalle(Envio e) => new(
        e.NumeroRemesa, e.FechaRegistro, e.RegistradoPor,
        AInterviniente(e.Remitente), AInterviniente(e.Destinatario),
        new PaqueteResponse(e.PesoKg, e.Dimensiones.LargoM, e.Dimensiones.AnchoM, e.Dimensiones.AltoM,
            e.Liquidacion.VolumenM3, e.ValorDeclarado),
        new LiquidacionResponse(e.Liquidacion.KgAdicionales, e.Liquidacion.ValorBruto, e.Liquidacion.PorcentajeRecargo,
            e.Liquidacion.CargoValorDeclarado, e.Liquidacion.Subtotal, e.Liquidacion.PorcentajeIva,
            e.Liquidacion.Iva, e.Liquidacion.Total));

    public static EnvioResumenResponse AResumen(Envio e) => new(
        e.NumeroRemesa, e.FechaRegistro,
        e.Remitente.CiudadNombre, e.Remitente.Direccion,
        e.Destinatario.CiudadNombre, e.Destinatario.Direccion,
        e.PesoKg, e.ValorDeclarado, e.Liquidacion.Total);

    private static IntervinienteResponse AInterviniente(Interviniente i) => new(
        i.TipoDocumento.ToString(), i.NumeroDocumento, i.PrimerNombre, i.SegundoNombre,
        i.PrimerApellido, i.SegundoApellido, i.NombreCompleto,
        i.CiudadCodigo, i.CiudadNombre, i.Direccion, i.Telefono);
}