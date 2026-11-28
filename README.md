# OnlineStore.AuthService

## Build and test

```bash
dotnet restore OnlineStore.AuthService.sln
dotnet build OnlineStore.AuthService.sln --configuration Release --no-restore
dotnet test OnlineStore.AuthService.sln --configuration Release
```

## Test projects

- `tests/OnlineStore.AuthService.Core.UnitTests` (unit tests)
- `tests/OnlineStore.AuthService.Core.IntegrationTests` (integration tests with PostgreSQL Testcontainers)

## Test commands

```bash
dotnet test tests/OnlineStore.AuthService.Core.UnitTests/OnlineStore.AuthService.Core.UnitTests.csproj
dotnet test tests/OnlineStore.AuthService.Core.IntegrationTests/OnlineStore.AuthService.Core.IntegrationTests.csproj
dotnet test OnlineStore.AuthService.sln
```