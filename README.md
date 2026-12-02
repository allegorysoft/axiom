<p align="center">
  <a href="https://axiomframework.dev" target="_blank" rel="noopener noreferrer">
    <img src="etc/miscellaneous/diagrams/readme-banner.png" alt="Axiom - the modular .NET application framework" width="100%" />
  </a>
</p>

<p align="center">
  <a href="https://www.nuget.org/profiles/allegorysoft" target="_blank" rel="noopener noreferrer"><img alt="NuGet packages" src="https://img.shields.io/badge/NuGet-packages-004880?logo=nuget&amp;logoColor=white" /></a>
  <a href="LICENSE.md"><img alt="MIT license" src="https://img.shields.io/badge/license-MIT-22c55e" /></a>
  <img alt=".NET 11+" src="https://img.shields.io/badge/.NET-11%2B-512BD4?logo=dotnet&amp;logoColor=white" />
  <a href="https://axiomframework.dev/docs" target="_blank" rel="noopener noreferrer"><img alt="Documentation" src="https://img.shields.io/badge/docs-axiomframework.dev-0096FC" /></a>
  <a href="https://discord.com/invite/E8JfGEKcsj" target="_blank" rel="noopener noreferrer"><img alt="Discord" src="https://img.shields.io/badge/Discord-join-5865F2?logo=discord&amp;logoColor=white" /></a>
  <img alt="Status: early alpha" src="https://img.shields.io/badge/status-early%20alpha-f59e0b" />
</p>

<p align="center">
  Axiom is an open-source .NET framework for building modular business applications.<br />
  It brings together dependency injection, modular composition, data access, transactions, caching, eventing, multi-tenancy, localization, and more into one coherent foundation.<br />
  <a href="https://axiomframework.dev/docs" target="_blank" rel="noopener noreferrer">Explore the documentation</a>
</p>

> [!WARNING]
> Axiom is in early alpha. APIs may change without notice, and it is not yet recommended for production use.

## Why Axiom

Building business applications shouldn't mean rebuilding the same infrastructure every time.

Most applications end up implementing the same foundational concerns: service registration, module boundaries, transaction handling, cache invalidation, integration events, localization, and tenancy.

Axiom provides these capabilities through a consistent composition model and lifecycle, while staying out of your domain code.

- **Compose, don't configure.** Modules are discovered from the dependency graph, and services register themselves through conventions or attributes.
- **One transaction boundary.** A single unit of work coordinates services, repositories, local events, cache invalidation, and distributed events.
- **Adopt incrementally.** Every capability ships as its own NuGet package and works with the parts you already have.
- **Built on .NET.** Uses the hosting model, ASP.NET Core, and EF Core you already know, instead of replacing them.

## Architecture at a glance

<p align="center">
  <img src="etc/miscellaneous/diagrams/readme-architecture.png" alt="Axiom architecture overview" width="100%" />
</p>

Axiom sits between your application modules and the .NET platform, providing a shared foundation for cross-cutting infrastructure without imposing application-specific abstractions on your domain.

## One lifecycle for every operation

<p align="center">
  <img src="etc/miscellaneous/diagrams/readme-lifecycle.png" alt="Axiom unit of work lifecycle" width="100%" />
</p>

Whether an operation starts from an HTTP request, a distributed event, or an explicit `[UnitOfWork]` boundary, Axiom coordinates it through a single transactional lifecycle:

1. Save changes.
2. Dispatch local events.
3. Commit the transaction.
4. Invalidate caches.
5. Execute after-commit hooks.
6. Publish distributed events.

Failures before commit roll back the transaction. Side effects that must not run on failure are deferred until the data is durable.

Nested service calls automatically join the ambient unit of work, allowing the same lifecycle to follow an operation across module and service boundaries.

## What's included

| Capability | What you get |
|---|---|
| **Modularity** | Auto-discovered application packages, ordered lifecycle hooks, and runtime plugins. |
| **Dependency injection** | Convention-based registration with marker interfaces or `[Dependency]` attributes. |
| **Unit of work** | Ambient, nestable transactions with save, commit, rollback, and after-commit phases. |
| **Data & EF Core** | Repositories, connection strings, filtering, and EF Core relational/MongoDB integrations. |
| **Caching** | Cache abstraction over HybridCache, with optional FusionCache and Redis providers and after-commit invalidation. |
| **Eventing** | Local and distributed events with outbox/inbox support and a RabbitMQ transport. |
| **Interception** | Castle DynamicProxy pipeline for cross-cutting concerns such as logging, caching, authorization, and transactions. |
| **Multi-tenancy** | Ambient tenant context, resolution pipeline, tenant stores, and principal access checks. |
| **Localization** | JSON resources, culture fallback, file providers, and localizable exception codes. |
| **Security & settings** | Current principal access, string encryption, and global, tenant, and user setting values. |
| **File providers** | One virtual file system over embedded, physical, and custom providers. |
| **Distributed locking** | In-process and Madelson-backed locks for multi-instance workloads. |
| **ASP.NET Core** | Endpoints, middleware, MVC, exception handling, and unit-of-work integration. |
| **Observability** | OpenTelemetry tracing for unit of work and eventing. |

Packages follow the `Allegory.Axiom.*` naming convention. Install only what you need.

Browse all available packages on <a href="https://www.nuget.org/profiles/allegorysoft" target="_blank" rel="noopener noreferrer">NuGet</a>.

## Getting started

Requires the .NET 11 SDK.

Install the hosting packages:

```bash
dotnet add package Allegory.Axiom.Hosting.Abstractions
dotnet add package Microsoft.Extensions.Hosting
```

Integrate Axiom into your application with just two calls:

```csharp
var builder = Host.CreateApplicationBuilder(args);

// Configure Axiom and its modules.
await builder.ConfigureApplicationAsync();

var host = builder.Build();

// Initialize the application and its modules.
await host.InitializeApplicationAsync();

await host.RunAsync();
```

That's it! Axiom discovers and configures your modules during application setup, then initializes them when the host starts.

Explore the <a href="https://axiomframework.dev/docs/get-started/overview" target="_blank" rel="noopener noreferrer">Getting started guide</a> for more details.

## Status and community

Axiom is actively evolving. Contributions, feedback, and discussions are welcome.

- **Issues:** <a href="https://github.com/allegorysoft/axiom/issues" target="_blank" rel="noopener noreferrer">GitHub Issues</a>
- **Discussions:** <a href="https://discord.com/invite/E8JfGEKcsj" target="_blank" rel="noopener noreferrer">Discord</a>
- **Community:** <a href="https://www.reddit.com/r/AxiomFramework/" target="_blank" rel="noopener noreferrer">Reddit</a>
- **Packages:** <a href="https://www.nuget.org/profiles/allegorysoft" target="_blank" rel="noopener noreferrer">NuGet</a>

## License

The open-source core, everything outside `/enterprise`, is licensed under the [MIT License](etc/licenses/MIT.md).

Enterprise packages use the [PolyForm Internal Use License](etc/licenses/POLYFORM-Internal-Use.md), with a [Commercial License](etc/licenses/COMMERCIAL_LICENSE.md) available for commercial distribution.