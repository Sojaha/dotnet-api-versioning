# dotnet-api-versioning

ASP.NET Core sample demonstrating query-string and URL-segment API versioning strategies with automated NSwag client generation, YARP gateway, and .NET Aspire orchestration.

## Intent

This project makes the trade-offs between API versioning strategies concrete and observable. Rather than documenting them in theory, both strategies are implemented end-to-end — with real controllers, real OpenAPI specs, and real typed C# clients generated from them — so the differences in URL shape, client interface, and routing behaviour can be seen directly.

A secondary goal is to show how to automate client generation inside an MSBuild pipeline so that typed clients are always in sync with the API at build time, with no manual step required.

## Architecture

```mermaid
graph TD
    AppHost["🚀 Versioning.AppHost\n(.NET Aspire)"]

    subgraph Runtime
        Web["Versioning.Web\n(Blazor Server)"]
        Gateway["Versioning.Gateway\n(YARP reverse proxy)"]
        QsApi["Versioning.QueryString.Api\nGET /api/products?api-version=N.0"]
        UrlApi["Versioning.UrlSegment.Api\nGET /api/vN/products"]
    end

    subgraph Build["Build artifacts (git-ignored)"]
        QsClient["Versioning.QueryString.Client\n(NSwag-generated)"]
        UrlClient["Versioning.UrlSegment.Client\n(NSwag-generated)"]
    end

    AppHost -->|orchestrates| Runtime
    Web -->|HTTP| Gateway
    Gateway -->|catch-all| QsApi
    Gateway -->|"/api/vN/*"| UrlApi
    Web -.->|uses| QsClient
    Web -.->|uses| UrlClient
    QsApi -.->|generates| QsClient
    UrlApi -.->|generates| UrlClient
```

## Services

| Project | Role | Entry point |
|---|---|---|
| `Versioning.QueryString.Api` | REST API — query string versioning (`?api-version=N.0`) | `GET /api/products?api-version=1.0` |
| `Versioning.UrlSegment.Api` | REST API — URL segment versioning | `GET /api/v1/products` |
| `Versioning.QueryString.Client` | NSwag-generated typed C# SDK — v1 and v2 | build artifact |
| `Versioning.UrlSegment.Client` | NSwag-generated typed C# SDK — v1 and v2 | build artifact |
| `Versioning.Gateway` | YARP reverse proxy — single entry point, aggregated Swagger UI | `GET /swagger` |
| `Versioning.Web` | Blazor Server — live side-by-side comparison of both strategies | `GET /` |
| `Versioning.AppHost` | .NET Aspire orchestration host | dashboard `http://localhost:15888` |

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (10.0.201 or later)

### First build

The API projects must be built first to trigger NSwag generation, then the full solution:

```bash
dotnet build src/Versioning.QueryString.Api/Versioning.QueryString.Api.csproj
dotnet build src/Versioning.UrlSegment.Api/Versioning.UrlSegment.Api.csproj
dotnet build versioning.slnx
```

Subsequent builds (`dotnet build versioning.slnx`) are sufficient as long as the generated specs exist.

### Run

```bash
dotnet run --project src/Versioning.AppHost/Versioning.AppHost.csproj --launch-profile http
```

Open the Aspire dashboard at `http://localhost:15888`. From there navigate to each service's URL. The gateway's Swagger UI at `/swagger` lists all four versioned API documents.

## Documentation

- [Solution structure](docs/solution-structure.md) — project layout and responsibilities
- [Versioning strategies](docs/versioning-strategies.md) — query-string vs URL-segment, configuration, contract diff
- [Gateway](docs/gateway.md) — YARP routing rules and Swagger aggregation
- [Generated clients](docs/generated-clients.md) — NSwag MSBuild pipeline and DI registration
- [Blazor UI](docs/blazor-ui.md) — pages, injected clients, form behaviour
- [Running locally](docs/running-locally.md) — build steps, ports, killing leftover processes

## Architecture Decisions

| # | Decision | Status |
|---|---|---|
| [ADR-0001](docs/adr/0001-versioning-strategies.md) | Demonstrate two versioning strategies side by side | Accepted |
| [ADR-0002](docs/adr/0002-nswag-client-generation.md) | Use NSwag for typed client generation via MSBuild | Accepted |
| [ADR-0003](docs/adr/0003-yarp-gateway.md) | Use YARP as a single-entry gateway | Accepted |
| [ADR-0004](docs/adr/0004-aspire-orchestration.md) | Use .NET Aspire for local orchestration | Accepted |

## References

| Topic | Resource |
|---|---|
| API versioning | [dotnet/aspnet-api-versioning](https://github.com/dotnet/aspnet-api-versioning) — library used in this project |
| API versioning | [MS Docs — API versioning in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/web-api/advanced/conventions) |
| NSwag | [RicoSuter/NSwag](https://github.com/RicoSuter/NSwag) — OpenAPI toolchain for .NET |
| NSwag | [MS Docs — Get started with NSwag](https://learn.microsoft.com/en-us/aspnet/core/tutorials/getting-started-with-nswag) |
| YARP | [microsoft/reverse-proxy](https://github.com/microsoft/reverse-proxy) |
| YARP | [YARP documentation](https://microsoft.github.io/reverse-proxy/) |
| .NET Aspire | [dotnet/aspire](https://github.com/dotnet/aspire) |
| .NET Aspire | [MS Docs — .NET Aspire overview](https://learn.microsoft.com/en-us/dotnet/aspire/get-started/aspire-overview) |
| Service discovery | [MS Docs — Service discovery in .NET Aspire](https://learn.microsoft.com/en-us/dotnet/aspire/service-discovery/overview) |
