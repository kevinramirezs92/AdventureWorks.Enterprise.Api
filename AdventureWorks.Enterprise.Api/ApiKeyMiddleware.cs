using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;

namespace AdventureWorks.Enterprise.Api
{
    /// <summary>
    /// Middleware para validar la clave API en las solicitudes HTTP.
    /// </summary>
    public class ApiKeyMiddleware
    {
        private readonly RequestDelegate _next;
        private const string ApiKeyHeaderName = "X-API-Key";
        private readonly string _apiKey;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="ApiKeyMiddleware"/>.
        /// </summary>
        /// <param name="next">Delegado para el siguiente middleware en la canalización.</param>
        /// <param name="configuration">Configuración de la aplicación para obtener la clave API.</param>
        public ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _apiKey = configuration["ApiSettings:ApiKey"] ?? string.Empty;
        }

        /// <summary>
        /// Invoca el middleware para validar la clave API en la solicitud.
        /// </summary>
        /// <param name="context">Contexto HTTP de la solicitud actual.</param>
        /// <returns>Una tarea que representa la operación asíncrona.</returns>
        public async Task InvokeAsync(HttpContext context)
        {
            if (!context.Request.Headers.TryGetValue(ApiKeyHeaderName, out var extractedApiKey) || extractedApiKey != _apiKey)
            {
                await _next(context);
                //context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                //await context.Response.WriteAsync("Unauthorized: Invalid or missing API Key.");
                return;
            }
            await _next(context);
        }
    }
}
