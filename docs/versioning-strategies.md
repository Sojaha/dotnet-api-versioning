# Versioning Strategies

## Query String Versioning

**Base URL:** `https://host/api/products`  
**Version selector:** `?api-version=1.0` or `?api-version=2.0`

The URL is identical for all versions. The version is a query parameter. ASP.NET Core routes the request to the correct controller based on the `[ApiVersion]` attribute.

```
GET /api/products?api-version=1.0   → V1 controller → { id, name, price }
GET /api/products?api-version=2.0   → V2 controller → { id, name, price, description, category }
POST /api/products?api-version=1.0  → body: { name, price }
POST /api/products?api-version=2.0  → body: { name, price, description, category }
```

**Configuration (`Program.cs`):**
```csharp
options.ApiVersionReader = new QueryStringApiVersionReader("api-version");
options.DefaultApiVersion = new ApiVersion(1, 0);
options.AssumeDefaultVersionWhenUnspecified = true;
```

**When to use:** Internal APIs, or when URL stability is critical and consumers can manage a query parameter.

---

## URL Segment Versioning

**Base URL:** `https://host/api/vN/products`  
**Version selector:** path segment `v1` or `v2`

The version is embedded in the URL path. Each version has a distinct URL, making it visible in logs, browser history, and any HTTP tooling without additional configuration.

```
GET /api/v1/products   → { id, name, price }
GET /api/v2/products   → { id, name, price, description, category }
POST /api/v1/products  → body: { name, price }
POST /api/v2/products  → body: { name, price, description, category }
```

**Configuration (`Program.cs`):**
```csharp
options.ApiVersionReader = new UrlSegmentApiVersionReader();
```

**Controller route:**
```csharp
[Route("api/v{version:apiVersion}/products")]
```

**When to use:** Business applications, public APIs, any context where version visibility in the URL improves observability and deprecation management.

---

## Contract Differences

| Field | V1 | V2 |
|---|---|---|
| `id` | ✓ | ✓ |
| `name` | ✓ | ✓ |
| `price` | ✓ | ✓ |
| `description` | — | ✓ |
| `category` | — | ✓ |

---

## `[ApiExplorerSettings]`

Each controller declares `[ApiExplorerSettings(GroupName = "v1")]` or `"v2"`. This group name is what NSwag's `ApiGroupNames` filter matches against when generating version-specific OpenAPI documents.

```csharp
[ApiVersion("2.0")]
[ApiExplorerSettings(GroupName = "v2")]
[Route("api/v{version:apiVersion}/products")]
public sealed class ProductsController : ControllerBase { ... }
```

## References

- [dotnet/aspnet-api-versioning](https://github.com/dotnet/aspnet-api-versioning)
- [New services quick start](https://github.com/dotnet/aspnet-api-versioning/wiki/New-Services-Quick-Start)
- [Supported version formats](https://github.com/dotnet/aspnet-api-versioning/wiki/Version-Format)
- [ApiExplorerSettings and OpenAPI integration](https://github.com/dotnet/aspnet-api-versioning/wiki/OData-Versioned-API-Explorer)
