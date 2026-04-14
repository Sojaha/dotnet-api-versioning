# ADR-0003: Use YARP as a single-entry gateway

## Status

Accepted

## Context

With two separate API services running on different ports, the Blazor UI would need to manage two `HttpClient` base addresses and two sets of configurations. In a production setup, a reverse proxy handles routing, port consolidation, and cross-cutting concerns at the edge.

The same problem applies to Swagger UI: without aggregation, a developer would need to know the individual ports of each service and navigate to each separately.

## Decision

Add a YARP (Yet Another Reverse Proxy) project (`Versioning.Gateway`) as the single entry point for all HTTP traffic from the Blazor UI. Routing rules in `appsettings.json` direct requests to the correct upstream:

| Pattern | Upstream |
|---|---|
| `/api/v{version}/{**rest}` | UrlSegment API |
| `/swagger/urlsegment/{**rest}` | UrlSegment API (prefix stripped) |
| `/swagger/querystring/{**rest}` | QueryString API (prefix stripped) |
| `{**catch-all}` | QueryString API |

The gateway also serves an aggregated Swagger UI at `/swagger` that lists all four versioned API documents (QueryString v1/v2, UrlSegment v1/v2).

Upstream addresses use Aspire service discovery names (`versioning-querystring-api`, `versioning-urlsegment-api`), resolved at runtime via `Microsoft.Extensions.ServiceDiscovery.Yarp`.

## Consequences

**Positive:**
- The Blazor UI maintains a single `HttpClient` base address, simplifying DI configuration.
- Swagger aggregation provides one URL to explore all versioned APIs.
- Routing logic is centralised and readable in a single configuration file.
- Mirrors a real-world production pattern (API gateway in front of multiple services).

**Negative:**
- Adds an extra network hop to all requests during local development.
- YARP routing rules must be kept in sync with API route patterns — a mismatch silently misdirects traffic.

## References

- [microsoft/reverse-proxy](https://github.com/microsoft/reverse-proxy) — YARP GitHub repository
- [YARP documentation](https://microsoft.github.io/reverse-proxy/)
- [YARP — Route and cluster configuration](https://microsoft.github.io/reverse-proxy/articles/config-files.html)
- [YARP — Header and path transforms](https://microsoft.github.io/reverse-proxy/articles/transforms.html)
- [Microsoft.Extensions.ServiceDiscovery.Yarp](https://learn.microsoft.com/en-us/dotnet/aspire/service-discovery/overview#use-service-discovery-with-yarp)
