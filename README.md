# Galaxy

A local-development scaffold for a React client, Next.js backend for frontend (BFF), four ASP.NET Core services, one SQL Server database and a Sanity headless CMS. Aspire orchestrates the main application processes and their dependencies; the Sanity Studio and its example web app run separately.

## Architecture

```text
React / Vite -> local gateway -> Next.js BFF
-> C#.NET LocationApi  -> SQL Server Galaxy.location
-> C#.NET BookingApi   -> SQL Server Galaxy.booking
-> C#.NET ShowtimeApi  -> SQL Server Galaxy.showtime
-> C#.NET CustomerApi  -> SQL Server Galaxy.customer
-> Sanity.io       (planned; not yet implemented)

Sanity Studio -> Sanity Content Lake <- Sanity example web app (current)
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

Open the dashboard URL printed by the AppHost, then open the frontend resource endpoint. Wait for all four APIs to start. The page shows each service's database connectivity. Each API's endpoint link in the Aspire dashboard opens its Swagger UI at `/swagger`, with its OpenAPI document at `/swagger/v1/swagger.json`. Swagger is available only in the Development environment and supports interactive API calls that may change data. Stop the AppHost with Ctrl+C. In Visual Studio, open `Galaxy.sln`, select `Galaxy.AppHost` as the startup project and run it after installing the npm dependencies. Aspire does not start or provision the external SQL Server.

## Sanity CMS

Sanity provides editable content independently of the SQL-backed APIs. The standalone Studio is in `apps\cms\galaxy\studio` and the separate Next.js example is in `apps\cms\galaxy\web`. Both use Sanity project `ofgxlp7n` and its public `production` dataset. The [hosted Studio](https://galaxy-ofgxlp7n.sanity.studio/) and local Studio edit the same dataset: editors publish content there, while schema changes are made in the local Studio code and deployed to update the hosted Studio. Publishing content does not require redeploying the Studio or restarting the example web app.

The Studio defines `homePage` and `footer` singleton documents. The example web app currently queries their published content **directly from Sanity**, using GROQ queries in `web\src\sanity\queries.ts`, `next-sanity` and the Live Content integration. Its home page and footer demonstrate rendering that content; this example is separate from the React frontend and BFF. Public published-content reads do not need a token. The app uses caching, so content changes may not appear immediately; refresh the page if needed.

To run the Studio and example web app locally, install their dependencies and start each in a separate terminal from the repository root:

```powershell
npm ci --prefix apps\cms\galaxy\studio
npm run dev --prefix apps\cms\galaxy\studio
```

```powershell
npm ci --prefix apps\cms\galaxy\web
npm run dev --prefix apps\cms\galaxy\web
```

Open the URLs printed by the commands. Ensure the web app's origin is allowed in the Sanity project's CORS settings; `http://localhost:3000` has been configured for local development. If that port is in use, use another available port and allow its origin as needed. From the Studio directory, `npm run typegen` extracts the schema and regenerates the example web app's query types. After reviewing schema changes, `npm run deploy` from the Studio directory deploys the hosted Studio.

### Planned BFF integration

The intended application flow is React -> local gateway -> BFF -> Sanity. The BFF will use a server-side Sanity client to execute GROQ queries for the published content needed by the frontend and return frontend-oriented responses, optionally combining them with data from the APIs. Content routes, query contracts, caching and error handling still need to be implemented; the current BFF does **not** query Sanity. When adding them, keep any credentials for private or draft content on the server only, and use no token for public published-content reads.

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

## REST endpoints

