using System.Reflection;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Hormiguita.Api.Configuracion;

public static class SwaggerDocumentado
{
    public static IServiceCollection AddSwaggerDocumentado(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Hormiguita Express API",
                Version = "v1",
                Description = "1) POST /api/auth/login  2) Copia el token  3) Botón Authorize."
            });

            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Pega solo el token, sin la palabra Bearer."
            });
            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                    },
                    Array.Empty<string>()
                }
            });

            var xml = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
            if (File.Exists(xml)) c.IncludeXmlComments(xml);

            c.OperationFilter<EjemplosErrorOperationFilter>();
        });
        return services;
    }
}

internal sealed class EjemplosErrorOperationFilter : IOperationFilter
{
    private static readonly Dictionary<string, Func<IOpenApiAny>> Ejemplos = new()
    {
        ["400"] = () => Problema(400, "Datos inválidos", "El primer nombre solo admite letras.", "DATO_INVALIDO"),
        ["401"] = () => Problema(401, "No autenticado", "Debes enviar un token JWT válido.", "TOKEN_AUSENTE_O_INVALIDO"),
        ["404"] = () => Problema(404, "Recurso no encontrado", "No existe una remesa con identificador '999'.", "NO_ENCONTRADO"),
        ["422"] = () => Problema(422, "Regla de negocio incumplida",
            "El paquete mide 1.35 m³ y el máximo es 1.2 m³. Venta bloqueada.", "VOLUMEN_EXCEDIDO"),
        ["403"] = () => Problema(403, "Acceso denegado", "No tienes permisos para esta operación.", "ACCESO_DENEGADO"),
        ["429"] = () => Problema(429, "Demasiados intentos",
    "Hiciste demasiados intentos de inicio de sesión. Espera un minuto e intenta de nuevo.", "DEMASIADOS_INTENTOS"),
    };

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        foreach (var (codigo, respuesta) in operation.Responses)
        {
            if (!Ejemplos.TryGetValue(codigo, out var ejemplo)) continue;
            foreach (var media in respuesta.Content.Values) media.Example = ejemplo();
        }
    }

    private static OpenApiObject Problema(int status, string titulo, string detalle, string codigo) => new()
    {
        ["title"] = new OpenApiString(titulo),
        ["status"] = new OpenApiInteger(status),
        ["detail"] = new OpenApiString(detalle),
        ["codigo"] = new OpenApiString(codigo)
    };
}