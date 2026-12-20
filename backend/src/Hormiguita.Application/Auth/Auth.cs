using System.ComponentModel.DataAnnotations;
using Hormiguita.Application.Puertos.Entrada;
using Hormiguita.Application.Puertos.Salida;

namespace Hormiguita.Application.Auth;

public sealed class LoginRequest
{
    [Required(ErrorMessage = "El usuario es obligatorio."), StringLength(50)]
    public string Usuario { get; init; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria."), StringLength(100)]
    public string Contrasena { get; init; } = string.Empty;
}

public sealed record UsuarioResponse(string NombreUsuario, string NombreCompleto, string Rol);

public sealed record LoginResponse(string Token, DateTimeOffset ExpiraEn, UsuarioResponse Usuario);

public sealed class CredencialesInvalidasException() : Exception("Usuario o contraseña incorrectos.");

public sealed class AutenticarUsuarioCasoUso(
    IUsuarioRepository usuarios,
    IServicioContrasenas contrasenas,
    IGeneradorToken tokens) : IAutenticarUsuario
{
    public async Task<LoginResponse> EjecutarAsync(LoginRequest request, CancellationToken ct)
    {
        var usuario = await usuarios.ObtenerPorNombreUsuarioAsync(request.Usuario.Trim().ToLowerInvariant(), ct);

        if (usuario is null || !contrasenas.Verificar(usuario, request.Contrasena))
            throw new CredencialesInvalidasException();

        var token = tokens.Generar(usuario);
        return new LoginResponse(token.Token, token.ExpiraEn,
            new UsuarioResponse(usuario.NombreUsuario, usuario.NombreCompleto, usuario.Rol));
    }
}