<p align="center">
  <img src="etc/miscellaneous/diagrams/readme-banner.png" alt="Axiom  the modular .NET application framework" width="100%" />
</p>

<p align="center">
  <a href="https://www.nuget.org/profiles/allegorysoft"><img alt="NuGet packages" src="https://img.shields.io/badge/NuGet-packages-004880?logo=nuget&amp;logoColor=white" /></a>
  <a href="LICENSE.md"><img alt="MIT license" src="https://img.shields.io/badge/license-MIT-22c55e" /></a>
  <img alt=".NET 11+" src="https://img.shields.io/badge/.NET-11%2B-512BD4?logo=dotnet&amp;logoColor=white" />
  <a href="https://axiomframework.dev/docs"><img alt="Documentation" src="https://img.shields.io/badge/docs-axiomframework.dev-0096FC" /></a>
  <a href="https://discord.com/invite/E8JfGEKcsj"><img alt="Discord" src="https://img.shields.io/badge/Discord-join-5865F2?logo=discord&amp;logoColor=white" /></a>
  <img alt="Status: early alpha" src="https://img.shields.io/badge/status-early%20alpha-f59e0b" />
</p>

<p align="center">
  Axiom is an open-source .NET framework for building modular business applications.<br />
  Dependency injection, modular composition, data access, transactions, caching, eventing, multi-tenancy, localization, and more <br />
  in one coherent foundation, so you can focus on your business logic.
</p>

> [!WARNING]
> Axiom is in early alpha. APIs may change without notice, and it is not yet recommended for production use.

## Why Axiom

Most applications end up rebuilding the same infrastructure: service registration, module boundaries, transaction handling, cache invalidation, integration events, localization, and tenancy. Axiom provides that infrastructure once, with a consistent composition model and lifecycle, while staying out of your domain code.

- **Compose, don't configure.** Modules are discovered from the dependency graph, and services register themselves through conventions or attributes.
- **One transaction boundary.** A single unit of work coordinates services, repositories, local events, cache invalidation, and distributed events.
- **Adopt incrementally.** Every capability ships as its own NuGet package and works with the parts you already have.
- **Built on .NET.** Uses the hosting model, ASP.NET Core, and EF Core you already know, instead of replacing them.

## Architecture at a glance

<p align="center">
  <img src="etc/miscellaneous/diagrams/readme-architecture.png" alt="Axiom sits between application modules and the .NET platform, providing modularity, dependency injection, interception, unit of work, data access, caching, eventing, multi-tenancy, localization, security, settings, file providers, distributed locking, and observability." width="100%" />
</p>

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

Packages follow the `Allegory.Axiom.*` naming convention. Install only what you need  browse the full list on [NuGet](https://www.nuget.org/profiles/allegorysoft).

## Quick start

Requires the .NET 11 SDK. Install the hosting infrastructure:

```bash
dotnet new console -n MyAxiomApp
cd MyAxiomApp
dotnet add package Allegory.Axiom.Hosting.Abstractions
dotnet add package Microsoft.Extensions.Hosting
```

Create a service. Implementing a marker interface is enough for Axiom to discover and register it:

```csharp
// Greeter.cs
using Allegory.Axiom.DependencyInjection;

namespace MyAxiomApp;

public interface IGreeter
{
    string Greet(string name);
}

public sealed class Greeter : IGreeter, ITransientService
{
    public string Greet(string name) => $"Hello, {name}!";
}
```

Configure the host and resolve the service:

```csharp
// Program.cs
using Allegory.Axiom.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MyAxiomApp;

var builder = Host.CreateApplicationBuilder(args);
await builder.ConfigureApplicationAsync();

var host = builder.Build();
await host.InitializeApplicationAsync();

var greeter = host.Services.GetRequiredService<IGreeter>();
Console.WriteLine(greeter.Greet("Axiom"));
```

Run it with `dotnet run`. You should see `Hello, Axiom!`.

## One lifecycle for every operation

<p align="center">
  <img src="etc/miscellaneous/diagrams/readme-lifecycle.png" alt="A unit of work saves changes, dispatches local events, commits the transaction, then invalidates caches, runs after-commit hooks, and publishes distributed events. Failures before commit roll back." width="100%" />
</p>

When an operation starts  an HTTP request, a distributed event, or an explicit `[UnitOfWork]` boundary  Axiom opens a unit of work and runs the whole operation through one transactional lifecycle: save changes, dispatch local events, commit, then invalidate caches, run after-commit hooks, and publish distributed events. A failure before commit rolls everything back, while side effects that must not run on failure wait until the data is durable. Nested service calls join the ambient unit of work automatically, so the same boundary follows the operation across module and service boundaries.

## Works with your stack

Axiom runs on **.NET 11+** and uses the **ASP.NET Core** and **EF Core** you already have. Add **Redis**, **RabbitMQ**, **MongoDB**, or **OpenTelemetry** when you need them. Console apps, web APIs, and background workers share the same application model and the same set of modules.

## Documentation

Visit **[axiomframework.dev](https://axiomframework.dev)** for the project website, or jump into the docs:

- [Getting started](https://axiomframework.dev/docs/get-started/overview)
- [Dependency injection](https://axiomframework.dev/docs/concepts/dependency-injection)
- [Modularity](https://axiomframework.dev/docs/concepts/modularity/overview)
- [Interception](https://axiomframework.dev/docs/concepts/interception)
- [Unit of work](https://axiomframework.dev/docs/concepts/unit-of-work)
- [File providers](https://axiomframework.dev/docs/concepts/file-providers)
- [Localization](https://axiomframework.dev/docs/concepts/localization)
- [Multi-tenancy](https://axiomframework.dev/docs/concepts/multi-tenancy)
- [Current user](https://axiomframework.dev/docs/concepts/current-user)
- [Exception handling](https://axiomframework.dev/docs/concepts/exception-handling)

## Status and community

Axiom is actively evolving. Follow the [open issues](https://github.com/allegorysoft/axiom/issues) or join the conversation on [Discord](https://discord.com/invite/E8JfGEKcsj), [Reddit](https://www.reddit.com/r/AxiomFramework/), and [NuGet](https://www.nuget.org/profiles/allegorysoft). Contributions are welcome.

## License

The open-source core  everything outside `/enterprise`  is licensed under the [MIT License](etc/licenses/MIT.md). Enterprise packages use the [PolyForm Internal Use License](etc/licenses/POLYFORM-Internal-Use.md), with a [Commercial License](etc/licenses/COMMERCIAL_LICENSE.md) available for commercial distribution.
