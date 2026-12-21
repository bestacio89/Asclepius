# Multi-tenancy integration

This page is the entry point for Asclepius's tenant isolation configuration. The complete guidance is organized by concern:

- [Multi-tenancy overview](multitenancy/README.md)
- [Fundamentals and trust boundaries](multitenancy/fundamentals.md)
- [Database isolation modes](multitenancy/database-isolation.md)
- [HTTP integration](multitenancy/http.md)
- [Messaging integration](multitenancy/messaging.md)
- [gRPC integration](multitenancy/grpc.md)
- [Tenant-aware caching](multitenancy/caching.md)
- [Background jobs](multitenancy/background-jobs.md)
- [Provisioning and migrations](multitenancy/provisioning-migrations.md)
- [Testing strategy](multitenancy/testing.md)
- [Persistence provider guidance](multitenancy/provider-guidance.md)

The API host requires tenant-aware HTTP resolution and authenticated membership authorization. The Consumer requires a validated tenant execution scope for message processing. The current persistence model uses shared relational storage. Tenant registry, identity integration, and boundary-specific authorization remain application-owned responsibilities.
