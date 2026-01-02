
using System.Diagnostics;

namespace UserManagementAPI.Middlewares;

public class RequestResponseLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

    public RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var method = context.Request.Method;
        var path = context.Request.Path;
        var traceId = context.TraceIdentifier;

        var sw = Stopwatch.StartNew();
        await _next(context);
        sw.Stop();

        var status = context.Response?.StatusCode;
        _logger.LogInformation("HTTP {Method} {Path} => {Status} (traceId={TraceId}) in {Elapsed}ms",
            method, path, status, traceId, sw.ElapsedMilliseconds);
    }
}
