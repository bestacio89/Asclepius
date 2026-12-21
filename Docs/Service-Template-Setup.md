# Service template setup

This template targets .NET 10 and uses the Franz 3.1.0 package baseline.

## Multi-tenancy

The API and Consumer hosts require validated tenant execution contexts by default. Implement the application-owned tenant store, HTTP resolver, HTTP membership authorizer, and message producer authorizer before starting the hosts. The sample uses `SharedDatabase`; the framework also supports `TenantDatabase` and `DomainDatabase` for relational EF provider routing. See the [complete multi-tenancy guide](../docs/multitenancy/README.md) before changing the isolation mode.

## Configuration

Configuration is supplied by `appsettings.json`, environment-specific configuration, environment variables, and deployment secret stores. Never commit credentials.

The API defaults to PostgreSQL for local development. The sample host uses the EF Core relational registration path and supports `postgres`, `mariadb`, `sqlserver`, and `oracle` through `Database:Provider`. The domain and persistence projects do not reference a provider-specific Franz package.

Franz 3.1.0 also provides native Cosmos DB, MongoDB, and DynamoDB integrations. These are not interchangeable EF Core providers. Changing `Database:Provider` alone does not convert this sample's `ApplicationDbContext`, repositories, seeders, migrations, or transaction behavior to a document-store model. A service adopting DynamoDB must compose `AddDynamoDbDatabase(configuration)` instead of `AddRelationalDatabase<TContext>` and provide application-owned document serializers, table definitions, and repositories. Cosmos DB and MongoDB require their corresponding provider-specific context/document composition. See [persistence provider guidance](../docs/multitenancy/provider-guidance.md) before changing the storage model.

Override database values through environment variables, for example:

- `Database__Provider=Postgres`
- `Database__ServerName=localhost`
- `Database__DatabaseName=service_dev`
- `Database__UserName=postgres`
- `Database__Password=<secret-from-your-secret-store>`
- `Database__Port=5432`

The Redis cache connection is configured through `ConnectionStrings:Redis` (`ConnectionStrings__Redis` in environment variables). The local default is `localhost:6379,abortConnect=false`; provide a managed Redis endpoint and credentials through deployment configuration in non-local environments.

The consumer host's Kafka options are bound under `Messaging:Kafka`. Required settings include `BootstrapServers` and `GroupId`. Kafka security credentials belong in environment variables or a secret store, not in the repository. Outbox settings are under `Messaging:Outbox`.

## Runtime lifecycle

- API and consumer hosts compose Franz services at the host boundary.
- The API runs migrations and ordered seeders only in the Development environment.
- Production schema migrations belong to the deployment/orchestration pipeline.
- The consumer registers the Kafka hosted listener and outbox listener with the .NET Generic Host so their lifecycle is coordinated with application shutdown.
- The relational provider is selected through configuration rather than by a provider-specific reference in the persistence project.

## Validation

The GitHub Actions workflow runs on pull requests targeting `develop` and can also be invoked manually. It restores, builds in Release, and runs the solution tests using the .NET 10 SDK.


For tenant lifecycle, cache isolation, transport propagation, database provisioning, migrations, and provider-specific limitations, see the [Multi-tenancy guide](../docs/multitenancy/README.md).
