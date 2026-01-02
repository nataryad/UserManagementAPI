
using Microsoft.Extensions.Options;
using UserManagementAPI.Auth;

namespace UserManagementAPI.Middlewares;

public class TokenAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TokenAuthenticationMiddleware> _logger;
    private readonly TokenAuthOptions _options;

    public TokenAuthenticationMiddleware(
        RequestDelegate next,
        ILogger<TokenAuthenticationMiddleware> logger,
        IOptions<TokenAuthOptions> options)
    {
        _next = next;
        _logger = logger;
        _options = options.Value;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? "";

        // Allow anonymous paths (e.g., Swagger)
        if (_options.AnonymousPaths.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase)))
        {
            await _next(context);
            return;
        }

        // Respect [AllowAnonymous] if present on the endpoint
        var endpoint = context.GetEndpoint();
        if (endpoint?.Metadata?.GetMetadata<Microsoft.AspNetCore.Authorization.IAllowAnonymous>() is not null)
        {
            await _next(context);
            return;
        }

        // Expect Authorization: Bearer <token>
        var auth = context.Request.Headers.Authorization.FirstOrDefault();
        if (string.IsNullOrWhiteSpace(auth) || !auth.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            await WriteUnauthorized(context, "Missing or invalid Authorization header.");
            return;
        }

        var token = auth["Bearer ".Length..].Trim();
        var valid = _options.ValidTokens.Any(t => string.Equals(t, token, StringComparison.Ordinal));

        if (!valid)
        {
            await WriteUnauthorized(context, "Invalid token.");
            return;
        }

        // Optionally attach identity/claims here for downstream use
        await _next(context);
    }

    private static async Task WriteUnauthorized(HttpContext context, string reason)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { error = "Unauthorized", reason });
    }
}
