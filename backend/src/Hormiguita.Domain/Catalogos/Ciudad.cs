namespace Hormiguita.Domain.Catalogos;

public sealed class Ciudad(string codigo, string nombre, string departamento)
{
    public string Codigo { get; private set; } = codigo;
    public string Nombre { get; private set; } = nombre;
    public string Departamento { get; private set; } = departamento;
}