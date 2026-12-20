using System.Text;
using Hormiguita.Infrastructure.Seguridad;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Hormiguita.Api.Configuracion;

public static class SeguridadJwt
{
    public static IServiceCollection AddSeguridadJwt(this IServiceCollection services, IConfiguration configuration)
    {
        var o = configuration.GetSection(OpcionesJwt.Seccion).Get<OpcionesJwt>()
                ?? throw new InvalidOperationException("Falta la sección Jwt en appsettings.");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(jwt =>
            {
                jwt.MapInboundClaims = false;
                jwt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = o.Issuer,
                    ValidateAudience = true,
                    ValidAudience = o.Audience,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(o.ClaveFirma)),
                    ClockSkew = TimeSpan.FromSeconds(30),
                    NameClaimType = "unique_name",
                    RoleClaimType = "role"
                };

                jwt.Events = new JwtBearerEvents
                {
                    OnChallenge = async ctx =>
                    {
                        ctx.HandleResponse();
                        var vencido = ctx.AuthenticateFailure is SecurityTokenExpiredException;
                        await EscribirProblemaAsync(ctx.HttpContext, StatusCodes.Status401Unauthorized,
                            "No autenticado",
                            vencido ? "Tu sesión expiró. Inicia sesión de nuevo." : "Debes enviar un token JWT válido.",
                            vencido ? "TOKEN_EXPIRADO" : "TOKEN_AUSENTE_O_INVALIDO");
                    },
                    OnForbidden = ctx => EscribirProblemaAsync(ctx.HttpContext, StatusCodes.Status403Forbidden,
                        "Acceso denegado", "No tienes permisos para esta operación.", "ACCESO_DENEGADO")
                };
            });

        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        return services;
    }

    private static async Task EscribirProblemaAsync(HttpContext http, int status, string titulo, string detalle, string codigo)
    {
        http.Response.StatusCode = status;
        if (status == StatusCodes.Status401Unauthorized)
            http.Response.Headers.WWWAuthenticate = "Bearer";

        var servicio = http.RequestServices.GetRequiredService<IProblemDetailsService>();
        await servicio.WriteAsync(new ProblemDetailsContext
        {
            HttpContext = http,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = titulo,
                Detail = detalle,
                Extensions = { ["codigo"] = codigo }
            }
        });
    }
}