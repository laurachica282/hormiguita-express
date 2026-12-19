using System;
using System.Collections.Generic;
using System.Text;

namespace Hormiguita.Domain.Excepciones;

public abstract class DominioException(string codigo, string mensaje) : Exception(mensaje)
{
    public string Codigo { get; } = codigo;
}

public sealed class DatoInvalidoException(string campo, string mensaje)
    : DominioException("DATO_INVALIDO", mensaje)
{
    public string Campo { get; } = campo;
}

public class ReglaNegocioException(string codigo, string mensaje)
    : DominioException(codigo, mensaje);

public sealed class VolumenExcedidoException(decimal volumen, decimal maximo)
    : ReglaNegocioException("VOLUMEN_EXCEDIDO",
        $"El paquete mide {volumen} m³ y el máximo es {maximo} m³. Venta bloqueada.");

public sealed class ValorDeclaradoExcedidoException(decimal valor, decimal maximo)
    : ReglaNegocioException("VALOR_DECLARADO_EXCEDIDO",
        $"El valor declarado ({valor:N0}) supera el tope de {maximo:N0}. Venta bloqueada.");

public sealed class RecursoNoEncontradoException(string recurso, object id)
    : DominioException("NO_ENCONTRADO", $"No existe {recurso} con identificador '{id}'.");

public sealed class ValorDeclaradoSinRangoException(decimal valor)
    : ReglaNegocioException("VALOR_DECLARADO_SIN_RANGO",
        $"No hay un porcentaje configurado para el valor declarado {valor:N0}.");
