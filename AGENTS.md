# OnlineStore.AuthService — Agent Instructions

Authentication microservice for the OnlineStore platform. Exposes a **GraphQL API** (HotChocolate), uses **ASP.NET Core Identity + JWT**, **PostgreSQL via EF Core**, and **Kafka** (Silverback) for event publishing.

## Solution Layout

```
app/
  OnlineStore.AuthService.Api/        # GraphQL API host (entry point)
  OnlineStore.AuthService.Core/       # Business logic: handlers, validators, services
  OnlineStore.AuthService.DataAccess/ # EF Core DbContext + migrations
  OnlineStore.AuthService.Models/     # Domain model (AuthUser)
tests/
  OnlineStore.AuthService.Core.UnitTests/  # xUnit + Moq unit tests
  OnlineStore.AuthService.Core.IntegrationTests/ # xUnit + Testcontainers PostgreSQL integration tests
  OnlineStore.AuthService.Core.IntegrationTests/ # xUnit + Testcontainers PostgreSQL integration tests
```

`Core` depends on `DataAccess`; `Api` depends on `Core`. Models has no project dependencies.

## Build & Run

```bash
# Build entire solution
dotnet build OnlineStore.AuthService.sln

# Run the API (requires PostgreSQL + Kafka reachable)
dotnet run --project app/OnlineStore.AuthService.Api

# Run via Docker Compose (pulls image from ACR — no local build by default)
docker compose up

# Run tests
dotnet test tests/OnlineStore.AuthService.Core.UnitTests
dotnet test tests/OnlineStore.AuthService.Core.IntegrationTests
dotnet test tests/OnlineStore.AuthService.Core.IntegrationTests
```

## EF Core Migrations

Run from the solution root. The startup project is `Api`; the migrations project is `DataAccess`.

```bash
dotnet ef migrations add <MigrationName> \
  --project app/OnlineStore.AuthService.DataAccess \
  --startup-project app/OnlineStore.AuthService.Api

dotnet ef database update \
  --project app/OnlineStore.AuthService.DataAccess \
  --startup-project app/OnlineStore.AuthService.Api
```

Connection string is resolved in priority order: env var `ConnectionString` → env var `CONNECTION_STRING` → `appsettings.json` `ConnectionStrings:ConnectionString`.

## Architecture Patterns

### CQRS with MediatR
Every operation has three files in `Core/Handlers/<OperationName>/`:
- `<Operation>Request.cs` — implements `IRequest<TResponse>`, carries input with `[Required]` / FluentValidation attributes
- `<Operation>Handler.cs` — implements `IRequestHandler<TRequest, TResponse>`
- `<Operation>Response.cs` — plain record/class returned to GraphQL

`GenericPipelineBehavior<TRequest, TResponse>` (`Core/Mediatr/`) auto-discovers and invokes any `AbstractValidator<TRequest>` found in the assembly before the handler runs. **Always co-locate validators with requests.**

### GraphQL (HotChocolate)
- Schema is split using `[ExtendObjectType]` on `ServiceConstants.CommonQueryType` / `CommonMutationType`.
- Dev endpoint: `/api/auth-service/graphql`; production: `/`
- Mutations call `_mediator.Send(request, cancellationToken)` — do not add business logic inside mutation/query classes.
- Authorization uses `[Authorize(Roles = new[] { ... })]` from `HotChocolate.Authorization`.

### Authentication
- ASP.NET Core Identity with `AuthUser : IdentityUser` (adds `PasswordExpiration` and `ConfirmationTokenId`).
- JWT validated using `JWT:ValidAudience`, `JWT:ValidIssuer`, `JWT:Secret` from configuration.
- `UserManager<AuthUser>` and `RoleManager<IdentityRole>` are scoped — handlers resolve them via `IServiceScopeFactory`.

### Kafka (Silverback)
- Producer: `IProduserServiceWrapper` / `ProduserServiceWrapper`
- Broker URL from env var `KAFKA_BROKERS` (default `kafka:9092`).
- Topic configured via `KafkaConfiguration:Topic` in appsettings (`auth-service`).
- Schema registry: `KafkaConfiguration:SchemaRegistryUrl`.
- Consumer registrations go in `KafkaRegistrator.RegisterConsumerServices`.

### Feature Flags
Managed by `Microsoft.FeatureManagement`. Flags in `appsettings.json` under `FeatureFlags`: `Kafka`, `AzureServiceBus`, `NpgSql`, `SqlServer`.

## Configuration Reference

| Key | Source | Notes |
|-----|--------|-------|
| `CONNECTION_STRING` | env var | PostgreSQL connection string |
| `CORS_ORIGINS` | env var | Semicolon-separated allowed origins |
| `KAFKA_BROKERS` | env var | Kafka bootstrap servers |
| `JWT:Secret` | appsettings / secrets | Must be set; throws on missing |
| `JWT:ValidAudience` / `JWT:ValidIssuer` | appsettings | Token validation parameters |

For local development use `dotnet user-secrets` (UserSecretsId: `532e75d1-764c-4db7-9cf1-7b23cee17fb4`).

## Adding a New Operation (Checklist)

1. Create `Core/Handlers/<OperationName>/` with `Request`, `Response`, `Handler`.
2. If validation is needed, add `<OperationName>Validator : AbstractValidator<TRequest>` in the same folder.
3. Add the mutation/query method to the appropriate class in `Api/Schemas/Mutations/` or `Api/Schemas/Queries/`.
4. Add a unit test under `tests/.../RequestHandlers/<OperationName>/`.

## Testing Conventions

- Framework: xUnit + Moq; `Usings.cs` has global `using Xunit;`.
- Tests live under `tests/OnlineStore.AuthService.Core.UnitTests/RequestHandlers/<OperationName>/`.
- Use `Helpers/` for shared test utilities.
- Identity services (`UserManager`, `RoleManager`) must be mocked — no database in unit tests.
- Integration tests use `tests/OnlineStore.AuthService.Core.IntegrationTests` and must prefer Testcontainers-backed PostgreSQL over in-memory database substitutes.

## Common Pitfalls

- **Typo in namespace**: Extensions folder is spelled `Extentions` (not `Extensions`) throughout the codebase — keep consistent.
- **Scoped Identity services**: `UserManager` is scoped; handlers must resolve it via `IServiceScopeFactory`, not constructor injection.
- **GraphQL error handling**: All exceptions are filtered through `GraphQLErrorFilter` — throw domain exceptions; do not return error strings.
- **docker-compose.yml** by default uses a pre-built ACR image (`onlinestorecr.azurecr.io/...`). Uncomment the `build:` block to build locally.
