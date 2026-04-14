# Running Locally

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) — version 10.0.201 or later (pinned via `global.json`)

## First Build

On a clean checkout, the generated files do not exist. Build the API projects first to trigger NSwag generation, then build the full solution:

```bash
dotnet build src/Versioning.QueryString.Api/Versioning.QueryString.Api.csproj
dotnet build src/Versioning.UrlSegment.Api/Versioning.UrlSegment.Api.csproj
dotnet build versioning.slnx
```

Subsequent builds (`dotnet build versioning.slnx`) are sufficient as long as the generated specs exist.

## Running via Aspire

```bash
dotnet run --project src/Versioning.AppHost/Versioning.AppHost.csproj --launch-profile http
```

The Aspire dashboard opens at `http://localhost:15888`. From there you can navigate to each service's URL.

## Service URLs (Aspire-allocated)

Aspire allocates ports dynamically. Check the dashboard for the actual URLs. The services are:

| Service | Description |
|---|---|
| `versioning-querystring-api` | QueryString API — Swagger UI at `/swagger` |
| `versioning-urlsegment-api` | UrlSegment API — Swagger UI at `/swagger` |
| `versioning-gateway` | YARP gateway — aggregated Swagger UI at `/swagger` |
| `versioning-web` | Blazor UI |

## Killing Leftover Processes

If a build fails due to locked files from a previous run:

```powershell
Stop-Process -Name 'Versioning.QueryString.Api','Versioning.UrlSegment.Api','Versioning.Gateway','Versioning.Web','Versioning.AppHost','dcpagent' -Force -ErrorAction SilentlyContinue
```

## Running a Single API Standalone

```bash
dotnet run --project src/Versioning.QueryString.Api/Versioning.QueryString.Api.csproj
# GET http://localhost:5XXX/api/products?api-version=1.0

dotnet run --project src/Versioning.UrlSegment.Api/Versioning.UrlSegment.Api.csproj
# GET http://localhost:5XXX/api/v1/products
```

## References

- [.NET Aspire — Run the app locally](https://learn.microsoft.com/en-us/dotnet/aspire/get-started/build-your-first-aspire-app)
- [.NET 10 SDK download](https://dotnet.microsoft.com/download/dotnet/10.0)
