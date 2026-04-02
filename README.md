# DotnetPoc — agent APIs

Multi-service ASP.NET Core **minimal APIs** (not MVC): three independent agent services plus shared contracts and infrastructure.

| Service | Project | Port (local dev) |
|---------|---------|-------------------|
| Ingestion | `IngestionAgent.Api` | 5123 |
| Fame (eligibility) | `FameAgent.Api` | 5124 |
| Output generation | `OutputGenerationAgent.Api` | 5125 |

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker](https://docs.docker.com/get-docker/) (optional, for Compose)

## Build

```bash
dotnet build DotnetPoc.sln
```

## Run locally (each terminal)

```bash
dotnet run --project src/IngestionAgent.Api/IngestionAgent.Api.csproj
dotnet run --project src/FameAgent.Api/FameAgent.Api.csproj
dotnet run --project src/OutputGenerationAgent.Api/OutputGenerationAgent.Api.csproj
```

## Docker Compose

From the repository root (Docker daemon must be running):

```bash
docker compose up --build
```

Maps host ports **5123**, **5124**, **5125** to each container’s **8080**. Compose sets `ASPNETCORE_ENVIRONMENT=Development`, so **Swagger UI** is available in containers too.

## Swagger / OpenAPI

[Swashbuckle](https://github.com/domaindrivendev/Swashbuckle.AspNetCore) is wired for each API. Middleware runs when **`ASPNETCORE_ENVIRONMENT`** is **`Development`** (default for `dotnet run` and this repo’s Compose).

| Service | Swagger UI | OpenAPI JSON |
|---------|------------|--------------|
| Ingestion | http://localhost:5123/swagger | http://localhost:5123/swagger/v1/swagger.json |
| Fame | http://localhost:5124/swagger | http://localhost:5124/swagger/v1/swagger.json |
| Output generation | http://localhost:5125/swagger | http://localhost:5125/swagger/v1/swagger.json |

## Smoke checks

**Health** (after services are up):

```bash
curl -s http://localhost:5123/health
curl -s http://localhost:5124/health
curl -s http://localhost:5125/health
```

**Stub endpoints**:

```bash
curl -s -X POST http://localhost:5123/customers -H "Content-Type: application/json" -d '{"displayName":"Ada"}'
curl -s -X POST http://localhost:5124/eligibility/analyze -H "Content-Type: application/json" -d '{"customerId":"00000000-0000-0000-0000-000000000001","planCode":"PREMIUM"}'
curl -s -X POST http://localhost:5125/exports/generate -H "Content-Type: application/json" -d '{"customerId":"00000000-0000-0000-0000-000000000001","format":0,"decision":null}'
```

## Layout

- `src/IngestionAgent.Api` — customer ingestion (stub)
- `src/FameAgent.Api` — plan eligibility (stub)
- `src/OutputGenerationAgent.Api` — PDF/PPT/XLS output (stub)
- `src/Shared.Contracts` — shared DTOs
- `src/Shared.Infrastructure` — cross-cutting registration helpers

Each API has its own `Dockerfile`; compose uses repository root as build context.
