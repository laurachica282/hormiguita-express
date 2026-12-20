using Hormiguita.Application.Auth;
using Hormiguita.Domain.Excepciones;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Hormiguita.Api.Errores;

public sealed class ManejadorGlobalExcepciones(
    IProblemDetailsService problemDetails,
    ILogger<ManejadorGlobalExcepciones> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception ex, CancellationToken ct)
    {
        var (status, titulo, codigo) = ex switch
        {
            DatoInvalidoException e => (StatusCodes.Status400BadRequest, "Datos inválidos", e.Codigo),
            CredencialesInvalidasException => (StatusCodes.Status401Unauthorized, "Credenciales inválidas", "CREDENCIALES_INVALIDAS"),
            UnauthorizedAccessException => (StatusCodes.Status403Forbidden, "Acceso denegado", "ACCESO_DENEGADO"),
            RecursoNoEncontradoException e => (StatusCodes.Status404NotFound, "Recurso no encontrado", e.Codigo),
            ReglaNegocioException e => (StatusCodes.Status422UnprocessableEntity, "Regla de negocio incumplida", e.Codigo),
            _ => (StatusCodes.Status500InternalServerError, "Error interno", "ERROR_INTERNO")
        };

        if (status >= 500) logger.LogError(ex, "Error no controlado");
        else logger.LogWarning("Error controlado {Codigo}: {Mensaje}", codigo, ex.Message);

        var problema = new ProblemDetails
        {
            Status = status,
            Title = titulo,
            Detail = status >= 500 ? "Ocurrió un error inesperado. Intenta de nuevo más tarde." : ex.Message,
            Extensions = { ["codigo"] = codigo }
        };
        if (ex is DatoInvalidoException dato) problema.Extensions["campo"] = dato.Campo;

        http.Response.StatusCode = status;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = http,
            Exception = ex,
            ProblemDetails = problema
        });
    }
}