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
        // URL segment strategy: GET /api/v1/products
        options.ApiVersionReader = new UrlSegmentApiVersionReader();
    })
    .AddApiExplorer(options =>
    {
        // Produces group names "v1", "v2", etc.
        options.GroupNameFormat = "'v'VVV";
        // Replaces {version:apiVersion} in route templates automatically.
        options.SubstituteApiVersionInUrl = true;
    });

// ── OpenAPI documents (one per version) ────────────────────────────────────
builder.Services.AddOpenApiDocument(settings =>
{
    settings.DocumentName = "v1";
    settings.Title = "Versioning URL Segment API";
    settings.Version = "v1";
    settings.ApiGroupNames = ["v1"];
});

builder.Services.AddOpenApiDocument(settings =>
{
    settings.DocumentName = "v2";
    settings.Title = "Versioning URL Segment API";
    settings.Version = "v2";
    settings.ApiGroupNames = ["v2"];
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
