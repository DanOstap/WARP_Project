# WARP_Project

> Note: The frontend applications (`edu-platform-frontend` and `Faculty_AdminPanel`) were written with AI.

## Proxy & Ports

- Backend URL (`http` profile): `http://localhost:5057`
- Frontend proxies (`/api/*` -> `http://localhost:5057`):
  - `edu-platform-frontend`: `http://127.0.0.1:5173`
  - `Faculty_AdminPanel`: `http://localhost:4200`
- PostgreSQL connection string key: `ConnectionStrings:pg`

## Commands

```bash
# Apply EF Core migrations
cd WARP_Project
dotnet ef database update

# Run backend on http://localhost:5057
dotnet run --launch-profile http

# Build project
dotnet build
```
