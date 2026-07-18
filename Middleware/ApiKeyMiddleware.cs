namespace biblioteca.Middleware;

/// <summary>
/// Middleware que protege la API validando la clave enviada en el encabezado X-API-Key.
/// Si la clave falta o es incorrecta, responde 401 Unauthorized.
/// </summary>
public class ApiKeyMiddleware
{
    /// <summary>Nombre del encabezado donde el cliente envía la clave.</summary>
    public const string HeaderName = "X-API-Key";

    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;

    public ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        _next = next;
        _configuration = configuration;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // La documentación de Swagger queda accesible sin clave;
        // las llamadas a los endpoints de la API sí la requieren.
        if (context.Request.Path.StartsWithSegments("/swagger"))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(HeaderName, out var claveRecibida))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new { mensaje = $"Falta el encabezado {HeaderName}." });
            return;
        }

        var claveConfigurada = _configuration["ApiKey"];

        if (string.IsNullOrEmpty(claveConfigurada) || !string.Equals(claveConfigurada, claveRecibida, StringComparison.Ordinal))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new { mensaje = "La clave de API no es válida." });
            return;
        }

        await _next(context);
    }
}
