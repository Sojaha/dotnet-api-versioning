# Gateway

The gateway (`Versioning.Gateway`) is a YARP reverse proxy that:

1. Routes requests to the correct upstream API based on URL pattern.
2. Proxies Swagger UI asset requests to each upstream, stripping the namespace prefix.
3. Serves an aggregated Swagger UI at `/swagger` listing all four documents.

## Routing Rules

| Priority | Path Pattern | Upstream |
|---|---|---|
| 1 | `/api/v{version}/{**rest}` | UrlSegment API |
| 2 | `/swagger/urlsegment/{**rest}` | UrlSegment API (strips `/swagger/urlsegment`, prepends `/swagger`) |
| 3 | `/swagger/querystring/{**rest}` | QueryString API (strips `/swagger/querystring`, prepends `/swagger`) |
| 4 | `{**catch-all}` | QueryString API |

## Swagger UI Documents

The gateway's `/swagger` endpoint aggregates four documents:

| Label | Spec URL |
|---|---|
| QueryString API v1 | `/swagger/querystring/v1/swagger.json` |
| QueryString API v2 | `/swagger/querystring/v2/swagger.json` |
| UrlSegment API v1 | `/swagger/urlsegment/v1/swagger.json` |
| UrlSegment API v2 | `/swagger/urlsegment/v2/swagger.json` |

## Service Discovery

Upstream addresses use the `https+http://` scheme with Aspire service names:

```json
"versioning-querystring-api"
"versioning-urlsegment-api"
```

Aspire injects `services__versioning-*__http__0` environment variables into the gateway process at runtime. `Microsoft.Extensions.ServiceDiscovery.Yarp` resolves them transparently.

## References

- [YARP documentation](https://microsoft.github.io/reverse-proxy/)
- [YARP — Route and cluster configuration](https://microsoft.github.io/reverse-proxy/articles/config-files.html)
- [YARP — Path and header transforms](https://microsoft.github.io/reverse-proxy/articles/transforms.html)
- [Scalar / Swagger UI — OpenAPI document aggregation](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/aspnetcore-openapi)
- [Microsoft.Extensions.ServiceDiscovery.Yarp](https://learn.microsoft.com/en-us/dotnet/aspire/service-discovery/overview#use-service-discovery-with-yarp)
