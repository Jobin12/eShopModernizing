using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;

namespace eShop.Infrastructure.LoadBalancing;

public class LoadBalancingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly LoadBalancingOptions _options;

    public LoadBalancingMiddleware(RequestDelegate next, IOptions<LoadBalancingOptions> options)
    {
        _next = next;
        _options = options.Value;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Implement load balancing logic
        var endpoints = _options.Endpoints;
        if (endpoints != null && endpoints.Length > 0)
        {
            var endpoint = PickEndpoint(endpoints, context.Request.Path);
            context.Request.Headers["X-Forwarded-Host"] = endpoint.Host;
            context.Request.Scheme = endpoint.Scheme;
            context.Request.Host = new HostString(endpoint.Host, endpoint.Port);
        }

        await _next(context);
    }

    private Endpoint PickEndpoint(Endpoint[] endpoints, PathString path)
    {
        // Simple round-robin for now
        var index = Math.Abs(path.ToString().GetHashCode() % endpoints.Length);
        return endpoints[index];
    }
}

public class LoadBalancingOptions
{
    public Endpoint[] Endpoints { get; set; } = Array.Empty<Endpoint>();
}

public class Endpoint
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; }
    public string Scheme { get; set; } = "http";
}
