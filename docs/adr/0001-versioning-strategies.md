# ADR-0001: Demonstrate two versioning strategies side by side

## Status

Accepted

## Context

When learning API versioning in ASP.NET Core, a single implementation does not reveal the trade-offs. The meaningful questions — what does the URL look like, how do generated clients differ, how does routing configuration change — can only be answered by comparison.

The two most common strategies in ASP.NET Core are:

- **Query string**: version is a query parameter (`?api-version=1.0`). The URL path is stable across versions.
- **URL segment**: version is part of the path (`/api/v1/products`). Each version has a distinct URL.

## Decision

Implement both strategies as separate ASP.NET Core Web API projects within the same solution. Each strategy gets its own API project (`Versioning.QueryString.Api`, `Versioning.UrlSegment.Api`), its own generated client project, and its own routes in the gateway.

Both APIs expose the same resource (Products) with the same v1/v2 contract difference, so the comparison is fair.

## Consequences

**Positive:**
- Trade-offs are directly observable: URL shape, generated client interface signature, routing rules.
- The Blazor UI can call both strategies live, showing the difference in practice.

**Negative:**
- Solution complexity doubles (2 APIs, 2 client projects, 4 Swagger documents instead of 1 of each).
- Gateway routing rules must explicitly distinguish between the two URL patterns.

## References

- [dotnet/aspnet-api-versioning](https://github.com/dotnet/aspnet-api-versioning) — the `Asp.Versioning.*` packages used in both API projects
- [API versioning in ASP.NET Core — MS Docs](https://github.com/dotnet/aspnet-api-versioning/wiki/New-Services-Quick-Start)
- [QueryStringApiVersionReader](https://github.com/dotnet/aspnet-api-versioning/wiki/Version-Format#query-string)
- [UrlSegmentApiVersionReader](https://github.com/dotnet/aspnet-api-versioning/wiki/Version-Format#url-segment)
