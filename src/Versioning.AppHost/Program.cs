var builder = DistributedApplication.CreateBuilder(args);

// Query-string versioning: GET /api/products?api-version=1.0
var api = builder.AddProject<Projects.Versioning_QueryString_Api>("versioning-querystring-api")
    .WithExternalHttpEndpoints();

// URL-segment versioning: GET /api/v1/products
var urlSegmentApi = builder.AddProject<Projects.Versioning_UrlSegment_Api>("versioning-urlsegment-api")
    .WithExternalHttpEndpoints();

// YARP gateway — proxies to both APIs via service discovery.
var gateway = builder.AddProject<Projects.Versioning_Gateway>("versioning-gateway")
    .WithReference(api)
    .WithReference(urlSegmentApi)
    .WaitFor(api)
    .WaitFor(urlSegmentApi)
    .WithExternalHttpEndpoints();

// Blazor UI — calls both APIs through the gateway.
builder.AddProject<Projects.Versioning_Web>("versioning-web")
    .WithReference(gateway)
    .WaitFor(gateway)
    .WithExternalHttpEndpoints();

builder.Build().Run();
