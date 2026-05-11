using System.Net;
using System.Text.Json;

namespace Inventario.SI.Middleware
{
    /// <summary>
    /// Captura cualquier excepción no controlada y devuelve una
    /// respuesta JSON con el código HTTP adecuado.
    /// </summary>
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next,
                                   ILogger<ExceptionMiddleware> logger)
        {
            _next   = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (KeyNotFoundException ex)
            {
                // Recurso no encontrado
                _logger.LogWarning(ex, "Recurso no encontrado: {Message}", ex.Message);
                await WriteErrorAsync(context, HttpStatusCode.NotFound, ex.Message);
            }
            catch (ArgumentException ex)
            {
                // Datos inválidos enviados por el cliente
                _logger.LogWarning(ex, "Argumento inválido: {Message}", ex.Message);
                await WriteErrorAsync(context, HttpStatusCode.BadRequest, ex.Message);
            }
            catch (Exception ex)
            {
                // Error interno inesperado
                _logger.LogError(ex, "Error interno no controlado");
                await WriteErrorAsync(context,
                                      HttpStatusCode.InternalServerError,
                                      "Ocurrió un error interno. Intente de nuevo más tarde.");
            }
        }

        // ── Helpers ────────────────────────────────────────────────────────
        private static async Task WriteErrorAsync(HttpContext context,
                                                  HttpStatusCode statusCode,
                                                  string message)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode  = (int)statusCode;

            var body = JsonSerializer.Serialize(new
            {
                status  = (int)statusCode,
                error   = statusCode.ToString(),
                message = message,
                path    = context.Request.Path.Value
            });

            await context.Response.WriteAsync(body);
        }
    }
}
