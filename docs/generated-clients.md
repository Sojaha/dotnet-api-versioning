# Generated Clients

## Overview

Each API has a dedicated client project that owns all artifacts related to consuming it:

| Project | Namespaces | Source API |
|---|---|---|
| `Versioning.QueryString.Client` | `Versioning.QueryString.Client.V1` / `.V2` | QueryString API |
| `Versioning.UrlSegment.Client` | `Versioning.UrlSegment.Client.V1` / `.V2` | UrlSegment API |

## Build Pipeline

The generation chain runs entirely through MSBuild post-build targets on the API project, guaranteeing correct ordering:

```mermaid
flowchart LR
    Build["API build"] --> S1["NSwag_GenerateOpenApiV1\n→ openapi-v1.json"]
    Build --> S2["NSwag_GenerateOpenApiV2\n→ openapi-v2.json"]
    S1 --> C1["NSwag_GenerateClientV1\n→ Generated/ProductsClientV1.cs"]
    S2 --> C2["NSwag_GenerateClientV2\n→ Generated/ProductsClientV2.cs"]
```

`noBuild: true` in the spec generation configs prevents NSwag from rebuilding the API project it already built.

## File Ownership

All NSwag configuration files live in the Client project — the API project only triggers execution:

```
Versioning.QueryString.Client/
  nswag-v1.json           ← spec generation config (aspNetCoreToOpenApi)
  nswag-v2.json
  nswag-client-v1.json    ← client code generation config (openApiToCSharpClient)
  nswag-client-v2.json
  openapi-v1.json         ← generated spec (git-ignored)
  openapi-v2.json         ← generated spec (git-ignored)
  Generated/
    ProductsClientV1.cs   ← generated client (git-ignored)
    ProductsClientV2.cs
```

## Generated Interface

```csharp
// Versioning.QueryString.Client.V1
public interface IProductsClient
{
    Task<ICollection<ProductResponse>> GetAllAsync(string api_version, CancellationToken ct);
    Task<ProductResponse> CreateAsync(string api_version, CreateProductRequest request, CancellationToken ct);
}

// Versioning.UrlSegment.Client.V1
public interface IProductsClient
{
    Task<ICollection<ProductResponse>> GetAllAsync(CancellationToken ct);
    Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct);
}
```

Note: the QueryString client passes `api_version` as a parameter (mapped to `?api-version=`), while the UrlSegment client has no version parameter (the version is baked into the base URL path).

## Registering in DI

```csharp
// Program.cs (Versioning.Web)
builder.Services.AddScoped<QsV1.IProductsClient>(sp =>
    new QsV1.ProductsClient("", sp.GetRequiredService<IHttpClientFactory>().CreateClient("gateway")));

builder.Services.AddScoped<UrlV1.IProductsClient>(sp =>
    new UrlV1.ProductsClient("", sp.GetRequiredService<IHttpClientFactory>().CreateClient("gateway")));
```

`baseUrl` is `""` — the `HttpClient.BaseAddress` set on the named `"gateway"` client is the sole authority for the host.

## References

- [RicoSuter/NSwag](https://github.com/RicoSuter/NSwag)
- [Get started with NSwag — MS Docs](https://learn.microsoft.com/en-us/aspnet/core/tutorials/getting-started-with-nswag)
- [NSwag — aspNetCoreToOpenApi](https://github.com/RicoSuter/NSwag/wiki/AspNetCoreToOpenApiCommand)
- [NSwag — openApiToCSharpClient](https://github.com/RicoSuter/NSwag/wiki/CSharpClientGenerator)
- [MSBuild Inputs/Outputs for incremental builds](https://learn.microsoft.com/en-us/visualstudio/msbuild/how-to-build-incrementally)
