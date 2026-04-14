# Solution Structure

```
versioning/
├── README.md                           ← project entry point
├── docs/
│   ├── adr/                            ← architecture decision records
│   │   ├── 0001-versioning-strategies.md
│   │   ├── 0002-nswag-client-generation.md
│   │   ├── 0003-yarp-gateway.md
│   │   └── 0004-aspire-orchestration.md
│   ├── solution-structure.md
│   ├── versioning-strategies.md
│   ├── gateway.md
│   ├── generated-clients.md
│   ├── blazor-ui.md
│   └── running-locally.md
└── src/
    ├── Versioning.QueryString.Api/     ← ASP.NET Core Web API — query string strategy
    ├── Versioning.UrlSegment.Api/      ← ASP.NET Core Web API — URL segment strategy
    ├── Versioning.QueryString.Client/  ← NSwag-generated typed C# SDK for QueryString API
    ├── Versioning.UrlSegment.Client/   ← NSwag-generated typed C# SDK for UrlSegment API
    ├── Versioning.Gateway/             ← YARP reverse proxy aggregating both APIs
    ├── Versioning.Web/                 ← Blazor Server UI consuming both APIs via gateway
    └── Versioning.AppHost/             ← .NET Aspire orchestration host
```

## Project Responsibilities

| Project | Role |
|---|---|
| `Versioning.QueryString.Api` | Implements `GET/POST /api/products?api-version=N.0`. Owns the NSwag MSBuild chain that generates OpenAPI specs and invokes client generation. |
| `Versioning.UrlSegment.Api` | Implements `GET/POST /api/vN/products`. Same NSwag MSBuild chain. |
| `Versioning.QueryString.Client` | Holds `nswag-v*.json`, `nswag-client-v*.json`, generated `openapi-v*.json` specs, and generated `Generated/ProductsClientV*.cs` files. |
| `Versioning.UrlSegment.Client` | Same structure as `Versioning.QueryString.Client`, targeting the URL segment API. |
| `Versioning.Gateway` | YARP proxy. Routes `/api/vN/*` to the UrlSegment API, everything else to the QueryString API. Serves an aggregated Swagger UI at `/swagger`. |
| `Versioning.Web` | Blazor Server app. Injects the four NSwag-generated typed clients. Calls all APIs through the gateway. |
| `Versioning.AppHost` | .NET Aspire host. Registers all projects, wires service discovery references, and starts the Aspire dashboard. |

## Build Artifacts (git-ignored)

The following are produced at build time and must not be committed:

```
src/Versioning.QueryString.Client/openapi-v1.json
src/Versioning.QueryString.Client/openapi-v2.json
src/Versioning.QueryString.Client/Generated/
src/Versioning.UrlSegment.Client/openapi-v1.json
src/Versioning.UrlSegment.Client/openapi-v2.json
src/Versioning.UrlSegment.Client/Generated/
```
