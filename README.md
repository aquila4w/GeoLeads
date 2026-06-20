# GeoLeads

A map-first lead management demo. Leads appear as markers on a satellite map; clicking a
marker opens a panel with the lead's details and a control to advance its status. It is
two apps talking over REST: an ASP.NET Core API and a Next.js front end.

## Features

- Map-first lead view built on free Esri World Imagery tiles (no API key, no billing).
- Click a marker to open lead details and move it through its status
  (New, Contacted, Qualified, Closed).
- Participants table with a details drawer.
- The API and the SPA are separate apps, so each can be deployed and scaled on its own.

## Tech stack

**Backend:** .NET 8, ASP.NET Core Web API, EF Core (SQLite), xUnit.
**Frontend:** Next.js 16, React 19, TypeScript, Fluent UI v9, Leaflet.

## Solution layout

| Project | What it is |
| --- | --- |
| `GeoLeads.API` | ASP.NET Core 8 Web API: resource controllers, thin services, and DTOs over EF Core. |
| `GeoLeads.Data` | EF Core data layer: entities, `AppDbContext`, and auto-seeding (`DbInitializer`). |
| `GeoLeads.Tests` | xUnit unit and integration tests for services and HTTP endpoints (`WebApplicationFactory`). |
| `web` | The Next.js SPA. A standalone Node project, not part of the .NET solution. |

## Domain

A `Lead` describes a property: home size, bedrooms, owner type, income and home-value
brackets, territory, and latitude/longitude, plus a `LeadStatus`. `Participant`s are the
contacts, `User`s are agents, and `Appointment`s link a lead to an agent.

## Prerequisites

- .NET 8 SDK
- Node.js 20+ with npm

## Run it

The two apps are decoupled and run in separate terminals. In development the Next dev
server proxies `/api/*` to the API (see [`web/next.config.ts`](web/next.config.ts)), so the
browser stays same-origin and CORS is not a factor locally.

Terminal 1, the API on port 5216:

```bash
dotnet run --project GeoLeads.API/GeoLeads.API.csproj --urls http://localhost:5216
```

Terminal 2, the front end on port 3000:

```bash
cd web
npm install
npm run dev
```

Then open http://localhost:3000.

- `/` lists participants in a table; click an id to open a details drawer.
- `/leads` shows the satellite map with one marker per lead. Click a marker to open the
  lead drawer, where the status can be changed.

## Database

GeoLeads uses SQLite. On first run the API creates `GeoLeads.db` next to the project and
seeds it with reference data, a few participants, an agent, and a handful of leads
clustered around Cheney, WA, so they are visible at the map's default zoom. The database
file is gitignored. Schema creation uses `EnsureCreated`, so the model in code is the
source of truth: there are no EF migrations to apply. To reset the data, stop the app,
delete `GeoLeads.db`, and run again.

The connection string lives under `ConnectionStrings:GeoLeadsDB` in
[`GeoLeads.API/appsettings.json`](GeoLeads.API/appsettings.json).

## API

Base URL: `http://localhost:5216/api`

| Method | Route | Returns |
| --- | --- | --- |
| GET | `participants` | all participants |
| GET | `participants/{id}` | one participant |
| GET | `leads` | all leads (id, name, status, location) |
| GET | `leads/{id}` | one lead with lookups resolved |
| PATCH | `leads/{id}/status` | set the status (body: `{ "leadStatusId": 2 }`) |
| GET | `lead-statuses` | all statuses |
| GET | `users`, `users/{id}` | users (the password is never returned) |
| GET | `appointments/available-slots` | open slots for a date/time window |

CORS is restricted to an allow-list under `Cors:AllowedOrigins` (the dev origin
`http://localhost:3000` is included by default). Add production origins there.

## Front end

The SPA in [`web`](web) uses Next.js (App Router), React, TypeScript, Fluent UI v9, and
Leaflet with free Esri World Imagery tiles. In production, set `NEXT_PUBLIC_API_BASE_URL`
to the API's public origin so the app calls it directly instead of through the dev proxy.

```bash
cd web
npm run dev      # development server with HMR
npm run build    # production build
npm test         # Vitest unit and component tests
```

## Tests

```bash
dotnet test GeoLeads.sln      # backend: service unit tests + API integration tests
cd web && npm test            # frontend: Vitest + Testing Library
```

The backend integration tests boot the API in-process with an isolated in-memory database
(no file on disk). One test pins the appointment rule that completed and cancelled
appointments do not occupy a slot.

## Notes

- The `/leads` map uses Leaflet with Esri tiles and self-contained `divIcon` markers.
  Because Leaflet touches `window` at import, the map is loaded with `next/dynamic` and
  `ssr: false` from a client component.
- Fluent UI v9 ships tree-shakeable SVG icons (`@fluentui/react-icons`), so there is no
  icon font to host.
