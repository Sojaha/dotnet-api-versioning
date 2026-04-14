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

```
Versioning.Web
  ├── Versioning.QueryString.Client  (compile reference)
  └── Versioning.UrlSegment.Client   (compile reference)
        ↓ at runtime
  Versioning.Gateway  (https+http://versioning-gateway)
        ↓
  Versioning.QueryString.Api  /  Versioning.UrlSegment.Api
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
