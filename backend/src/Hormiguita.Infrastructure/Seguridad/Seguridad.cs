using System.Security.Claims;
using System.Text;
using Hormiguita.Application.Puertos.Salida;
using Hormiguita.Domain.Usuarios;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Hormiguita.Infrastructure.Seguridad;

public sealed class OpcionesJwt
{
    public const string Seccion = "Jwt";
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string ClaveFirma { get; set; } = string.Empty;
    public int ExpiraEnMinutos { get; set; } = 60;
}

internal sealed class GeneradorTokenJwt(IOptions<OpcionesJwt> opciones, TimeProvider reloj) : IGeneradorToken
{
    public TokenEmitido Generar(Usuario usuario)
    {
        var o = opciones.Value;
        var ahora = reloj.GetUtcNow();
        var expira = ahora.AddMinutes(o.ExpiraEnMinutos);

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = o.Issuer,
            Audience = o.Audience,
            IssuedAt = ahora.UtcDateTime,
            NotBefore = ahora.UtcDateTime,
            Expires = expira.UtcDateTime,
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, usuario.NombreUsuario),
                new Claim("name", usuario.NombreCompleto),
                new Claim("role", usuario.Rol),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            ]),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(o.ClaveFirma)), SecurityAlgorithms.HmacSha256)
        };

        return new TokenEmitido(new JsonWebTokenHandler().CreateToken(descriptor), expira);
    }
}

internal sealed class ServicioContrasenas : IServicioContrasenas
{
    private readonly PasswordHasher<Usuario> _hasher = new();

    public string Hashear(Usuario usuario, string contrasena) => _hasher.HashPassword(usuario, contrasena);

    public bool Verificar(Usuario usuario, string contrasena) =>
        !string.IsNullOrEmpty(usuario.PasswordHash) &&
        _hasher.VerifyHashedPassword(usuario, usuario.PasswordHash, contrasena) != PasswordVerificationResult.Failed;
}