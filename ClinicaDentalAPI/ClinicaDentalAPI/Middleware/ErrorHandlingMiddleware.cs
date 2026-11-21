using System.Net;
using System.Text.Json;

namespace ClinicaDentalAPI.Middleware;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ErrorHandlingMiddleware(
        RequestDelegate next,
        ILogger<ErrorHandlingMiddleware> logger,
        IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await ManejarExcepcionAsync(context, ex);
        }
    }

    private async Task ManejarExcepcionAsync(HttpContext context, Exception ex)
    {
        var traceId = context.TraceIdentifier;

        _logger.LogError(ex,
            "Excepción no controlada. TraceId: {TraceId}, Ruta: {Ruta}, Método: {Metodo}",
            traceId, context.Request.Path, context.Request.Method);

        // Si la respuesta ya empezó a enviarse, no podemos cambiarla
        if (context.Response.HasStarted)
        {
            _logger.LogWarning("La respuesta ya había comenzado; no se puede modificar.");
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        context.Response.ContentType = "application/json; charset=utf-8";

        var mensaje = _env.IsDevelopment()
            ? ex.Message
            : "Ocurrió un error interno en el servidor.";

        var respuesta = new
        {
            status = 500,
            mensaje,
            traceId,
            errores = _env.IsDevelopment() ? ex.StackTrace : null
        };

        var json = JsonSerializer.Serialize(respuesta, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}