using ContractFlow.Api.Middleware;
using ContractFlow.Application.Abstractions;
using ContractFlow.Application.Development;
using ContractFlow.Application.Documents;
using ContractFlow.Infrastructure;
using ContractFlow.Infrastructure.Persistence;
using Microsoft.OpenApi.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

static string[] ResolveCorsOrigins(IConfiguration configuration, IHostEnvironment environment)
{
    var fromConfig = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
        ?.Where(static s => !string.IsNullOrWhiteSpace(s))
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .ToArray() ?? Array.Empty<string>();

    if (fromConfig.Length > 0)
    {
        return fromConfig;
    }

    if (environment.IsDevelopment())
    {
        return ["http://localhost:3000", "https://localhost:3000"];
    }

    return Array.Empty<string>();
}

var corsOrigins = ResolveCorsOrigins(builder.Configuration, builder.Environment);
if (corsOrigins.Length > 0)
{
    builder.Services.AddCors(options =>
    {
        options.AddDefaultPolicy(policy =>
            policy.WithOrigins(corsOrigins).AllowAnyHeader().AllowAnyMethod());
    });
}

var connectionString = builder.Configuration.GetConnectionString("Default")
                       ?? throw new InvalidOperationException("ConnectionStrings:Default is not configured.");

builder.Services.AddInfrastructure(connectionString);
builder.Services.AddScoped<IDocumentWorkflowService, DocumentWorkflowService>();

builder.Services.AddControllers()
    .AddMvcOptions(options =>
    {
        // Default true in .NET 6+: strips "Async" from action names for routing, which breaks
        // CreatedAtAction(nameof(GetByIdAsync), ...) and similar link generation.
        options.SuppressAsyncSuffixInActionNames = false;
    })
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: true));
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "ContractFlow API", Version = "v1" });

    options.AddSecurityDefinition("Organization", new OpenApiSecurityScheme
    {
        Description =
            $"Multi-tenant header `{TenantHttp.OrganizationHeaderName}` (GUID). Use the same value as JSON `organizationId` on document calls. " +
            "Bootstrap: call `POST /api/Organizations` (no header), copy the returned id, click Authorize, and paste it here. " +
            "Optional: set `ContractFlow:UseDefaultTenantWhenHeaderMissing` to true in appsettings.Development.json to default to sample org " +
            SampleTenantIds.OrganizationId + " when the header is omitted (only for local demo).",
        Name = TenantHttp.OrganizationHeaderName,
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Organization" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var loggerFactory = scope.ServiceProvider.GetRequiredService<ILoggerFactory>();
    var logger = loggerFactory.CreateLogger("DatabaseSeeder");
    await DatabaseSeeder.SeedAsync(context, logger, CancellationToken.None);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
if (corsOrigins.Length > 0)
{
    app.UseCors();
}

app.UseMiddleware<DomainExceptionMiddleware>();
app.UseMiddleware<OrganizationResolutionMiddleware>();
app.UseMiddleware<OrganizationRequirementMiddleware>();
app.UseAuthorization();
app.MapControllers();

app.Run();
