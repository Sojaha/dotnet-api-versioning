# Blazor UI

`Versioning.Web` is a Blazor Server application (Interactive Server render mode) that demonstrates live usage of both versioning strategies side by side.

## Pages

| Route | Description |
|---|---|
| `/` | Home — overview cards linking to each strategy |
| `/query-string` | QueryString strategy — v1 and v2 columns, each with a product list and create form |
| `/url-segment` | URL segment strategy — same layout |

## Architecture

All HTTP traffic goes through the gateway. The Web project has no direct reference to either API project — only to the two Client projects.

```mermaid
graph LR
    Web["Versioning.Web"]
    QsClient["QueryString.Client\n(compile ref)"]
    UrlClient["UrlSegment.Client\n(compile ref)"]
    Gateway["Versioning.Gateway\nhttps+http://versioning-gateway"]
    QsApi["QueryString.Api"]
    UrlApi["UrlSegment.Api"]

    Web -->|uses| QsClient
    Web -->|uses| UrlClient
    Web -->|HTTP at runtime| Gateway
    Gateway --> QsApi
    Gateway --> UrlApi
```

## Injected Clients

```razor
@inject Versioning.QueryString.Client.V1.IProductsClient QsV1
@inject Versioning.QueryString.Client.V2.IProductsClient QsV2
@inject Versioning.UrlSegment.Client.V1.IProductsClient UrlV1
@inject Versioning.UrlSegment.Client.V2.IProductsClient UrlV2
```

## V1 vs V2 Forms

The create form adapts per version:

- **V1** — `Name`, `Price`
- **V2** — `Name`, `Price`, `Description`, `Category`

## References

- [ASP.NET Core Blazor — MS Docs](https://learn.microsoft.com/en-us/aspnet/core/blazor/)
- [Blazor Server — Interactive render modes](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/render-modes)
- [Dependency injection in Blazor](https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/dependency-injection)