Each API exposes `GET`, `POST`, `PUT`, `PATCH` and `DELETE` endpoints per aggregate, built on shared generics in `Galaxy.ServiceDefaults` (controller -> `IReadService`/`IWriteService` -> `IReadRepository`/`IWriteRepository` -> EF Core). A resource needs a DTO, a list filter record (`NoFilter` if none), a read repository that supplies the key property name, a projection and any filter logic (`ApplyFilter`), request and patch records, a write repository that maps requests onto the entity (`WriteRepository<...>`), a controller and DI registrations in the API's `Program.cs`. Controllers are standalone (`ControllerBase`, no shared base class) so each can use its own read or write strategy. Every controller implements `IRestController<TKey, TDto, TFilter, TCreate, TUpdate, TPatch>` (in `Galaxy.ServiceDefaults\Controller`) so tests can depend on or mock the contract; routing and validation attributes stay on the implementing methods. `IRestController` combines `IReadController` and the single-verb interfaces in `Galaxy.ServiceDefaults\Writes\Controller` (`ICreateController`, `IUpdateController`, `IPatchController`, `IDeleteController`), which a controller can implement individually if it supports only some verbs.

| Verb and route | Behaviour |
| --- | --- |
| `GET /{resource}?page=1&pageSize=50` | Paged list ordered by key; `pageSize` 1-100, `page` 1-100000. Accepts the filters below; `totalCount` reflects the filtered set. |
| `GET /{resource}/{id}` | Single item; 404 if absent. |
| `GET /{resource}/batch?ids=1&ids=2` | Up to 100 distinct ids; missing ids are omitted from the result. |
| `POST /{resource}` | Creates a row; 201 with a `Location` header and the created DTO. |
| `PUT /{resource}/{id}` | Replaces all mutable fields; 404 if absent. |
| `PATCH /{resource}/{id}` | Partial update: omitted or `null` fields are left unchanged (a field cannot be set to `null` through `PATCH`; use `PUT`); 404 if absent. |
| `DELETE /{resource}/{id}` | 204 on success; 404 if absent. |

List filters let a caller such as the BFF select related rows by foreign key instead of paging a whole collection. Filters combine with AND; omitted filters are ignored; id filters repeat and take up to 100 values.

| Resource | Filters |
| --- | --- |
| `locations` | `countryCode` |
| `cinemas` | `locationIds` |
| `screens` | `cinemaIds` |
| `films`, `ticket-zones` | `isActive` |
| `showtimes` | `filmIds`, `screenIds`, `status`, `startTimeFromUtc` (inclusive), `startTimeToUtc` (exclusive) |
| `bookings` | `customerIds`, `showtimeIds`, `status`, `bookingReference` |
| `customers` | `email` (exact, case-insensitive), `isGuest` |

For example `GET /bookings?customerIds=3&customerIds=4&status=CONFIRMED`. `seat-matrix-templates` has no filters. Filters are local to each service: they select by the stored id, never by another service's data.

Resources: LocationApi `locations`, `cinemas`, `screens`, `seat-matrix-templates`; ShowtimeApi `films`, `showtimes` (with ticket-zone pricing), `ticket-zones` (string ids); BookingApi `bookings` (with seats); CustomerApi `customers`. Invalid paging or batch arguments return a 400 problem response. Request bodies are validated with data annotations (400 on failure, including malformed JSON for the `json` columns). Unique-key, foreign-key and check-constraint violations return a 409 problem response, so duplicates and deleting rows that are still referenced are conflicts. Ticket zones take a client-supplied `ticketZoneId` on `POST` that cannot be changed afterwards. Child collections (showtime ticket-zone pricing, booking seats) are read-only through their parent. Cross-service references (such as a booking's `customerId` or `showtimeId`) are not checked, because each service owns its own schema. These endpoints have no authentication yet and the customer endpoints expose personal data, so do not expose them publicly.

## Next steps

Implement the BFF's Sanity content integration, add API contracts and domain behavior, automated integration tests against SQL Server, observability, and authentication/authorization. Provision and configure APIM and secure hosting separately; the local proxy does not emulate APIM policies. Use managed identity and least-privilege database access for Azure deployments where applicable.

References: [Aspire AppHost](https://aspire.dev/get-started/app-host/), [SQL Server integration](https://aspire.dev/integrations/databases/sql-server/sql-server-host/), [JavaScript integration](https://aspire.dev/integrations/frameworks/javascript/), [APIM self-hosted gateway](https://learn.microsoft.com/en-us/azure/api-management/self-hosted-gateway-overview).
