# CRM API


REST API for a small customer relationship management system.

**Stack:** ASP.NET Core 10 (minimal APIs), Entity Framework Core, SQLite, JWT authentication, xUnit

## Features
- Login with hashed passwords and JWT tokens
- Role-based access: only `Admin` can delete customers
- Customer create, update, delete, search and paging
- Status summary for dashboards
- Integration tests (`dotnet test tests/Crm.Api.Tests`)

## Run it
Secrets are not stored in the repository. Choose your own values:

```bash
cd src/Crm.Api
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "<at least 32 random characters>"
dotnet user-secrets set "Seed:AdminPassword" "<password>"
dotnet user-secrets set "Seed:SalesPassword" "<password>"
ASPNETCORE_ENVIRONMENT=Development dotnet run --urls http://localhost:5000
```

Open http://localhost:5000/swagger. Seeded accounts: `admin@crm.local` and `sales@crm.local`.

## Endpoints
| Method | Route | Access |
|---|---|---|
| POST | `/api/auth/login` | Anyone |
| GET | `/api/customers?search=&page=&pageSize=` | Signed in |
| GET | `/api/customers/summary` | Signed in |
| POST / PUT | `/api/customers` | Signed in |
| DELETE | `/api/customers/{id}` | Admin |

## Related
[crm-dashboard](https://github.com/Deepak110402/crm-dashboard) (Angular) and [crm-mobile](https://github.com/Deepak110402/crm-mobile) (.NET MAUI)
