using System.Diagnostics;
using System.Text;

namespace InventoryManagement.Api.Middleware;


public sealed class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;

    public RequestTimingMiddleware(RequestDelegate next)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var requestId = Guid.NewGuid().ToString("N")[..8];

        context.Response.OnStarting(() =>
        {
            context.Response.Headers["X-Request-Id"] = requestId;
            context.Response.Headers["X-Response-Time-Ms"] = stopwatch.ElapsedMilliseconds.ToString();
            return Task.CompletedTask;
        });

        try
        {
            await _next.Invoke(context);
        }
        finally
        {
            stopwatch.Stop();
            var path = context.Request.Path.Value ?? "/";
            var method = context.Request.Method;
            var status = context.Response.StatusCode;
            var logLine = $"[{requestId}] {method} {path} -> {status} ({stopwatch.ElapsedMilliseconds}ms)";
            Console.WriteLine(logLine);
        }
    }
}

public static class RequestTimingMiddlewareExtensions
{
    public static IApplicationBuilder UseRequestTiming(this IApplicationBuilder app)
    {
        return app.Use(next => new RequestTimingMiddleware(next).InvokeAsync);
    }
}
