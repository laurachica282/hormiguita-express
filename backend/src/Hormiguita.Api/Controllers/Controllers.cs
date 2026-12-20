using Hormiguita.Application.Auth;
using Hormiguita.Application.Configuracion;
using Hormiguita.Application.Envios;
using Hormiguita.Application.Puertos.Entrada;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Hormiguita.Domain.Usuarios;
using Hormiguita.Api.Configuracion;
using Microsoft.AspNetCore.RateLimiting;    

namespace Hormiguita.Api.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public sealed class AuthController(IAutenticarUsuario autenticar) : ControllerBase
{
    /// <summary>Valida credenciales y devuelve un JWT firmado.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [EnableRateLimiting(LimiteIntentos.PoliticaLogin)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request, CancellationToken ct) =>
        Ok(await autenticar.EjecutarAsync(request, ct));
}

[ApiController]
[Route("api/envios")]
[Authorize]
[Produces("application/json")]
public sealed class EnviosController(IRegistrarEnvio registrar, IObtenerEnvio obtener) : ControllerBase
{
    /// <summary>Registra la venta. El backend recalcula todo.</summary>
    [HttpPost]
    [ProducesResponseType<EnvioResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<EnvioResponse>> Registrar([FromBody] RegistrarEnvioRequest request, CancellationToken ct)
    {
        var envio = await registrar.EjecutarAsync(request, User.Identity?.Name ?? "desconocido", ct);
        return CreatedAtAction(nameof(Obtener), new { numeroRemesa = envio.NumeroRemesa }, envio);
    }

    /// <summary>Consulta una remesa completa para imprimir guía o factura.</summary>
    [HttpGet("{numeroRemesa:long}")]
    [ProducesResponseType<EnvioResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EnvioResponse>> Obtener(long numeroRemesa, CancellationToken ct) =>
        Ok(await obtener.EjecutarAsync(numeroRemesa, ct));
}

[ApiController]
[Route("api/reportes")]
[Authorize(Roles = Roles.Coordinador)]
[Produces("application/json")]
public sealed class ReportesController(IListarEnvios listar) : ControllerBase
{
    /// <summary>Todas las ventas registradas, más recientes primero.</summary>
    [HttpGet("ventas")] 
    [ProducesResponseType<IReadOnlyList<EnvioResumenResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<EnvioResumenResponse>>> Ventas(CancellationToken ct) =>
        Ok(await listar.EjecutarAsync(ct));
}

[ApiController]
[Route("api/configuracion")]
[Authorize]
[Produces("application/json")]
public sealed class ConfiguracionController(IObtenerConfiguracionTarifas tarifas, IListarCiudades ciudades) : ControllerBase
{
    /// <summary>Tarifas, rangos, límites e IVA vigentes, leídos de la BD.</summary>
    [HttpGet("tarifas")]
    [ProducesResponseType<ConfiguracionTarifasResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ConfiguracionTarifasResponse>> Tarifas(CancellationToken ct) =>
        Ok(await tarifas.EjecutarAsync(ct));

    /// <summary>Catálogo de ciudades capitales de Colombia.</summary>
    [HttpGet("ciudades")]
    [ProducesResponseType<IReadOnlyList<CiudadResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<CiudadResponse>>> Ciudades(CancellationToken ct) =>
        Ok(await ciudades.EjecutarAsync(ct));
}