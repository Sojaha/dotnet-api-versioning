var builder = WebApplication.CreateBuilder(args);

builder.Services.AddServiceDiscovery();

builder.Services
    .AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
    .AddServiceDiscoveryDestinationResolver();

var app = builder.Build();

// Serve a SwaggerUI that aggregates both upstream APIs.
// The swagger.json files are fetched through the gateway's own YARP routes
// (e.g. /swagger/querystring/v1/swagger.json → QueryString API /swagger/v1/swagger.json).
app.UseSwaggerUi(settings =>
{
    settings.Path = "/swagger";
    settings.DocumentPath = "";
    settings.SwaggerRoutes.Add(new NSwag.AspNetCore.SwaggerUiRoute("QueryString API v1", "/swagger/querystring/v1/swagger.json"));
    settings.SwaggerRoutes.Add(new NSwag.AspNetCore.SwaggerUiRoute("QueryString API v2", "/swagger/querystring/v2/swagger.json"));
    settings.SwaggerRoutes.Add(new NSwag.AspNetCore.SwaggerUiRoute("UrlSegment API v1", "/swagger/urlsegment/v1/swagger.json"));
    settings.SwaggerRoutes.Add(new NSwag.AspNetCore.SwaggerUiRoute("UrlSegment API v2", "/swagger/urlsegment/v2/swagger.json"));
});

app.MapReverseProxy();

app.Run();
