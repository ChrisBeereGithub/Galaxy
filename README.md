# Galaxy

A local-development scaffold for a React client, Next.js backend for frontend (BFF), four ASP.NET Core services and one SQL Server database. Aspire orchestrates the processes and their dependencies.

## Architecture

```text
React / Vite -> local gateway -> Next.js BFF 
-> LocationApi  -> Galaxy.location
-> BookingApi   -> Galaxy.booking
-> ShowtimeApi  -> Galaxy.showtime
-> CustomerApi  -> Galaxy.customer
```

The local gateway is a small YARP reverse proxy for `/api/*`, **not** Azure API Management (APIM). It allows development without an Azure subscription. An APIM self-hosted gateway requires an Azure APIM instance. No Azure resources, APIM policies, authentication, authorization, TLS termination, or production deployment are provisioned here. The Vite proxy is for local development only; production hosting must provide same-origin `/api` routing to APIM. Do not expose this development configuration publicly.

The client calls `GET /api/status`; the BFF aggregates `/status` from each API. This is a connectivity example, not a booking domain implementation. Each API has its own SQL login, EF Core context and fixed default schema. The database and schemas must already exist; the application does not create or alter them. Each service owns its mapped entities and migrations, with a separate EF migration history table in its schema.

## Prerequisites

- .NET 10 SDK or a newer SDK that can target .NET 10; .NET 10 runtime.
- Node.js 22.12+ (or a newer supported release) and npm. Check the current Node requirements of Next.js and Vite before upgrading.
- A running SQL Server with a `Galaxy` database and `location`, `booking`, `showtime` and `customer` schemas. The configured service logins need permission to connect to the database and access their own schemas. Docker is not required.

## Run locally

Configure the four connection strings in the AppHost's .NET user-secrets store. Substitute your own connection strings, including credentials; never commit them to the repository. SQL Server must allow SQL authentication if using SQL logins. For example:

```powershell
dotnet user-secrets set "ConnectionStrings:GalaxyLocation" "<location connection string>" --project src\Galaxy.AppHost\Galaxy.AppHost.csproj
dotnet user-secrets set "ConnectionStrings:GalaxyBooking" "<booking connection string>" --project src\Galaxy.AppHost\Galaxy.AppHost.csproj
dotnet user-secrets set "ConnectionStrings:GalaxyShowtime" "<showtime connection string>" --project src\Galaxy.AppHost\Galaxy.AppHost.csproj
dotnet user-secrets set "ConnectionStrings:GalaxyCustomer" "<customer connection string>" --project src\Galaxy.AppHost\Galaxy.AppHost.csproj
```

The connection strings must specify `Database=Galaxy` and the appropriate service credentials. User secrets are local to the current user and are not an encrypted production secret store. For direct execution of an individual API without Aspire, supply its connection string as `ConnectionStrings__Galaxy`.

From the repository root:

```powershell
npm ci --prefix apps\frontend
npm ci --prefix apps\bff
dotnet run --project src\Galaxy.AppHost\Galaxy.AppHost.csproj
```

Open the dashboard URL printed by the AppHost, then open the frontend resource endpoint. Wait for all four APIs to start. The page shows each service's database connectivity. Stop the AppHost with Ctrl+C. In Visual Studio, open `Galaxy.sln`, select `Galaxy.AppHost` as the startup project and run it after installing the npm dependencies. Aspire does not start or provision the external SQL Server.

## Validation

```powershell
dotnet build Galaxy.sln
npm test --prefix apps\bff
npm run build --prefix apps\frontend
npm run build --prefix apps\bff
```

The BFF test covers successful aggregation, a missing service URL and an upstream failure. A full integration smoke test requires the configured local SQL Server and all four working logins: start the stack and confirm that all four services are connected through the frontend. If a service cannot connect, inspect its resource logs and verify its login and database permissions. The status check tests connectivity only, not schema permissions.

## EF Core and migrations

Each API has an `InitialBaseline` migration and model snapshot for an **already provisioned** database. A baseline checks that its tables exist, but does not create them or validate their columns, indexes, constraints or data. It cannot provision a new database. Pending migrations are applied automatically when each API starts. Before recording a baseline or later migration in any environment, independently verify that its schema matches the intended model and back up the database. EF creates and writes the schema-specific `__EFMigrationsHistory` table when the migration is applied. The configured runtime login therefore needs schema DDL and migration-history permissions.

Restore the local EF tool with `dotnet tool restore`. Design-time factories read `ConnectionStrings__Galaxy` from the environment, rather than automatically using the AppHost's user secrets. For example, with a suitably privileged connection configured for the current shell, inspect the booking baseline script and model status:

```powershell
$env:ConnectionStrings__Galaxy = '<booking migration connection string>'
dotnet ef migrations script --project src\Galaxy.BookingApi --context BookingDbContext
dotnet ef migrations has-pending-model-changes --project src\Galaxy.BookingApi --context BookingDbContext
```

To record **only** the reviewed baseline manually, use `dotnet ef database update InitialBaseline --project src\Galaxy.BookingApi --context BookingDbContext`. Repeat for the other projects using their own credentials and contexts. This changes the migration history; normally application startup applies pending migrations automatically. Clear the shell variable afterward with `Remove-Item Env:\ConnectionStrings__Galaxy`. Create later migrations with `dotnet ef migrations add <Name> --project src\Galaxy.BookingApi --context BookingDbContext` and review their generated SQL before applying or deploying them.

`NormalizedEmail` is SQL-computed; the cinema geography `Coordinates` column and its spatial index are deliberately not mapped. JSON columns use SQL Server's native `json` type. The existing `UpdatedAt` columns have insert defaults but no update triggers; applications must set them on updates unless a separate database mechanism is added. Several database uniqueness rules are SQL unique constraints whereas the supplied EF model describes unique indexes; EF also conventionally models an index on pricing's ticket-zone foreign key that is absent in the existing database. Review and adjust future migrations involving these objects, the unmapped spatial column, or other database-only objects manually. Schema names are fixed in the contexts and migration history configuration; do not override the history schema independently of the model.

## Next steps

Add API contracts and domain behavior, automated integration tests against SQL Server, observability, and authentication/authorization. Provision and configure APIM and secure hosting separately; the local proxy does not emulate APIM policies. Use managed identity and least-privilege database access for Azure deployments where applicable.

References: [Aspire AppHost](https://aspire.dev/get-started/app-host/), [SQL Server integration](https://aspire.dev/integrations/databases/sql-server/sql-server-host/), [JavaScript integration](https://aspire.dev/integrations/frameworks/javascript/), [APIM self-hosted gateway](https://learn.microsoft.com/en-us/azure/api-management/self-hosted-gateway-overview).
