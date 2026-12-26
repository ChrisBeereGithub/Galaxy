# Galaxy

A local-development scaffold for a React client, Next.js backend for frontend (BFF), four ASP.NET Core services, one SQL Server database and a Sanity headless CMS. Aspire orchestrates the main application processes and their dependencies; the Sanity Studio and its example web app run separately.

## Architecture

```text
React / Vite frontend
  -> local YARP gateway (/api/*)
    -> Next.js BFF
      -> Location API  -> Galaxy database: location schema
      -> Booking API   -> Galaxy database: booking schema
      -> Showtime API    -> Galaxy database: showtime schema
      -> Fulfilment API -> Galaxy database: fulfilment schema

Booking API <-> Service Bus emulator: booking-checkout queue
-> dedicated emulator SQL Server container

Sanity Studio -> Sanity Content Lake <- Sanity example web app
```

Aspire starts the frontend, gateway, BFF, APIs and Service Bus emulator. The four APIs share an external SQL Server database but have separate logins, EF Core contexts, schemas and migration histories. The database and baseline schemas must already exist; migrations can create schemas for later changes. The emulator's SQL Server container is separate from the application database.

The frontend currently calls `GET /api/status`; the BFF aggregates each API's `/status` response. The Booking API also exposes a development-only reservation and checkout simulation: checkout saves an outbox entry and immediately attempts publication to the session-enabled queue, readiness checks fulfillment, and capture confirmation completes the booking's queued messages. The BFF booking routes and payment-provider webhook are not implemented. See [Simulated reservation and checkout](#simulated-reservation-and-checkout) for the sequence and its limitations.

The intended flow is for the BFF to call the Fulfilment API for a booking after successful payment confirmation. The Fulfilment API exposes a development-only email endpoint, but it does not issue tickets or check bookings and the BFF handoff is not implemented. The checkout simulation can return `CAPTURE_REVIEW` rather than a confirmed booking, so a successful HTTP response alone is not evidence that a booking is ready for fulfilment. A real integration will need verified payment confirmation, authentication, idempotency and reliable retries.

Sanity Studio and the separate example web app use Sanity Content Lake directly and run outside the main Aspire stack. The intended BFF integration with Sanity is not yet implemented.

The local gateway is a YARP reverse proxy, **not** Azure API Management (APIM). An APIM self-hosted gateway requires an Azure APIM instance. No Azure resources, APIM policies, authentication, authorization, TLS termination, or production deployment are provisioned here. The Vite proxy is for local development only; production hosting must provide same-origin `/api` routing to APIM. Do not expose this development configuration publicly.

### TypeScript aliases

The BFF and `apps/shared` extend `apps/tsconfig.base.json`, where `@/` points to `apps`. Modules can use paths such as `@/shared/domain-models/location/cinema.types` and `@/bff/app/lib/constants`. Other consumers must configure the same alias in their TypeScript configuration and bundler when importing shared modules. TypeScript paths alone do not rewrite runtime imports. The Sanity projects retain their own configurations and aliases.

### Location API TypeScript contracts

The manually maintained Location API types live in `apps/shared/domain-models/location`; each module colocates its model with the related request, response, patch and filter types. The C# contracts in `src/Galaxy.LocationApi/Contracts` are the source of truth: update and review the TypeScript types when those contracts or JSON serialization settings change. The shared `PagedResult` mirrors the service's paged response.

Run `npm test --prefix apps\bff` to type-check the models and run the BFF tests. These checks do not automatically detect C# contract drift, validate JSON at runtime, or encode all C# validation rules.

## Prerequisites

- .NET 10 SDK or a newer SDK that can target .NET 10; .NET 10 runtime.
- Node.js 22.12+ (or a newer supported release) and npm. Check the current Node requirements of Next.js and Vite before upgrading.
- Docker Desktop running Linux containers for the Service Bus emulator and its dedicated SQL Server container. Running the AppHost accepts the [Service Bus emulator license](https://github.com/Azure/azure-service-bus-emulator-installer/blob/main/EMULATOR_EULA.txt) and [SQL Server Linux license](https://go.microsoft.com/fwlink/?LinkId=746388). Ensure Docker has sufficient memory and disk space for both containers.
- A separate running SQL Server with a `Galaxy` database and `location`, `booking`, `showtime` and `fulfilment` schemas, including the existing `fulfilment.Customers` table. The configured service logins need access and migration permissions for their schemas. See the [fulfilment rebaseline](#fulfilment-rebaseline) before upgrading a database that still uses the legacy `customer` schema.

## Run locally

Configure the four connection strings in the AppHost's .NET user-secrets store. Substitute your own connection strings, including credentials; never commit them to the repository. SQL Server must allow SQL authentication if using SQL logins. For example:

```powershell
dotnet user-secrets set "ConnectionStrings:GalaxyLocation" "<location connection string>" --project src\Galaxy.AppHost\Galaxy.AppHost.csproj
dotnet user-secrets set "ConnectionStrings:GalaxyBooking" "<booking connection string>" --project src\Galaxy.AppHost\Galaxy.AppHost.csproj
dotnet user-secrets set "ConnectionStrings:GalaxyShowtime" "<showtime connection string>" --project src\Galaxy.AppHost\Galaxy.AppHost.csproj
dotnet user-secrets set "ConnectionStrings:GalaxyCustomer" "<customer connection string>" --project src\Galaxy.AppHost\Galaxy.AppHost.csproj
```

The connection strings must specify `Database=Galaxy` and the appropriate service credentials. The Fulfilment API retains the `GalaxyCustomer` connection-string key so existing AppHost secrets continue to work. User secrets are local to the current user and are not an encrypted production secret store. For direct execution of an individual API without Aspire, supply its connection string as `ConnectionStrings__Galaxy`; a separately run BFF uses `FULFILMENT_API_URL` for the fulfilment service.

To send email using [Brevo SMTP](https://help.brevo.com/hc/en-us/articles/7924908994450-Send-transactional-emails-using-Brevo-SMTP), configure the **Fulfilment API's** user-secrets store (separate from the AppHost's store). Enable transactional sending and use a sender verified with Brevo. Set the SMTP server, sender and login as follows:

```powershell
dotnet user-secrets set "Smtp:Host" "smtp-relay.brevo.com" --project src\Galaxy.FulfilmentApi\Galaxy.FulfilmentApi.csproj
dotnet user-secrets set "Smtp:From" "<verified sender email>" --project src\Galaxy.FulfilmentApi\Galaxy.FulfilmentApi.csproj
dotnet user-secrets set "Smtp:Username" "<Brevo SMTP login>" --project src\Galaxy.FulfilmentApi\Galaxy.FulfilmentApi.csproj
```

Add the Brevo **SMTP key** as `Smtp:Password` in the Fulfilment API's user secrets; do not commit it, share it, or put it in shell command history. The Fulfilment API loads its user secrets in Development, both directly and when launched by Aspire. Restart it after changing the settings. Port 587, STARTTLS and a 30-second timeout are the defaults; `Smtp:Port`, `Smtp:EnableSsl` and `Smtp:TimeoutSeconds` can be set to override them. `Smtp:Username` and `Smtp:Password` must be supplied together; authentication requires TLS. For an unauthenticated local test server only, set `Smtp:EnableSsl` to `false`. Implicit TLS on port 465 is not supported. User secrets are not encrypted; use an appropriate secret store outside local development. Brevo can send to real recipients: use only intended test recipients and content.

In Development, the BFF can call the Fulfilment API directly at `POST /fulfilment/email` with JSON such as `{"customerId":"2a88f814-86a7-42d2-9922-d8b9b80cb53a","subject":"Booking confirmation","body":"Your booking is confirmed."}`. The customer must already exist; the API looks up its email address and returns 404 if the customer is missing. A 204 means the SMTP server accepted the message, not that it was delivered. Invalid requests return 400; SMTP failures or timeouts return 503 and the message may already have been accepted, so retries can send duplicates. The endpoint returns 404 for valid requests outside Development. It is unauthenticated, accepts arbitrary content, and must not be exposed publicly. It does not validate payment, create tickets, provide delivery guarantees or implement idempotency. The BFF does not call it yet.

From the repository root:

```powershell
npm ci --prefix apps\frontend
npm ci --prefix apps\bff
dotnet run --project src\Galaxy.AppHost\Galaxy.AppHost.csproj
```

Open the dashboard URL printed by the AppHost, then open the frontend resource endpoint. Wait for all four APIs to start. The page shows each service's database connectivity. Each API's endpoint link in the Aspire dashboard opens its Swagger UI at `/swagger`, with its OpenAPI document at `/swagger/v1/swagger.json`. Swagger is available only in the Development environment and supports interactive API calls that may change data. Stop the AppHost with Ctrl+C. In Visual Studio, open `Galaxy.sln`, select `Galaxy.AppHost` as the startup project and run it after installing the npm dependencies. Aspire does not start or provision the external application SQL Server.

### Service Bus emulator

Aspire starts the Service Bus emulator and a dedicated SQL Server container, configures the session-enabled `booking-checkout` queue and the `payment-captured` topic with a `fulfilment` subscription, and waits for emulator health before starting BookingApi and FulfilmentApi. Both containers use a persistent lifetime: they remain running after the AppHost stops and Aspire reuses them on later runs when their configuration is unchanged. The first run, a Docker restart, or a container recreation can still incur startup overhead. Stop them in Docker Desktop when they are no longer needed. The emulator SQL container is independent of the SQL Server hosting `Galaxy`; the API connection strings remain unchanged. Aspire generates the emulator SQL password and saves it and the allocated ports in the AppHost user-secrets store for reuse. Run the AppHost in the Development environment so those settings are loaded; the supplied launch profile does this. The former `Parameters:servicebus-sql-server` and `Parameters:servicebus-sql-password` user secrets are no longer used and can be removed from the AppHost user-secrets store.

Both APIs use `ConnectionStrings:sbemulatorns`, supplied by Aspire; for direct execution, set `ConnectionStrings__sbemulatorns` to an emulator connection string or an Azure Service Bus fully qualified namespace. The queue must have sessions enabled, and the topic and subscription must already exist. The changed emulator configuration may recreate the existing container and discard queued messages. The emulator does not persist messages across container restarts and limits message time to live; it is not durable storage. For Azure use managed identity and appropriate Service Bus data-plane roles rather than emulator credentials.

### Simulated reservation and checkout

The Booking API provides a **Development-only simulation**. It accepts caller-supplied seat IDs and prices without validating the showtime, screen, customer, availability outside the booking database, or price; it does not contact a payment provider or move money. Do not use it for real reservations or payments. The application has no authentication and must not be exposed publicly.

Booking IDs are now GUIDs across booking routes, tables, queue sessions and fulfilment. This is a breaking cutover for a **fresh development database and fresh Service Bus namespace only**: the migration refuses to proceed if the booking or fulfilment booking tables contain rows. The pre-existing `booking.Bookings` table must have a primary key on `BookingId`; its constraint name can differ from the EF convention. It cannot detect old broker messages; operators must use a fresh namespace and must not mix old and new application versions. It does not migrate historical data, old clients or queued messages. Back up and review the database and migration scripts before startup, where migrations run automatically. Generate a new GUID for every seeded booking in every environment; cloning an already-seeded database also clones its GUIDs and cannot guarantee uniqueness.

The intended sequence is **reserve -> authorize and save an outbox message -> publish to the queue -> check fulfillment -> capture externally -> confirm capture and complete the queue message**. A background publisher retries pending outbox messages; a separate worker expires old reservations.

1. `POST /reservations` with, for example, `{"customerId":"2a88f814-86a7-42d2-9922-d8b9b80cb53a","showtimeId":"d721699f-194c-4c3b-a1ec-d2e5a89a0a13","seats":[{"seatId":"A1","ticketCategory":"ADULT","price":12.50}]}`. Customer and showtime IDs are GUIDs across the APIs. Apply the GUID migrations and restart all peer services before attempting captured-payment enrichment. A successful response contains the `bookingId` and a five-minute expiry. The unique showtime/seat index prevents overlapping holds; conflicting requests return 409. Expired simulation reservations are released by the worker and can also be reclaimed by a later reservation request.
2. `POST /bookings/{bookingId}/checkout` with `{"outcome":"success"}` to simulate authorization in GBP. The API atomically records `AUTHORIZED` and a pending SQL outbox entry, then immediately attempts queue publication before returning 202. Broker failures are retried in the background with exponential backoff; the client need not resubmit checkout. The send has a 30-second timeout, so a slow broker can delay the response. A concurrent publisher may claim the entry first. Use `authorization_declined` to simulate a decline (no outbox entry is created). The former `capture_failed` outcome is no longer accepted because capture is external to this API.
3. Call `GET /bookings/{bookingId}/checkout/readiness` to check fulfillment directly. For example, a ready booking returns `{"bookingId":"b88c9f49-b36c-4235-a9a5-39004dd491ca","status":"AUTHORIZED","readyToCapture":true,"expiresAt":"2026-01-01T12:05:00"}`; a missing checkout returns 404. Readiness requires an authorized payment with publication recorded in the database and an unexpired hold whose booking, seats, categories, prices and total still match the reservation. This read does not check the broker, change the payment or booking, or remove the message. It is a point-in-time check and cannot guarantee fulfillment throughout an external capture.
4. After capture is confirmed externally, `POST /bookings/{bookingId}/checkout/capture-confirmation` with no body records the simulated confirmation. If the payment is authorized, publication was recorded and the reservation remains fulfillable, the payment becomes `CAPTURED`, booking and seats are confirmed, and the API completes the booking's queue messages. If confirmation is late, unexpected or the reservation is no longer fulfillable, the payment becomes `CAPTURE_REVIEW` for reconciliation and the API does not complete the message. A missing reservation or payment returns 409. If queue completion fails, the API returns 503; capture may already be recorded, so retry confirmation. `GET /bookings/{bookingId}/checkout` returns current payment status. Generic booking updates and deletion reject managed reservations.

The API does not initiate capture or verify a provider webhook. The BFF webhook and provider integration are not implemented; confirmation is an unauthenticated development-only simulation and must not be exposed publicly. Confirmation independently rechecks authorization and fulfillment, even if readiness was never requested. The outbox migration schedules existing authorized, `READY_FOR_CAPTURE` and `CAPTURE_PENDING` payments without recorded queue publication; neither legacy status proves capture. The publisher checks eligibility before sending, but the hold can expire during a send. SQL and Service Bus changes are not atomic: a failed or interrupted publication can result in duplicate messages, and a settlement or database failure may require manual reconciliation. Messages lost on emulator restart or expiration after recorded publication are not automatically republished. This is not a production payment workflow: real payments require an actual payment provider, trusted pricing and seat validation, authentication, provider-level idempotency and reconciliation, and durable messaging. The `/status` endpoint checks the application database, not Service Bus. See the [Booking API component documentation](src/Galaxy.BookingApi/README.md), [emulator documentation](https://learn.microsoft.com/en-us/azure/service-bus-messaging/overview-emulator), and [Aspire Service Bus integration](https://aspire.dev/integrations/cloud/azure/azure-service-bus/azure-service-bus-host/).

### Captured-payment fulfilment simulation

The checkout queue contains authorization messages, not captured payments. Successful confirmation atomically saves a booking and seat draft to `booking.PaymentCapturedOutboxMessages`. New reservations receive a `BK-XXXX-XXXX` reference with eight random Crockford Base32 characters; the unique database constraint enforces uniqueness and collisions are retried. References are identifiers, not access credentials. After capture, the leased publisher resolves the customer's email and optional name, film title, screening times and format, and cinema and screen descriptions through the Fulfilment, Showtime and Location APIs. It retries missing or unavailable details rather than publishing an incomplete event. It freezes the enriched JSON before sending, so retries use the same event ID and payload. The `payment-captured.v2` event and fulfilment record contain the booking GUID, reference, booking and capture times, customer contact, screening and cinema descriptions, and seat categories and prices, not customer or showtime foreign keys. The reference is also stored in `fulfilment.Booking.BookingReference`; its migration backfills existing records from their stored event payloads and stops if a payload or reference is invalid. The simulated payment ID is not a provider reference. Descriptions reflect source data when enrichment succeeds, which may be later than capture; independently changing source data is not a transactional snapshot. Publication is independent of queue settlement, so an event can arrive even if queue completion must be retried. Already-captured payments are not backfilled.

Aspire supplies the Booking API's `Services:FulfilmentApi`, `Services:ShowtimeApi` and `Services:LocationApi` endpoint URLs; configure them explicitly for direct execution. Each must be an absolute HTTP(S) base URL. Missing configuration or unavailable records leave the outbox pending and are logged for retry. The event, outbox and fulfilment record contain customer contact information: restrict broker and database access, apply retention and secure transport, and do not use this unauthenticated simulation for production.

Stop old service versions and apply the Booking and Fulfilment reference migrations before enabling new reservations or the subscriber. Older eight-character references remain supported. The Booking migration preserves the existing reference uniqueness constraint or index; it stops for review if that rule differs or a reference check constraint exists. The Fulfilment migration backfills stored references and stops on invalid historical payloads. Migrations run at startup; back up and review the database first.

The Development-only subscriber receives with PeekLock and stores the original JSON and event ID in `fulfilment.Booking` before processing. It records barcode and email stub completion separately, resumes incomplete stored work after restart, and completes the subscription message only after both stubs succeed. The stubs **do not generate a barcode or send an email**. The table columns explicitly identify them as stub results.

Delivery is at least once: publication or settlement failures can cause duplicates, which the stored event ID and booking record deduplicate. Locks expire and automatic renewal is bounded; retries may eventually reach the subscription dead-letter queue, which needs monitoring and manual replay. The pending-work worker can resume persisted records even after a message is dead-lettered, but does not settle dead-lettered messages. A published topic message lost by the emulator is not automatically republished. SQL does not make an external barcode service or SMTP exactly-once; before replacing the stubs, implement provider idempotency, durable retries and reconciliation, and avoid holding SQL transactions across network calls. These workers and the capture flow are Development-only and are not production payment or fulfilment processing.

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

Each API has a baseline migration and model snapshot for an **already provisioned** database. A baseline checks that its tables exist, but does not create them or validate their columns, indexes, constraints or data. It cannot provision a new database. Pending migrations are applied automatically when each API starts. Before recording a baseline or later migration in any environment, independently verify that its schema matches the intended model and back up the database. EF creates and writes the schema-specific `__EFMigrationsHistory` table when the migration is applied. The configured runtime login therefore needs schema DDL and migration-history permissions.

Restore the local EF tool with `dotnet tool restore`. Design-time factories read `ConnectionStrings__Galaxy` from the environment, rather than automatically using the AppHost's user secrets. For example, with a suitably privileged connection configured for the current shell, inspect the booking baseline script and model status:

```powershell
$env:ConnectionStrings__Galaxy = '<booking migration connection string>'
dotnet ef migrations script --project src\Galaxy.BookingApi --context BookingDbContext
dotnet ef migrations has-pending-model-changes --project src\Galaxy.BookingApi --context BookingDbContext
```

To record **only** the reviewed booking baseline manually, use `dotnet ef database update InitialBaseline --project src\Galaxy.BookingApi --context BookingDbContext`. For other projects use their own credentials, contexts and baseline names; follow the separate Fulfilment steps below. This changes the migration history; normally application startup applies pending migrations automatically. Clear the shell variable afterward with `Remove-Item Env:\ConnectionStrings__Galaxy`. Create later migrations with `dotnet ef migrations add <Name> --project src\Galaxy.BookingApi --context BookingDbContext` and review their generated SQL before applying or deploying them.

### Fulfilment rebaseline

The Fulfilment API uses `fulfilment.__EFMigrationsHistory` and the `20261224153700_InitialFulfilmentBaseline` migration. This baseline requires an existing `fulfilment.Customers` table; it checks only that the table exists and does not create, rename or transfer it.

Before applying it to a database using the old `customer` schema, stop the API and back up the database. Inspect the customer tables and both schemas' migration histories, and verify that `fulfilment.Customers` matches `FulfilmentDbContext`, including columns, computed values, keys, constraints, indexes and data. If the table remains under `customer` or multiple customer tables exist, review dependencies and resolve the schema and data differences before recording the baseline; the application does not move them automatically.

With the API stopped and `ConnectionStrings__Galaxy` set to the Fulfilment database, run `dotnet ef database update 20261224153700_InitialFulfilmentBaseline --project src\Galaxy.FulfilmentApi --context FulfilmentDbContext`. Verify the new ID is recorded in `fulfilment.__EFMigrationsHistory` and the data is intact. Remove any legacy history table only after confirming its ownership and the new baseline; do not drop the old schema without checking for other needed objects. Restart the API and verify startup.

`NormalizedEmail` is SQL-computed; the cinema geography `Coordinates` column and its spatial index are deliberately not mapped. The Location GUID migration preserves the existing `SIX_Cinemas_Coordinates` spatial index with its expected geography auto-grid configuration, or stops for manual review if its configuration differs. JSON columns use SQL Server's native `json` type. The existing `UpdatedAt` columns have insert defaults but no update triggers; applications must set them on updates unless a separate database mechanism is added. Several database uniqueness rules are SQL unique constraints whereas the supplied EF model describes unique indexes; the Showtime GUID migration adds the previously absent pricing ticket-zone index. Review and adjust future migrations involving these objects, the unmapped spatial column, or other database-only objects manually. Schema and migration history locations are fixed in the contexts and configuration.

## REST endpoints

The general aggregate APIs expose `GET`, `POST`, `PUT`, `PATCH` and `DELETE` endpoints. Their services access EF Core contexts directly for projections, filters and request mappings. The Location API has dedicated service interfaces and implementations for locations, cinemas, screens and seat matrix templates, and each controller injects its corresponding service directly. The Showtime API follows the same pattern for films, showtimes and ticket zones. Both register a schema-wide domain service for cross-entity operations; these services currently have no operations. The Booking API has dedicated booking, reservation and checkout entity services, with a schema-wide service that combines booking, reservation and checkout details for one booking. Controllers are standalone (`ControllerBase`, no shared base class) so each can use its own read or write strategy. General REST controllers implement `IRestController<TKey, TDto, TFilter, TCreate, TUpdate, TPatch>` (in `Galaxy.ServiceDefaults\Interfaces`) so tests can depend on or mock the contract; routing and validation attributes stay on the implementing methods. `IRestController` combines `IReadController` and the single-verb interfaces in `Galaxy.ServiceDefaults\Writes\Controller` (`ICreateController`, `IUpdateController`, `IPatchController`, `IDeleteController`), which a controller can implement individually if it supports only some verbs. Reservation and checkout use the separate development-only endpoints described above.

| Verb and route | Behaviour |
| --- | --- |
| `GET /{resource}?page=1&pageSize=50` | Paged list ordered by key; `pageSize` 1-100, `page` 1-100000. Accepts the filters below; `totalCount` reflects the filtered set. |
| `GET /{resource}/{id}` | Single item; 404 if absent. |
| `GET /{resource}/batch?ids=1&ids=2` | Up to 100 supplied ids, including duplicates; duplicate and missing ids are omitted from the result. |
| `POST /{resource}` | Creates a row; 201 with a `Location` header and the created DTO. |
| `PUT /{resource}/{id}` | Replaces all mutable fields; 404 if absent. |
| `PATCH /{resource}/{id}` | Partial update: omitted or `null` fields are left unchanged (a field cannot be set to `null` through `PATCH`; use `PUT`); 404 if absent. |
| `DELETE /{resource}/{id}` | 204 on success; 404 if absent. |

The `bookings` resource has no generic `POST /bookings` endpoint; managed bookings are created through the development-only reservation flow. Generic updates and deletion reject managed bookings.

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

For example `GET /bookings?customerIds=2a88f814-86a7-42d2-9922-d8b9b80cb53a&status=CONFIRMED`. `seat-matrix-templates` has no filters. Filters are local to each service: they select by the stored id, never by another service's data.

Resources: LocationApi `locations`, `cinemas`, `screens`, `seat-matrix-templates`; ShowtimeApi `films`, `showtimes` (with ticket-zone pricing), `ticket-zones`; BookingApi `bookings` (with seats); FulfilmentApi `customers`. Domain IDs and references use GUIDs; customer and ticket-zone creation generate their IDs. The Location and Showtime GUID migrations each require their respective tables to be empty. The Fulfilment GUID migration requires empty `fulfilment.Customers` and `fulfilment.Booking` tables and a fresh Service Bus namespace; it preserves the normalized-email uniqueness rule. These migrations cannot be reversed without separate migrations. Invalid paging or batch arguments return a 400 problem response. Request bodies are validated with data annotations (400 on failure, including malformed JSON for the `json` columns). Unique-key, foreign-key and check-constraint violations return a 409 problem response, so duplicates and deleting rows that are still referenced are conflicts. Child collections (showtime ticket-zone pricing, booking seats) are read-only through their parent. Cross-service references (such as a booking's `customerId` or `showtimeId`) are not checked, because each service owns its own schema. These endpoints have no authentication yet and the customer endpoints expose personal data, so do not expose them publicly.

## Next steps

Implement the BFF's Sanity content integration, add API contracts and domain behavior, automated integration tests against SQL Server, observability, and authentication/authorization. Provision and configure APIM and secure hosting separately; the local proxy does not emulate APIM policies. Use managed identity and least-privilege database access for Azure deployments where applicable.

References: [Aspire AppHost](https://aspire.dev/get-started/app-host/), [SQL Server integration](https://aspire.dev/integrations/databases/sql-server/sql-server-host/), [JavaScript integration](https://aspire.dev/integrations/frameworks/javascript/), [APIM self-hosted gateway](https://learn.microsoft.com/en-us/azure/api-management/self-hosted-gateway-overview).
