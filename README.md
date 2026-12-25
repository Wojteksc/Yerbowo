# Yerbowo

## Overview
Yerbowo is an online store for Yerba-mate, teas, herbs, and accessories. The platform features a modern Angular frontend and a robust **.NET 11** backend, delivering a seamless e-commerce experience.

---

## Technologies

**Frontend:**
- Angular 16
- RxJS, ngx-bootstrap, AlertifyJS, Auth0 Angular JWT
- Node.js 20, npm

**Backend:**
- **.NET 11** (ASP.NET Core)
- C#, Serilog, NWebsec, Azure Key Vault integration
- Centralized NuGet package versions (`Directory.Packages.props`)
- SQL Server 2019 (Docker container)

**DevOps & CI/CD:**
- Docker & Docker Compose
- Azure DevOps pipelines (CI/CD)
- Azure Web App & Azure Container Apps

---

## Repository Structure

```
Yerbowo/
├─ YerbowoBackend/
│  ├─ src/
│  │  ├─ Yerbowo.Api/            # API endpoints, controllers
│  │  ├─ Yerbowo.Application/    # Use cases, CQRS handlers
│  │  ├─ Yerbowo.Domain/         # Domain entities, domain events, aggregates
│  │  └─ Yerbowo.Infrastructure/ # Data access, external services, background jobs
│  ├─ tests/
│  │  ├─ Yerbowo.Unit.Tests/         # Unit tests (xUnit, Moq, FluentAssertions)
│  │  ├─ Yerbowo.Integration.Tests/  # API and background-job tests (Testcontainers)
│  │  └─ Yerbowo.Architecture.Tests/ # Layer dependency tests (NetArchTest)
│  ├─ Directory.Build.props      # Shared TargetFramework (net11.0)
│  ├─ Directory.Packages.props   # Centralized NuGet package versions
│  ├─ YerbowoBackend.sln
│  └─ Dockerfile
├─ YerbowoFrontend/
│  ├─ src/app/                   # Angular modules & components
│  └─ e2e/                       # End-to-end tests
├─ pipelines/
│  ├─ ci/
│  ├─ cd/
│  └─ templates/
├─ docker-compose.yml
├─ build-docker.ps1
├─ run-docker-compose.ps1
├─ .env.template                 # Environment variables template
└─ README.md
```

---

## Setup and Installation

### Prerequisites
- Docker & Docker Compose
- Node.js & Angular CLI
- **.NET 11 SDK**
- Optional: Azure subscription for deployment

### Environment Variables
Create `.env` from `.env.template`:

```env
ASPNETCORE_ENVIRONMENT=
ANGULAR_ENVIRONMENT=
ASPNETCORE_URLS=
ConnectionStrings__DefaultConnection=
SA_PASSWORD=
AZURE_KEYVAULT_URL=
AZURE_CLIENT_ID=
AZURE_CLIENT_SECRET=
AZURE_TENANT_ID=
```

### Local Development with Docker
Start backend, frontend, and database in containers:

```bash
docker compose up --build
```

- Frontend: `http://localhost:8888`
- SQL Server (2019): `localhost:1433`

Stop containers:

```bash
docker compose down
```

> **Note**: Integration tests use **Testcontainers** with SQL Server 2022 — they spin up their own container and don't require the docker-compose database.

### Frontend (Manual)
```bash
cd YerbowoFrontend
npm install
ng serve --ssl
```

### Backend (Manual)
```bash
cd YerbowoBackend
dotnet restore YerbowoBackend.sln
dotnet build YerbowoBackend.sln
dotnet run --project src/Yerbowo.Api/Yerbowo.Api.csproj --launch-profile "Run (dev)"
```

The `Run (dev)` profile exposes the API at `http://localhost:5000`.

### Health Checks

The API exposes three anonymous JSON endpoints:

| Endpoint | Checks | Intended use |
|---|---|---|
| `/health` | all registered checks (currently the database) | full status and manual diagnostics |
| `/health/live` | no dependencies; only confirms that the process responds | liveness probe |
| `/health/ready` | checks tagged `ready` (currently the database) | readiness probe |

The database check runs `SELECT TOP 1` queries against `Users`, `Products`, and `Orders`, so it fails on schema drift (for example `int` instead of `Guid` ids), not only on a refused connection.

Start the API locally:

```powershell
dotnet run --project YerbowoBackend/src/Yerbowo.Api/Yerbowo.Api.csproj --launch-profile "Run (dev)"
```

Then query the endpoints:

```powershell
Invoke-RestMethod http://localhost:5000/health | ConvertTo-Json -Depth 8
Invoke-RestMethod http://localhost:5000/health/live | ConvertTo-Json -Depth 8
Invoke-RestMethod http://localhost:5000/health/ready | ConvertTo-Json -Depth 8
```

or with `curl`:

```bash
curl -i http://localhost:5000/health
curl -i http://localhost:5000/health/live
curl -i http://localhost:5000/health/ready
```

A healthy `/health` response looks like:

```json
{
  "status": "Healthy",
  "totalDuration": "00:00:00.0740847",
  "entries": {
    "database": {
      "data": {},
      "duration": "00:00:00.0665792",
      "status": "Healthy",
      "tags": ["ready"]
    }
  }
}
```

`/health/live` returns `"entries": {}`. When the database is unavailable or the schema does not match the model, `/health` and `/health/ready` return HTTP `503` with `"status": "Unhealthy"` and details in `entries.database`.

Deployed App Service endpoints:

```text
https://yerbowoapp.azurewebsites.net/health
https://yerbowoapp.azurewebsites.net/health/live
https://yerbowoapp.azurewebsites.net/health/ready
```

