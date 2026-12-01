using System.Diagnostics;

namespace DeclarationImportationService.API.Observability;

internal sealed class CorrelationIdMiddleware(
    RequestDelegate next,
    ILogger<CorrelationIdMiddleware> logger)
{
    public const string HeaderName = "X-Correlation-ID";
    private const int MaxCorrelationIdLength = 128;

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var correlationId = ResolveCorrelationId(context);
        context.Response.Headers[HeaderName] = correlationId;

        using var scope = logger.BeginScope(new Dictionary<string, object>
        {
            ["correlation_id"] = correlationId,
            ["trace_id"] = Activity.Current?.TraceId.ToString() ?? string.Empty,
            ["span_id"] = Activity.Current?.SpanId.ToString() ?? string.Empty
        });

        try
        {
            await next(context);
            stopwatch.Stop();

            if (!context.Request.Path.StartsWithSegments("/health") &&
                context.Response.StatusCode >= StatusCodes.Status500InternalServerError)
            {
                logger.LogWarning(
                    "Requete {HttpMethod} {HttpPath} terminee avec le statut {StatusCode} en {DurationMs} ms",
                    context.Request.Method,
                    context.Request.Path.Value,
                    context.Response.StatusCode,
                    stopwatch.Elapsed.TotalMilliseconds);
            }
            else if (!context.Request.Path.StartsWithSegments("/health"))
            {
                logger.LogInformation(
                    "Requete {HttpMethod} {HttpPath} terminee avec le statut {StatusCode} en {DurationMs} ms",
                    context.Request.Method,
                    context.Request.Path.Value,
                    context.Response.StatusCode,
                    stopwatch.Elapsed.TotalMilliseconds);
            }
        }
        catch (Exception exception)
        {
            stopwatch.Stop();
            logger.LogError(
                exception,
                "Erreur non geree pendant {HttpMethod} {HttpPath} apres {DurationMs} ms",
                context.Request.Method,
                context.Request.Path.Value,
                stopwatch.Elapsed.TotalMilliseconds);
            throw;
        }
    }

    private static string ResolveCorrelationId(HttpContext context)
    {
        var candidate = context.Request.Headers[HeaderName].FirstOrDefault()?.Trim();
        if (!string.IsNullOrWhiteSpace(candidate) && candidate.Length <= MaxCorrelationIdLength)
        {
            return candidate;
        }

        return Activity.Current?.TraceId.ToString() ?? Guid.NewGuid().ToString("D");
    }
}
