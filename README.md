# Takwene Track Management

A compact .NET and Angular track catalog for a MENA-focused music distribution workflow. It includes a layered ASP.NET Core API, SQL Server LocalDB persistence, JWT-protected write operations, and Angular track-list/detail views.

## Requirements

- .NET 10 SDK
- Node.js 20.19+, 22.12+, or 24+ and npm
- SQL Server Express LocalDB on Windows

## Setup

From the repository root, restore the .NET dependencies and create a local JWT signing secret:

```powershell
dotnet restore Takwene.slnx

$bytes = New-Object byte[] 64
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$secret = [Convert]::ToBase64String($bytes)
dotnet user-secrets set "Jwt:SigningKey" $secret --project Takwene.Api\Takwene.Api.csproj
```

The development connection string targets `(localdb)\MSSQLLocalDB`. To use another SQL Server instance, set `ConnectionStrings:Takwene` through user-secrets or the `ConnectionStrings__Takwene` environment variable. Do not commit credentials or signing keys.

Install the Angular dependencies:

```powershell
Set-Location client
npm ci
Set-Location ..
```

## Database

The API applies EF Core migrations during startup. This creates the database if it does not exist and applies any pending migrations, including the initial schema and sample seed data.

To apply migrations manually instead:

```powershell
dotnet ef database update `
  --project Takwene.Infrastructure\Takwene.Infrastructure.csproj `
  --startup-project Takwene.Infrastructure\Takwene.Infrastructure.csproj
```

Install the matching EF command-line tool if needed:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.15
```

## Run

The configured HTTPS launch profile starts the API and Angular development server through ASP.NET Core SPA Proxy:

```powershell
dotnet run --project Takwene.Api\Takwene.Api.csproj --launch-profile https
```

- Angular: <https://localhost:58629>
- Swagger: <https://localhost:7273/swagger>

The Angular dev server proxies `/api` requests to the API. If running the client separately, start the API with the `https` launch profile and run `npm start` from `client`.

## Demo login and API examples

The development-only demo account is `demo` / `TakweneDemo2026!`. The password is stored as a PBKDF2 hash in `appsettings.Development.json`; the JWT signing key is not stored in the repository.

Get a token in PowerShell:

```powershell
$login = Invoke-RestMethod `
  -Uri https://localhost:7273/api/auth/login `
  -Method Post `
  -ContentType "application/json" `
  -Body (@{ username = "demo"; password = "TakweneDemo2026!" } | ConvertTo-Json)
$token = $login.accessToken
```

Use the token for write operations:

```powershell
Invoke-RestMethod `
  -Uri https://localhost:7273/api/tracks/1/status `
  -Method Patch `
  -ContentType "application/json" `
  -Headers @{ Authorization = "Bearer $token" } `
  -Body '{"status":"Submitted"}'
```

The list/detail views are public. Creating artists/tracks, distributing tracks, and changing status require a bearer token. A Submitted track can be sent to a list of DSP IDs; duplicate DSPs are rejected with `409 Conflict`.

## API routes

| Method | Route | Purpose |
| --- | --- | --- |
| `POST` | `/api/artists` | Create an artist |
| `GET` | `/api/artists` | List artists |
| `POST` | `/api/tracks` | Create a track |
| `GET` | `/api/tracks?artistId=&genre=&status=` | Filter tracks |
| `GET` | `/api/tracks/{id}` | Get details and DSP distributions |
| `POST` | `/api/tracks/{id}/distribute` | Submit to DSPs |
| `PATCH` | `/api/tracks/{id}/status` | Change track status |
| `POST` | `/api/auth/login` | Obtain a JWT |

Track status transitions are Draft → Submitted → Distributed. A track must be Submitted before distribution, and it must have at least one distribution before it can become Distributed. Distribution rows are created as Pending with a UTC submission timestamp. Invalid transitions and duplicate records return `409`; request validation returns field-level `400` ProblemDetails.

## Tests

```powershell
dotnet test tests\Takwene.Application.Tests\Takwene.Application.Tests.csproj
Set-Location client
npm test
```

## Architecture

- `Takwene.Domain` — entities, enums, and track state rules
- `Takwene.Application` — request/response contracts, service logic, and persistence abstractions
- `Takwene.Infrastructure` — EF Core SQL Server context, repositories, seed data, and migrations
- `Takwene.Api` — controllers, JWT, exception handling, Swagger, and SPA host
- `client` — Angular track list and detail UI

## Submission note

The repository is prepared locally. Publish it to a GitHub account and create the Google Drive response document using links to this README and `DECISIONS.md`; those external account actions require the submitter's access.
