using System.Diagnostics;

namespace EyeCamp.API.Middleware;

public sealed class CorrelationIdMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ILogger<CorrelationIdMiddleware> logger)
    {
        var correlationId = Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;
        context.Response.Headers["X-Correlation-ID"] = correlationId;

        using (
            logger.BeginScope(new Dictionary<string, object> { ["CorrelationId"] = correlationId })
        )
        {
            await next(context);
        }
    }
}
