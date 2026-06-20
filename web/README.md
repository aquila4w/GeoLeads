# GeoLeads web (Next.js front end)

The front end for GeoLeads — a map-first lead-management demo. Next.js 16 (App Router)
+ React 19 + TypeScript, styled with Fluent UI v9, mapping with Leaflet + Esri World
Imagery. It talks to the ASP.NET Core API in [`../GeoLeads.API`](../GeoLeads.API).

## Develop

Start the API first (from the repo root):

```bash
dotnet run --project ../GeoLeads.API/GeoLeads.API.csproj --urls http://localhost:5216
```

Then in this folder:

```bash
npm install
npm run dev
```

Open http://localhost:3000. During development the Next server proxies `/api/*` to the
API on `:5216` ([next.config.ts](next.config.ts)), so requests are same-origin and no
CORS is needed.

## Production

Set `NEXT_PUBLIC_API_BASE_URL` to the API's public origin so the app calls it directly,
then `npm run build`.

## Scripts

| Command | What it does |
| --- | --- |
| `npm run dev` | Start the Next dev server (HMR) |
| `npm run build` | Production build |
| `npm run start` | Serve the production build |
| `npm run lint` | ESLint |
| `npm test` | Run Vitest tests once |

## Notes

- `/leads` loads Leaflet via `next/dynamic` with `ssr: false` from a client component,
  because Leaflet accesses `window` at import time.
- Fluent UI v9 is wrapped in `FluentProvider` ([components/RootProviders.tsx](components/RootProviders.tsx))
  and uses SVG icons from `@fluentui/react-icons`.
