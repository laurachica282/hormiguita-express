namespace Hormiguita.Domain.Usuarios;

public sealed class Usuario(Guid id, string nombreUsuario, string nombreCompleto, string rol)
{
    public Guid Id { get; private set; } = id;
    public string NombreUsuario { get; private set; } = nombreUsuario;
    public string NombreCompleto { get; private set; } = nombreCompleto;
    public string Rol { get; private set; } = rol;
    public string PasswordHash { get; private set; } = string.Empty;

    public void EstablecerHash(string hash)
    {
        if (string.IsNullOrWhiteSpace(hash)) throw new ArgumentException("El hash no puede estar vacío.", nameof(hash));
        PasswordHash = hash;
    }
}