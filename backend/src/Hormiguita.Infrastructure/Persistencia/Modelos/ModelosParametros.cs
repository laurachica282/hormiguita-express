namespace Hormiguita.Infrastructure.Persistencia.Modelos;

public sealed class ParametroTarifa
{
    public string Codigo { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public string Descripcion { get; set; } = string.Empty;
}

public sealed class RangoValorDeclaradoRegistro
{
    public string Codigo { get; set; } = string.Empty;
    public decimal Desde { get; set; }
    public decimal Hasta { get; set; }
    public decimal Porcentaje { get; set; }
}

public static class CodigosParametro
{
    public const string TarifaBase = "TARIFA_BASE";
    public const string PesoBaseKg = "PESO_BASE_KG";
    public const string ValorKgAdicional = "VALOR_KG_ADICIONAL";
    public const string VolumenMaximoM3 = "VOLUMEN_MAXIMO_M3";
    public const string ValorDeclaradoMaximo = "VALOR_DECLARADO_MAXIMO";
    public const string TasaIva = "TASA_IVA";
}