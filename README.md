# جيران | Giran

Building management for Egyptian apartment buildings (عمارات). The building manager (أمين الصندوق / اتحاد الشاغلين) tracks monthly dues, expenses, maintenance requests and announcements in one place, and every resident can see where the money goes.

Built as a full-stack .NET + Angular project: Clean Architecture API, SQL Server, JWT auth, Angular 17 Arabic RTL UI, Docker and CI.

## Live demo

https://ahmedorten.github.io/giran/

The hosted demo is the Angular app running against captured sample data in the browser (static hosting, no backend). Log in with `manager@giran.app` / `Manager@12345`. Everything is interactive (generate dues, record payments, add or delete expenses and announcements, open and move maintenance tickets) but changes live in the open tab only and reset on reload. The real API (Giran.Api) runs locally or with docker compose. Build the demo with `npx ng build --configuration demo`.

## Screenshots

| Dashboard | Maintenance board |
|---|---|
| ![Dashboard](docs/screenshots/02-dashboard.png) | ![Maintenance](docs/screenshots/05-maintenance.png) |
| Dues | Monthly statement |
| ![Dues](docs/screenshots/03-dues.png) | ![Statement](docs/screenshots/07-statement.png) |
| Expenses | Announcements |
| ![Expenses](docs/screenshots/04-expenses.png) | ![Announcements](docs/screenshots/06-announcements.png) |
| Add expense form | Record a payment |
| ![Add expense](docs/screenshots/08-add-expense-form.png) | ![Payment](docs/screenshots/09-record-payment.png) |
| Residents and units | |
| ![Residents](docs/screenshots/10-residents.png) | |

## Features

- Buildings, units and residents, with a join code so neighbours can join their building
- Monthly dues generation per unit, payments (cash, bank transfer, Vodafone Cash, InstaPay, cheque), paid/partial/overdue status
- Expense log by category (cleaning, security, elevator, utilities, repairs...)
- Monthly statement: expected vs collected vs spent, collection rate, unpaid units, CSV export endpoint
- Maintenance requests with category, priority and status workflow (open, in progress, resolved)
- Pinned announcements
- Roles: Admin, Manager, Resident. Residents see their own dues; managers manage the building

## Stack

| Layer | Tech |
|---|---|
| API | C#, ASP.NET Core 8 Web API, FluentValidation, Serilog, Swagger |
| Data | EF Core 8, SQL Server (in-memory provider for demo and tests) |
| Auth | ASP.NET Core Identity, JWT access tokens, refresh tokens |
| Web | Angular 17 (standalone components, signals, lazy routes), SCSS, RTL |
| Ops | Docker, docker-compose, GitHub Actions |
| Tests | xUnit unit tests (Finance, Building, Maintenance) and API integration tests |

## Architecture

```mermaid
flowchart LR
  Web[Angular 17 SPA] -->|JWT| Api[Giran.Api<br/>controllers + middleware]
  Api --> App[Giran.Application<br/>services, DTOs, validators]
  App --> Dom[Giran.Domain<br/>entities, enums]
  Infra[Giran.Infrastructure<br/>EF Core, Identity, files] --> App
  Api --> Infra
  Infra --> DB[(SQL Server)]
```

## Data model

```mermaid
erDiagram
  Building ||--o{ Unit : has
  Building ||--o{ Expense : spends
  Building ||--o{ MaintenanceRequest : receives
  Building ||--o{ Announcement : posts
  Unit ||--o{ Resident : houses
  Unit ||--o{ Due : owes
  Due ||--o{ Payment : "paid by"
  AppUser ||--o{ Resident : "linked to"
```

## Run it

Quick demo, no database needed (in-memory, seeded with an Arabic sample building):

```bash
cd src/Giran.Api
ASPNETCORE_URLS=http://localhost:5080 UseInMemoryDatabase=true dotnet run          # http://localhost:5080, /swagger
cd web && npm ci && npx ng serve --proxy-config proxy.conf.json
```

Full stack with SQL Server:

```bash
docker compose up --build   # web on :4200, api on :5080, sql server on :1433
```

Demo logins (seeded, development only):

| Role | Email | Password |
|---|---|---|
| Manager | manager@giran.app | Manager@12345 |
| Resident | resident@giran.app | Resident@12345 |
| Admin | admin@giran.app | Admin@12345 |

## Tests

```bash
dotnet test Giran.sln
```

## Notes

- The UI covers every flow the API exposes for day-to-day use: dues generation, payments, expenses, maintenance, announcements, residents and units, and the monthly statement. Adding units/residents and editing a building are still API-only (Swagger).
- Demo credentials and the dev signing key in `appsettings.json` are for local development only. Set `Jwt__Key` and the connection string from the environment in any real deployment.
