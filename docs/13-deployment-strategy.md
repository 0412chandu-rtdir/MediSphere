# 13 — Deployment Strategy

## Environments

| Environment | Purpose | Infra |
|---|---|---|
| Local | Development | Docker Compose |
| CI | Automated testing | GitHub Actions + Testcontainers |
| Staging | Pre-production testing | Azure (future) |
| Production | Live system | Azure (future) |

## Local Development (Docker Compose)

```yaml
# docker-compose.yml provides:
- SQL Server 2022 on port 1433
- Redis on port 6379
- MailHog (SMTP mock) on port 1025 / web UI 8025
```

Developers run:
```bash
docker-compose up -d          # start infrastructure
cd backend && dotnet run ...  # start API
cd frontend && npm run dev    # start frontend
```

## Docker

### Backend Dockerfile
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish Host/MediSphere.Api -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "MediSphere.Api.dll"]
```

### Frontend Dockerfile
```dockerfile
FROM node:20-alpine AS build
WORKDIR /app
COPY package*.json .
RUN npm ci
COPY . .
RUN npm run build

FROM nginx:alpine
COPY --from=build /app/dist /usr/share/nginx/html
COPY nginx.conf /etc/nginx/conf.d/default.conf
```

## CI/CD Pipeline (GitHub Actions)

### On Pull Request
```
1. Lint (frontend)
2. Build (backend + frontend)
3. Unit tests
4. Architecture tests
5. Integration tests (Testcontainers)
```

### On merge to main
```
1. All PR checks
2. Build Docker images
3. Push to container registry
4. Deploy to staging
5. Run E2E tests on staging
6. Manual approval gate
7. Deploy to production
```

## Azure Target Architecture (Phase 8+)

| Component | Azure Service |
|---|---|
| API | Azure App Service or Container Apps |
| Frontend | Azure Static Web Apps |
| Database | Azure SQL (HIPAA eligible) |
| Cache | Azure Cache for Redis |
| Storage | Azure Blob Storage |
| Secrets | Azure Key Vault |
| Monitoring | Application Insights |
| CDN | Azure Front Door |

## Environment Variables

```bash
# Required in production:
DATABASE_URL=Server=...;Database=MediSphere;...
REDIS_URL=...
JWT_SECRET_KEY=...                  # From Key Vault
JWT_ISSUER=https://api.medisphere.app
SMTP_HOST=...
SMTP_FROM=noreply@medisphere.app
APP_ENVIRONMENT=Production
```

## Database Migrations

Migrations run automatically on API startup in Development.

In Production, migrations run as a separate step before deployment:
```bash
dotnet ef database update --project backend/Host/MediSphere.Api
```

## Health Checks

```
GET /health        → overall status
GET /health/live   → liveness (is process alive?)
GET /health/ready  → readiness (DB + Redis connected?)
```
