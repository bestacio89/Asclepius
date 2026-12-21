# Asclepius

**A low-friction delivery alignment hub for medical software teams at RDS Diagnostics.**

Asclepius replaces duplicated ticket workflows with one canonical delivery record and two projections:

- **Technical Lens** — implementation state, technical summary, blockers, and evidence.
- **Plain-Language Lens** — progress understandable to delivery stakeholders and explicit decision requests.

The same Activity powers both views. The projections must never become separate tasks.

## Canonical domain

The backend is intentionally constrained to four tenant-scoped records:

| Record | Responsibility |
|---|---|
| `WorkStream` | Delivery objective, owner, priority, and archive lifecycle. |
| `Activity` | One unit of work with shared state and both technical/plain-language lenses. |
| `Decision` | Immutable record of a decision, its context, outcome, and authority. |
| `CheckInDelta` | Immutable, append-oriented progress update for an Activity. |

Activity state is shared by both projections:

| Domain state | Plain-language projection |
|---|---|
| `Queued` | Planned |
| `InProgress` | On Track |
| `Blocked` | Needs Attention |
| `Paused` | Paused |
| `Done` | Shipped |

## Responsibility boundaries

Organizational roles are authorization concerns, not fields on WorkStream or Activity. The intended responsibility domains are:

- **DBA:** database schema, migrations, data integrity, backup/restore, retention, and performance.
- **DevOps:** CI/CD, deployment, infrastructure, runtime configuration, and operational observability.
- **Developer:** implementation and engineering updates to Activity state and the technical lens.
- **QA:** verification strategy, test execution, evidence assessment, and quality gates.
- **Architect:** cross-cutting technical direction, architecture constraints, and architecture decisions.
- **Project Manager:** delivery priority, plain-language progress, actionable decision requests, and coordination.
- **Specialists:** Security, Regulatory/Quality, Clinical, and Systems Engineering responsibilities can be introduced as capability sets.

The authorization policy layer will map identities to capabilities and scoped actions. It will not duplicate Activities or embed a global role enum in the domain.

## Technology foundation

- .NET 10 / C# 14
- Franz.Common 3.1.0 as an external framework dependency
- EF Core relational persistence
- Franz.Common entity lifecycle, tenant filters, soft deletes, and optimistic concurrency
- Franz.Common.Mediator pipelines
- Structured logging and OpenTelemetry
- API and Consumer hosts
- xUnit and FluentAssertions architecture/domain tests

Asclepius owns its application and domain code. Franz.Common owns its framework APIs and implementation. No framework code is copied into this repository.

## Repository layout

```text
sources/back/
  Asclepius.Domain/
  Asclepius.Contracts/
  Asclepius.Application/
  Asclepius.Persistence/
  Asclepius.API/
  Asclepius.Consumer/
  Asclepius.ClientHttp/

Tests/
  Asclepius.Testing/
  Asclepius.Testing.ArchitecturalReports/

Docs/
Infrastructure/
pipelines/
scripts/
```

## Build and test

Install the .NET 10 SDK, then run from the repository root:

```powershell
dotnet restore Asclepius.slnx
dotnet build Asclepius.slnx --configuration Release --no-restore
dotnet test Asclepius.slnx --configuration Release --no-build
```

GitHub Actions runs the same restore/build/test sequence for pull requests targeting `develop`.

## Persistence and migrations

The EF model is defined in `Asclepius.Persistence/ApplicationDbContext.cs`. The application uses Franz.Common's entity lifecycle and concurrency abstractions:

- `DateDeleted` maps to the `DeletedAt` column.
- `ConcurrencyVersion` maps to the `RowVersion` column.
- Tenant filters and soft-delete behavior remain framework-owned.
- `WorkStream` and `Activity` use optimistic concurrency.
- Tenant-qualified relationships prevent cross-tenant references.

Migrations are generated and reviewed locally by the maintainer. The application does not silently generate production schema changes or seed template data at startup.

## Current implementation boundary

The canonical domain and persistence foundation are being established first. Application use cases, API endpoints, frontend projections, and role-to-capability authorization policies are separate checkpoints. Authentication provider selection and identity provisioning are not yet fixed.

See [Development Setup](Docs/Development-Setup.md) and [Multi-tenancy guidance](Docs/multitenancy/README.md) for the current host and isolation configuration.