The first request after Azure SQL auto-pause can take tens of seconds and may return `503`; retry once. If the App Service **Health check** feature is available on your tier (Configuration → Health check), use `/health/ready` so the database is part of the check. `/health/live` only tells you that the process is running.

> The endpoints are anonymous and return detailed error messages. Restrict them with App Service access restrictions or authorization if you do not want to expose database errors publicly.

### Database Migrations

EF Core migrations live in `YerbowoBackend/src/Yerbowo.Infrastructure/DAL/Migrations`. The API applies pending migrations at startup (`DatabaseInitializer` calls `MigrateAsync()`), then seeds data only when `Users` is empty.

Restore the pinned local tool (`dotnet-ef` 11.0.1 in `.config/dotnet-tools.json`):

```bash
dotnet tool restore
```

Add a migration after a model change:

```bash
dotnet ef migrations add <MigrationName> \
  --project YerbowoBackend/src/Yerbowo.Infrastructure/Yerbowo.Infrastructure.csproj \
  --startup-project YerbowoBackend/src/Yerbowo.Api/Yerbowo.Api.csproj \
  --output-dir DAL/Migrations
```

Apply migrations manually (optional; the API does it at startup):

```bash
dotnet ef database update \
  --project YerbowoBackend/src/Yerbowo.Infrastructure/Yerbowo.Infrastructure.csproj \
  --startup-project YerbowoBackend/src/Yerbowo.Api/Yerbowo.Api.csproj
```

Review the generated SQL before deploying:

```bash
dotnet ef migrations script \
  --project YerbowoBackend/src/Yerbowo.Infrastructure/Yerbowo.Infrastructure.csproj \
  --startup-project YerbowoBackend/src/Yerbowo.Api/Yerbowo.Api.csproj \
  --output migrations.sql
```

#### Existing `EnsureCreated` databases

Databases created by the previous `EnsureCreatedAsync()` strategy have no `__EFMigrationsHistory` table and must be baselined once before the migration-enabled version starts. Baselining requires verifying that the schema matches `InitialCreate`, then recording `20261213191603_InitialCreate` (product version `11.0.1`) in `__EFMigrationsHistory` without modifying application tables. The existing Yerbowo databases were baselined before switching to migrations; fresh databases are created by `MigrateAsync()`.

---

## Testing

### Backend
Run unit, integration, and architecture tests:

```bash
dotnet test YerbowoBackend/tests/Yerbowo.Unit.Tests/Yerbowo.Unit.Tests.csproj
dotnet test YerbowoBackend/tests/Yerbowo.Integration.Tests/Yerbowo.Integration.Tests.csproj
dotnet test YerbowoBackend/tests/Yerbowo.Architecture.Tests/Yerbowo.Architecture.Tests.csproj
```

> **Integration tests** use **Testcontainers** (SQL Server 2022) — they spin up a throwaway container automatically. Docker Engine / Docker Desktop must be running. Local `DEBUG` runs use the `Development` environment and do not require Azure Key Vault; the `Test`/CI configuration may load `.env` or Key Vault settings.

### Frontend
Run Angular unit tests in headless mode and the existing E2E suite:

```bash
cd YerbowoFrontend
npm run test-headless
npm run e2e
```

### Security: Request Ownership

User-scoped API endpoints derive the caller identity from the JWT or route, not from the request body. Server-populated ownership fields such as `RequestingUserId` are marked with `[JsonIgnore]`, so values sent by a client cannot override them. Cross-user access and body-injection attempts are covered by integration tests.

---

## CI/CD Pipelines (Azure DevOps)

- **CI Pipeline (`pipelines/ci/ci-build.yml`)**: Builds frontend & backend, runs tests, generates coverage reports, and builds/pushes the Docker image (`wojtuchny/yerbowo-app`) tagged with the commit SHA. `latest` is pushed only from `develop`. After a successful push, CI resolves the immutable image digest (`wojtuchny/yerbowo-app@sha256:...`) and publishes the combined `app-final` artifact only after the Docker stage succeeds.
- **CD Pipeline (`pipelines/cd/cd-deploy.yml`)**: Runs automatically after a successful CI run on `develop`, and can also be run manually. An automatic run downloads the artifact of exactly the CI run that triggered it (`resources.pipeline.yerbowo_ci.runID`). The Container App image is deployed by the digest recorded in `docker-image-digest.txt`, so a mutable tag cannot change what is deployed. The App Service package comes from the same CI artifact. A manual run without `ciBuildId` uses the latest completed successful build on `sourceBranch`; with `ciBuildId`, it uses exactly that build.
- Artifacts from CI are combined using a template from `pipelines/templates` (Angular build copied into backend wwwroot).

**Key features:**
- Automated backend & frontend build
- Unit, integration, architecture, and e2e tests
- Code coverage reports
- Deployment to Azure

---

## Docker Build (Multi-stage)

`YerbowoBackend/Dockerfile` performs:

1. Angular production build
2. .NET backend restore, build, publish
3. Runtime image with Angular assets in `wwwroot`
   - Exposes port 80 for ASP.NET Core

The Docker build context must be the repository root, because the Dockerfile copies both `YerbowoFrontend` and `YerbowoBackend/src`. It also copies `Directory.Build.props` and `Directory.Packages.props` before restoring packages so the shared target framework and centralized versions remain available in the image build.

```bash
docker build -t wojtuchny/yerbowo-app:latest -f YerbowoBackend/Dockerfile .
```

Alternatively, run `.\build-docker.ps1` from the repository root.

> **Note**: The backend Dockerfile uses .NET 11 SDK/runtime base images aligned with the projects' `net11.0` target framework.

---

## License
This project is licensed under the **MIT License**. See the [LICENSE](LICENSE) file for details.

---

**MIT License**

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED.