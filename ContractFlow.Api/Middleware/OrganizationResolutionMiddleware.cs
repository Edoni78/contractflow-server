using System.Text.Json;
using ContractFlow.Application.Abstractions;
using ContractFlow.Application.Development;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace ContractFlow.Api.Middleware;

public sealed class OrganizationResolutionMiddleware
{
    private readonly RequestDelegate _next;

    public OrganizationResolutionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IOrganizationScope organizationScope,
        IWebHostEnvironment environment,
        IConfiguration configuration)
    {
        if (context.Request.Headers.TryGetValue(TenantHttp.OrganizationHeaderName, out var headerValue) &&
            Guid.TryParse(headerValue.FirstOrDefault(), out var organizationId))
        {
            organizationScope.SetOrganization(organizationId);
        }
        else if (environment.IsDevelopment() &&
                 configuration.GetValue("ContractFlow:UseDefaultTenantWhenHeaderMissing", true))
        {
            organizationScope.SetOrganization(SampleTenantIds.OrganizationId);
        }

        await _next(context);
    }
}

public sealed class OrganizationRequirementMiddleware
{
    private readonly RequestDelegate _next;

    public OrganizationRequirementMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IOrganizationScope organizationScope)
    {
        // CORS preflight does not include custom headers (e.g. X-Organization-Id); do not block it.
        if (HttpMethods.IsOptions(context.Request.Method))
        {
            await _next(context);
            return;
        }

        if (context.Request.Path.StartsWithSegments("/api") &&
            organizationScope.OrganizationId is null &&
            !IsTenantRequirementExempt(context))
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new
            {
                error = $"Missing or invalid {TenantHttp.OrganizationHeaderName} header."
            }));
            return;
        }

        await _next(context);
    }

    /// <summary>Allows bootstrapping the first tenant without a prior organization header.</summary>
    private static bool IsTenantRequirementExempt(HttpContext context)
    {
        if (!HttpMethods.IsPost(context.Request.Method))
        {
            return false;
        }

        var path = (context.Request.Path.Value ?? string.Empty).TrimEnd('/');
        return path.Equals("/api/Organizations", StringComparison.OrdinalIgnoreCase);
    }
}
