# ADR-0002: Use NSwag for typed client generation via MSBuild

## Status

Accepted

## Context

REST clients can be maintained by hand, generated manually from a spec, or generated automatically at build time. Hand-written clients drift from the API. Manual generation requires a developer action. Automatic build-time generation keeps the client always in sync.

Several tools support OpenAPI-to-C# generation:

| Tool | Generation model | Notes |
|---|---|---|
| **NSwag** | Build-time or CLI | Generates interface + implementation; mature ecosystem |
| **Kiota** (Microsoft) | CLI / build-time | Strong Graph and multi-language support; heavier output |
| **AutoRest** | CLI | Designed for large specs; complex configuration |
| **Refit** | Hand-authored interface | Lightweight, but the interface must be written manually |

The priority for this sample is zero-friction local setup, a simple auditable configuration format, and interface-based output suitable for DI.

## Decision

Use NSwag integrated via MSBuild post-build targets on the API project. The generation chain runs in two phases:

1. **Spec generation** (`aspNetCoreToOpenApi`): the API project launches itself in-process, calls its own Swagger endpoint, and writes `openapi-v1.json` / `openapi-v2.json` to the Client project directory.
2. **Client generation** (`openApiToCSharpClient`): NSwag reads those specs and writes `Generated/ProductsClientV*.cs`.

All NSwag configuration files (`nswag-v*.json`, `nswag-client-v*.json`) live in the Client project. The API project only triggers execution.

Generated files (`openapi-*.json`, `Generated/`) are git-ignored — they are build artifacts.

## Consequences

**Positive:**
- Building the solution is the only required step; no separate generation command.
- NSwag config files are plain JSON — auditable in version control.
- Interface-only output (`IProductsClient`) keeps DI registration clean and testable.
- Incremental builds: MSBuild `Inputs`/`Outputs` skip regeneration when the spec is unchanged.

**Negative:**
- Generated code is voluminous (~500 LOC per client) and must be git-ignored.
- The spec generation step launches the API process in-process, which increases build time.
- NSwag tool must be present on the build machine (restored via NuGet tool reference).

## References

- [RicoSuter/NSwag](https://github.com/RicoSuter/NSwag) — NSwag GitHub repository
- [Get started with NSwag — MS Docs](https://learn.microsoft.com/en-us/aspnet/core/tutorials/getting-started-with-nswag)
- [NSwag — aspNetCoreToOpenApi generator](https://github.com/RicoSuter/NSwag/wiki/AspNetCoreToOpenApiCommand)
- [NSwag — openApiToCSharpClient generator](https://github.com/RicoSuter/NSwag/wiki/CSharpClientGenerator)
- [Kiota](https://github.com/microsoft/kiota) — Microsoft's alternative client generator
- [Refit](https://github.com/reactiveui/refit) — type-safe REST client via hand-authored interfaces
