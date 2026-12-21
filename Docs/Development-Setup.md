# Development setup

## Prerequisites

- .NET 10 SDK
- Git
- A relational database configured for the selected EF Core provider
- Redis when distributed caching is enabled
- Kafka when running the Consumer host

## Restore, build, and test

Run from the repository root:

```powershell
dotnet restore Asclepius.slnx
dotnet build Asclepius.slnx --configuration Release --no-restore
dotnet test Asclepius.slnx --configuration Release --no-build
```

## Hosts

- `sources/back/Asclepius.API` is the HTTP API composition root.
- `sources/back/Asclepius.Consumer` is the messaging/outbox host.
- `sources/back/Asclepius.Persistence` owns the EF Core context and relational mappings.

Host configuration is supplied through `appsettings.json`, environment-specific configuration, environment variables, and secret stores. Do not commit credentials. Tenant identity and membership authorization must be configured at the HTTP and messaging boundaries.

## Persistence lifecycle

The canonical EF model is in `Asclepius.Persistence/ApplicationDbContext.cs`. Migrations are created and reviewed locally by the maintainer. Runtime startup does not generate migrations or insert sample data.

The framework owns soft-delete filters, tenant query filtering, and optimistic concurrency mechanics. Asclepius maps framework lifecycle fields to the canonical database column names.

## Docker

The API and Consumer Dockerfiles target .NET 10. The Docker Compose project is a local development topology, not a production deployment specification. Supply database, Redis, Kafka, and tenant/authentication configuration appropriate to the environment before starting the hosts.

## Architecture constraints

- Exactly four canonical domain entities: WorkStream, Activity, Decision, CheckInDelta.
- One Activity record provides both technical and plain-language projections.
- Organizational roles are enforced through capability policies outside the domain entities.
- Franz.Common namespaces and APIs remain framework-owned and unchanged.
- No MediatR; use Franz.Common.Mediator.
