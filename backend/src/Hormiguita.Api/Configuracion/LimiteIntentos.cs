using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Hormiguita.Api.Configuracion;

public static class LimiteIntentos
{
    public const string PoliticaLogin = "login";

    public static IServiceCollection AddLimiteIntentos(this IServiceCollection services)
    {
        services.AddRateLimiter(o =>
        {
            o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            o.AddPolicy(PoliticaLogin, http => RateLimitPartition.GetFixedWindowLimiter(
                http.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 5,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0
                }));

            o.OnRejected = async (ctx, ct) =>
            {
                if (ctx.Lease.TryGetMetadata(MetadataName.RetryAfter, out var espera))
                    ctx.HttpContext.Response.Headers.RetryAfter = ((int)espera.TotalSeconds).ToString();

                var servicio = ctx.HttpContext.RequestServices.GetRequiredService<IProblemDetailsService>();
                await servicio.WriteAsync(new ProblemDetailsContext
                {
                    HttpContext = ctx.HttpContext,
                    ProblemDetails = new ProblemDetails
                    {
                        Status = StatusCodes.Status429TooManyRequests,
                        Title = "Demasiados intentos",
                        Detail = "Hiciste demasiados intentos de inicio de sesión. Espera un minuto e intenta de nuevo.",
                        Extensions = { ["codigo"] = "DEMASIADOS_INTENTOS" }
                    }
                });
            };
        });
        return services;
    }
}