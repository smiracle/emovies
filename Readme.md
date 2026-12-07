# eMovies

ASP.NET Core movie-ticket storefront where users can browse films, manage a shopping cart, and register/sign in. Admins can manage movies, actors, cinemas, and producers.

<!-- Add a screenshot after deploy, e.g.:
![eMovies home page](docs/emovies-screenshot.png)
-->

**Live demo:** 
[Click here to see the live instance](https://emovies-smiracle-cqdeecava4ardtgw.westus3-01.azurewebsites.net/)

<img width="1898" height="912" alt="image" src="https://github.com/user-attachments/assets/c108582a-383a-4d9e-a549-33957b9bcacd" />


## What it does

- Browse and search movies with cinema, category, schedule, and availability
- Register / log in with ASP.NET Core Identity (roles: User, Admin)
- Add movies to a session-backed shopping cart and place orders
- Admin CRUD for movies, actors, cinemas, and producers
- Seeds sample catalog data (and demo users) on first run

## Stack

| Layer | Technology |
| --- | --- |
| App | ASP.NET Core MVC (`.NET 10`) |
| UI | Razor views, Bootstrap, Bootstrap Icons |
| Data | Entity Framework Core + SQL Server / Azure SQL |
| Auth | ASP.NET Core Identity (cookie auth, Admin/User roles) |
| Hosting | Azure App Service + Azure SQL Database (free serverless tier) |
| CI/CD | GitHub Actions → Azure App Service |

Originally built in 2022; retargeted to .NET 10 for current Azure App Service runtimes.

## How to run locally

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server, LocalDB, or an Azure SQL database

### 1. Configure the connection string

Set `ConnectionStrings:DefaultConnectionString` without committing secrets:

- **User secrets** (recommended for local):

  ```bash
  dotnet user-secrets init
  dotnet user-secrets set "ConnectionStrings:DefaultConnectionString" "YOUR_SQL_CONNECTION_STRING"
  ```

- Or environment variable / `appsettings.Development.json` (keep out of git if it contains passwords)

Azure App Service should use a **Connection string** named `DefaultConnectionString` (type SQLAzure).

### 2. Restore, build, run

```bash
dotnet restore
dotnet build
dotnet run --project eTickets.csproj
```

Then open `https://localhost:5001` (or the URL shown in the console).

On startup the app creates the schema if needed and seeds sample movies, actors, cinemas, producers, and demo accounts.

### Demo accounts (seeded)
There are both Admin and User account credentials, here's the credentials if you'd like to login and mess with things:
| Role | Email | Password |
| --- | --- | --- |
| User | `user@etickets.com` | `Azure5Ever!` |
| Admin | `admin@etickets.com` | `Azure5Ever!` |

## Project layout

- `Controllers/` — MVC endpoints (Movies, Orders, Account, etc.)
- `Models/` — domain entities and view models
- `Data/` — `AppDbContext`, services, seed/initializer
- `Views/` — Razor UI
- `wwwroot/` — static assets (CSS, images)

## Notes for Azure

- Runtime stack: **.NET 10**
- SQL: Azure SQL free serverless DB works; allow Azure services on the SQL server firewall
- Connection string name must be exactly `DefaultConnectionString`
- Free-tier SQL may auto-pause when idle; the first request after a pause can be slow
