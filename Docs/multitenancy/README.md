# Multi-tenancy guide

This guide describes the multi-tenancy capabilities available through Franz.Common 3.1.0 and how Asclepius composes them at its host and persistence boundaries.

Asclepius currently uses **tenant-required HTTP and messaging boundaries** and **shared relational database isolation**. This is the current host profile, not a requirement that every deployment use the same storage topology. Tenant identity, membership, provisioning, and authorization must be connected to the authoritative identity and tenant registry.

## Start here

| Concern | Guide |
|---|---|
| Concepts, trust boundaries, and service responsibilities | [Fundamentals](fundamentals.md) |
| Shared, tenant-per-database, and domain-per-database routing | [Database isolation modes](database-isolation.md) |
| HTTP tenant resolution and membership authorization | [HTTP integration](http.md) |
| Kafka/RabbitMQ message context and producer authorization | [Messaging integration](messaging.md) |
| gRPC client/server propagation and authorization | [gRPC integration](grpc.md) |
| Tenant-safe cache keys and tenant registry caching | [Caching](caching.md) |
| Background jobs and scheduled work | [Background jobs](background-jobs.md) |
| Database provisioning, migrations, credentials, and lifecycle | [Provisioning and migrations](provisioning-migrations.md) |
| Test strategy and isolation verification | [Testing](testing.md) |
| Relational, Cosmos DB, MongoDB, and DynamoDB implementation differences | [Provider guidance](provider-guidance.md) |

## Asclepius host baseline

The API configuration enables tenant resolution and authenticated membership authorization. The Consumer requires a validated tenant execution scope for message processing. Both hosts use the shared relational persistence profile.

The API binds configuration from `MultiTenancy:Http` and `MultiTenancy:Claims`. The Consumer binds its messaging tenant settings from `Messaging:Tenant`. The tenant registry and identity integration must be supplied by the deployment/application boundary; no placeholder identity store is embedded in the domain model.

## Important distinction

There are three database target-selection modes in `DatabaseIsolationMode`:

- `SharedDatabase`
- `TenantDatabase`
- `DomainDatabase`

These are database routing policies, not three different HTTP or messaging protocols. HTTP, messaging, and gRPC establish validated execution identity. Persistence consumes that identity to apply query/write isolation and, when configured, select a database target.

Do not treat database routing as database provisioning, and do not treat tenant resolution as authorization.

## Recommended adoption sequence

1. Define tenant and domain lifecycle, identity ownership, and membership rules.
2. Connect the authoritative tenant registry and boundary-specific resolver/authorizer contracts.
3. Keep fail-closed HTTP and Consumer settings enabled.
4. Choose a database isolation mode and implement its provisioning and migration lifecycle.
5. Verify cache, messaging, gRPC, background-job, and administrative paths.
6. Run the cross-tenant negative tests in [Testing](testing.md) before deployment.

For package-level contracts, consult Franz.Common 3.1.0 documentation for `Franz.Common.MultiTenancy`, `Franz.Common.Http.MultiTenancy`, `Franz.Common.Messaging.MultiTenancy`, and the relevant persistence adapter.
