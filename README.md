# PrintTracker

![CI](https://github.com/YStuer/PrintTracker/actions/workflows/ci.yml/badge.svg)

A full-stack app to track 3D print jobs and filament stock. Plan a job by uploading a PrusaSlicer `.gcode` file, follow it from start to finish, and see how much filament and money each print costs.

Built with ASP.NET Core 10, EF Core, PostgreSQL and React + TypeScript, as a practice project for clean architecture, design patterns and automated testing.

![Job detail](docs/job-detail.png)

## Features

- **Filament stock**: spools with remaining weight and length, price per kg, and a low-stock warning below 100 g
- **G-code import**: upload a PrusaSlicer file and the job is planned with the slicer's estimated grams and print time
- **Job lifecycle**: plan, start, complete or fail a job; completing or failing consumes filament from the spool
- **Job history**: every action is recorded with a timestamp and details
- **Cost per print**: filament only, or filament plus electricity (based on the estimate until the job is done)
- **Material profiles**: nozzle and bed temperatures, density and tips per material
- **Monitoring**: structured logs in Seq, liveness and readiness health checks, a status light in the UI

## Quick start

Requires only [Docker Desktop](https://www.docker.com/products/docker-desktop/).

```bash
docker compose --profile app up -d --build
```

| What | URL |
| --- | --- |
| App | http://localhost:8080 |
| Logs (Seq) | http://localhost:5341 |

The API applies database migrations on startup. Stop everything with `docker compose --profile app down`; data stays in the `pgdata` volume.

## Development setup

Requires the .NET 10 SDK, Node 22+ and Docker Desktop.

```bash
# 1. Database and Seq only
docker compose up -d

# 2. Apply migrations
dotnet ef database update --project src/PrintTracker.Infrastructure --startup-project src/PrintTracker.Api

# 3. Run the API (https profile), e.g. from Visual Studio or:
dotnet run --project src/PrintTracker.Api --launch-profile https

# 4. Run the frontend (set the API port in frontend/vite.config.ts first)
cd frontend
npm install
npm run dev
```

The frontend runs on http://localhost:5173 and forwards `/api` and `/health` to the API through the Vite proxy, so no CORS setup is needed. `src/PrintTracker.Api/PrintTracker.Api.http` contains ready-made requests for every endpoint.

## Architecture

Four layers, with dependencies pointing inward. The domain knows nothing about the database or HTTP.

```mermaid
flowchart TD
    Api["<b>Api</b><br/>Controllers, exception handler, DI wiring"]
    App["<b>Application</b><br/>Interfaces, PrintJobService, cost strategies,<br/>commands, DTOs, event handlers"]
    Infra["<b>Infrastructure</b><br/>EF Core, repositories, Unit of Work,<br/>event dispatcher, G-code adapter"]
    Domain["<b>Domain</b><br/>Entities, business rules, domain events,<br/>material profiles"]

    Api --> App
    Api --> Infra
    Infra -- implements --> App
    App --> Domain
    Infra --> Domain
```

| Project | Responsibility |
| --- | --- |
| `PrintTracker.Domain` | Entities that guard their own rules (rich domain model), domain events, domain exceptions |
| `PrintTracker.Application` | Use cases and the contracts they need; no EF Core or ASP.NET references |
| `PrintTracker.Infrastructure` | Database access, event dispatching, the PrusaSlicer adapter |
| `PrintTracker.Api` | HTTP: controllers, ProblemDetails error handling, Serilog, health checks |
| `frontend` | React + TypeScript app (Vite, TanStack Query, React Router, Pico CSS) |
| `tests/PrintTracker.Tests` | Unit and integration tests |

## Design patterns

| Pattern | Where | Why |
| --- | --- | --- |
| Repository + Unit of Work | `IRepository<T>`, `IUnitOfWork` | Application code never sees EF Core; related changes save in one transaction |
| Strategy | `ICostStrategy` (filament, filament + electricity) | A new cost calculation is a new class, without editing existing code |
| Factory | `MaterialProfileFactory` | Callers ask for a material's profile without knowing the profile classes |
| Observer | Domain events (`FilamentRanLowEvent`) + handlers | A spool announces it ran low; handlers react without the entity knowing them |
| Facade | `PrintJobService` | One entry point for job flows; controllers only handle HTTP |
| Command | `StartPrintJobCommand`, `CompletePrintJobCommand`, `FailPrintJobCommand` | One flow runs every job action and records its history; a refused action records nothing |
| Adapter | `ISlicerEstimateReader` + `PrusaSlicerGcodeAdapter` | The app depends on its own interface, not on a slicer's file format |
| Builder | `FilamentBuilder`, `PrintJobBuilder` (tests) | Test data that shows only the value each test cares about |

## API

| Method | Route | Description |
| --- | --- | --- |
| GET, POST | `/api/filaments` | List or add spools |
| GET | `/api/filaments/{id}` | One spool |
| GET | `/api/filaments/{id}/profile` | Material profile and remaining length |
| GET, POST | `/api/printers` | List or add printers |
| GET | `/api/printers/{id}` | One printer |
| GET, POST | `/api/printjobs?status=` | List (optionally by status) or plan a job |
| POST | `/api/printjobs/import` | Plan a job from a `.gcode` upload |
| GET | `/api/printjobs/{id}` | One job |
| POST | `/api/printjobs/{id}/start` | Start a planned job |
| POST | `/api/printjobs/{id}/complete` | Complete and consume filament |
| POST | `/api/printjobs/{id}/fail` | Fail with a reason, optionally consume filament |
| GET | `/api/printjobs/{id}/cost?method=` | Cost: `filament` or `electricity` |
| GET | `/api/printjobs/{id}/history` | The job's history |
| GET | `/health/live`, `/health/ready` | Liveness and readiness (database) checks |

Errors use the ProblemDetails format: invalid input returns **400**, an action that isn't allowed in the current state returns **409**, an unknown ID returns **404**.

## Testing

```bash
dotnet test
```

Docker must be running: the integration tests start a throwaway PostgreSQL container with [Testcontainers](https://testcontainers.com/).

- **Unit tests** cover the domain rules (validation, every job status change, the low-stock event firing only when crossing the threshold) and the G-code adapter, including lines from a real PrusaSlicer file.
- **Integration tests** run the real API in memory (`WebApplicationFactory`) against a real database: filament consumption, status codes, cost rounding, history and G-code import.

CI runs the backend tests and a frontend lint, type check and build on every push.

## Design decisions

- **Rules live in the domain.** Entities have private setters and change only through methods that check the rules first. The frontend shows the result (for example `isLow`) instead of repeating rules.
- **Own exception types.** Business rules throw `DomainValidationException` (400) or `DomainRuleException` (409). Any other exception is a bug and returns a 500 without internal details.
- **Repository on top of EF Core is a trade-off.** `DbContext` already is a unit of work; the extra layer keeps the Application layer free of EF Core and easy to test.
- **Domain events are dispatched after saving**, so handlers never react to changes that weren't stored.
- **Times are stored in UTC** and converted to local time only in the UI.
