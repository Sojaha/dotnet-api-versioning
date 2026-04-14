using Asp.Versioning;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// ── API Versioning ──────────────────────────────────────────────────────────
builder.Services
    .AddApiVersioning(options =>
    {
        options.DefaultApiVersion = new ApiVersion(1, 0);
        options.AssumeDefaultVersionWhenUnspecified = true;
        options.ReportApiVersions = true;
        // Query-string strategy: GET /api/products?api-version=1.0
        options.ApiVersionReader = new QueryStringApiVersionReader("api-version");
    })
    .AddApiExplorer(options =>
    {
        // Produces group names "v1", "v2", etc.
        options.GroupNameFormat = "'v'VVV";
        options.SubstituteApiVersionInUrl = true;
    });

// ── OpenAPI documents ──────────────────────────────────────────────────────
// v1 / v2 are each exposed through the gateway so consumers can switch between
// schemas and trigger either version from Swagger UI.
// They are also used by the NSwag MSBuild targets to generate the typed C# client.
builder.Services.AddOpenApiDocument(settings =>
{
    settings.DocumentName = "v1";
    settings.Title = "QueryString Versioning API";
    settings.Version = "v1";
    settings.ApiGroupNames = ["v1"];
});

builder.Services.AddOpenApiDocument(settings =>
{
    settings.DocumentName = "v2";
    settings.Title = "QueryString Versioning API";
    settings.Version = "v2";
    settings.ApiGroupNames = ["v2"];
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Serves /swagger/{documentName}/swagger.json
    app.UseOpenApi();
    // Serves Swagger UI at /swagger with a dropdown to switch between v1 and v2
    app.UseSwaggerUi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
