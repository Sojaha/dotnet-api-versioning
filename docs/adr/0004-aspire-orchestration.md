# ADR-0004: Use .NET Aspire for local orchestration

## Status

Accepted

## Context

Running four services locally (2 APIs, gateway, Blazor web) with correct startup order and inter-service communication requires coordination. Without an orchestrator, a developer must start each service manually in the right order, manage port assignments, and hardcode service discovery URLs in configuration files.

## Decision

Use .NET Aspire's `AppHost` project (`Versioning.AppHost`) to:

- Register all four services as Aspire resources.
- Wire service discovery references with `WithReference`, so each service receives the correct base address of its dependencies via injected environment variables.
- Enforce startup ordering with `WaitFor`, ensuring the APIs are ready before the gateway or web project starts.
- Expose the Aspire dashboard for resource health, structured logs, and distributed traces.

Services communicate using the `https+http://` scheme with Aspire service names as hostnames (e.g. `https+http://versioning-gateway`). Aspire injects `services__<name>__http__0` environment variables at runtime; `Microsoft.Extensions.ServiceDiscovery` resolves them transparently.

## Consequences

**Positive:**
- A single `dotnet run` on the AppHost starts the entire stack in the correct order.
- No hardcoded ports anywhere in the codebase — Aspire allocates them dynamically.
- The dashboard provides a unified view of logs, traces, and resource health across all services.
- Mirrors deployment patterns: Aspire manifests can target Azure Container Apps or Kubernetes.

**Negative:**
- Requires .NET 10 SDK — Aspire is included, no separate workload needed.
- Dashboard port 15888 must be free on the developer machine.
- AppHost project must be updated whenever a new service is added to the solution.

## References

- [dotnet/aspire](https://github.com/dotnet/aspire) — .NET Aspire GitHub repository
- [.NET Aspire overview — MS Docs](https://learn.microsoft.com/en-us/dotnet/aspire/get-started/aspire-overview)
- [.NET Aspire — Service discovery](https://learn.microsoft.com/en-us/dotnet/aspire/service-discovery/overview)
- [.NET Aspire — Orchestration (AppHost)](https://learn.microsoft.com/en-us/dotnet/aspire/app-host/overview)
- [.NET Aspire — Dashboard](https://learn.microsoft.com/en-us/dotnet/aspire/fundamentals/dashboard/overview)
