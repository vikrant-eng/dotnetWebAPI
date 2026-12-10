# MyApplication ASP.NET Core Web API

A .NET 10 Web API starter that demonstrates Clean Architecture with Dapper and PostgreSQL. The implemented sample module is `Users`; it supports create, read, update, delete, filtering, pagination, sorting, validation, JWT authorization, structured logs, and consistent API responses. It does not use Entity Framework Core.

## Structure and request flow

```text
src/
  MyApplication.API/             Controllers, HTTP concerns, JWT, middleware, Swagger
  MyApplication.Application/     Use cases, DTOs, validation, repository/service contracts
  MyApplication.Domain/          User entity and domain exceptions
  MyApplication.Infrastructure/  PostgreSQL connection factory, Dapper service, repositories
tests/
  MyApplication.UnitTests/       Application validation and DI tests
  MyApplication.IntegrationTests/ API integration tests and opt-in PostgreSQL repository test
database/                         Ordered, version-controlled PostgreSQL SQL scripts
```

The user request moves through `UsersController → IUserService → IUserRepository → IDapperService → IDbConnectionFactory → NpgsqlConnection → PostgreSQL`. Controllers contain HTTP mapping and parameter checks; SQL lives in `UserRepository`. Each non-transactional Dapper operation opens and disposes a pooled Npgsql connection. `ExecuteInTransactionAsync` offers a shared connection and transaction for multi-command operations; exceptions trigger rollback. All Dapper commands accept parameters and cancellation tokens.

## Dependencies

- API: ASP.NET Core 10, JWT bearer authentication, Swashbuckle, Serilog.
- Application: FluentValidation.
- Infrastructure: Dapper and Npgsql.
- Tests: xUnit and ASP.NET Core `WebApplicationFactory`.

## Create and start

The checked-in solution and projects were created with the following commands (requires the .NET 10 SDK):

```powershell
dotnet new sln --name MyApplication --format sln
dotnet new webapi --use-controllers -n MyApplication.API -o src/MyApplication.API --framework net10.0
dotnet new classlib -n MyApplication.Domain -o src/MyApplication.Domain --framework net10.0
dotnet new classlib -n MyApplication.Application -o src/MyApplication.Application --framework net10.0
dotnet new classlib -n MyApplication.Infrastructure -o src/MyApplication.Infrastructure --framework net10.0
dotnet new xunit -n MyApplication.UnitTests -o tests/MyApplication.UnitTests --framework net10.0
dotnet new xunit -n MyApplication.IntegrationTests -o tests/MyApplication.IntegrationTests --framework net10.0
```

Create a PostgreSQL database, then run the initial schema script:

```powershell
createdb -h localhost -U postgres myapplication
psql -h localhost -U postgres -d myapplication -f database/001_create_users.sql
```

Set runtime secrets in the process environment or a secret manager. The repository contains empty placeholders only:

```powershell
$env:ConnectionStrings__Default = 'Host=localhost;Port=5432;Database=myapplication;Username=postgres;Password=<your-password>'
$env:Jwt__SigningKey = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
$env:BootstrapAuth__Username = 'admin'
$env:BootstrapAuth__Password = '<a-long-unique-password>'
dotnet run --project src/MyApplication.API
```

The API refuses to start when the JWT signing key is absent or shorter than 32 UTF-8 bytes. Do not commit runtime credentials. For production, supply the signing key and bootstrap credentials from a managed secret store and replace the bootstrap-token mechanism with your identity provider or persistent user/password flow. The included bootstrap login is a deployment starter, not a multi-user identity system; it issues the `Admin` role to the configured bootstrap account.

## API examples

Swagger UI is available at `/swagger` in Development. Obtain a JWT:

```http
POST /api/auth/token
Content-Type: application/json

{"username":"admin","password":"<a-long-unique-password>"}
```

Successful response (`200`):

```json
{"success":true,"message":"Success","data":{"accessToken":"<jwt>","expiresAtUtc":"2026-12-10T12:00:00Z","tokenType":"Bearer"},"errors":null}
```

Use the returned token for all `/api/users` routes:

```http
GET /api/users?page=1&pageSize=20&search=ada&sortBy=name&descending=false
Authorization: Bearer <jwt>
```

```http
POST /api/users
Authorization: Bearer <jwt>
Content-Type: application/json

{"name":"Ada Lovelace","email":"ada@example.com"}
```

`GET /api/users/{id}`, `PUT /api/users/{id}` with the same name/email fields, and `DELETE /api/users/{id}` complete CRUD. Page size is limited to 100. Sort fields are allow-listed (`name`, `email`, `createdAt`) before they enter SQL; values remain parameterized. Email duplicates return `409`; validation returns `400`; missing users return `404`; protected requests without a valid token return `401`. Error bodies follow the `ApiResponse<T>` shape and internal exception messages are not exposed. Each response includes an `X-Correlation-ID` header.

## Configuration

Configuration uses standard ASP.NET Core providers. Environment variable names use double underscores for nesting:

- `ConnectionStrings__Default`
- `Jwt__Issuer`, `Jwt__Audience`, `Jwt__SigningKey`, `Jwt__ExpirationMinutes`
- `BootstrapAuth__Username`, `BootstrapAuth__Password`
- `Cors__AllowedOrigins__0`, `Cors__AllowedOrigins__1`, etc.

Development CORS origins default to localhost port 3000. Set explicit allowed origins for your deployment. Swagger is exposed only in Development. Rate limiting allows up to 120 requests per minute per remote IP. Npgsql connection pooling is enabled through its normal connection-string defaults.

## Tests

Run the xUnit suite with `dotnet test MyApplication.sln`. The PostgreSQL repository test is opt-in: set `POSTGRES_TEST_CONNECTION` and apply `database/001_create_users.sql` first. API integration tests exercise health, correlation IDs, and authentication without requiring a database.

## Adding a module

Add domain entities/exceptions in Domain; contracts, DTOs, validators, and use cases in Application; SQL repository implementations in Infrastructure; controllers and API response mapping in API. Register application and infrastructure services in their respective `AddApplication` and `AddInfrastructure` methods. Do not add Dapper calls or SQL to controllers or application services.
