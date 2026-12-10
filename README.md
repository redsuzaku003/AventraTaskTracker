# Task Tracker

A .NET 8 task tracker with a Blazor Server UI, ASP.NET Core Web API, SQL Server persistence, ASP.NET Core Identity, and JWT authentication.

## Solution layout

```text
AventraTaskTracker/
├── AventraTaskTracker.slnx
├── src/
│   ├── TaskTracker.Api/             # REST API, authentication, validation, Swagger
│   ├── TaskTracker.Domain/          # Project/task entities and notification abstraction
│   ├── TaskTracker.Infrastructure/  # EF Core, SQL Server, Identity, migrations, mock publisher
│   └── TaskTracker.Web/             # Blazor Server UI and API clients
└── README.md
```

The Domain project contains application entities and the notification interface. Infrastructure implements persistence and the local notification publisher. The API composes the services and exposes endpoints; the Web project calls those endpoints.

## Requirements

- .NET 8 SDK
- SQL Server (the development configuration targets `localhost\SQLEXPRESS` by default)
- EF Core CLI (`dotnet-ef`) for database commands
- Visual Studio 2022 or a terminal

## Configuration

The API requires a SQL Server connection string and JWT signing key. In Development it also requires seed-user username, email, and password settings. Store local values in API User Secrets rather than committing credentials.

From the repository root (`Y:\AventraTaskTracker`), set the API secrets. Replace the sample password and signing key with your own values; never use development credentials in production.

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost\SQLEXPRESS;Database=AventraTaskTrackerDb;Trusted_Connection=True;TrustServerCertificate=True" --project .\AventraTaskTracker\src\TaskTracker.Api\TaskTracker.Api.csproj
dotnet user-secrets set "Jwt:Key" "REPLACE_WITH_A_RANDOM_BASE64_SIGNING_KEY" --project .\AventraTaskTracker\src\TaskTracker.Api\TaskTracker.Api.csproj
dotnet user-secrets set "SeedUser:UserName" "demo" --project .\AventraTaskTracker\src\TaskTracker.Api\TaskTracker.Api.csproj
dotnet user-secrets set "SeedUser:Email" "demo@example.com" --project .\AventraTaskTracker\src\TaskTracker.Api\TaskTracker.Api.csproj
dotnet user-secrets set "SeedUser:DisplayName" "Demo User" --project .\AventraTaskTracker\src\TaskTracker.Api\TaskTracker.Api.csproj
dotnet user-secrets set "SeedUser:Password" "REPLACE_WITH_A_STRONG_DEVELOPMENT_PASSWORD" --project .\AventraTaskTracker\src\TaskTracker.Api\TaskTracker.Api.csproj
```

The API project has a `UserSecretsId`. User Secrets are stored outside the repository and override matching configuration in Development. The API creates the configured development user through ASP.NET Core Identity's `UserManager` if it does not already exist; Identity hashes the password.

The Web app's `appsettings.Development.json` configures `ApiBaseUrl` as `https://localhost:7221/`. Update it if the API runs at a different address. The API HTTPS launch profile uses port 7221; the Web HTTPS launch profile uses port 7149.

## Database setup

EF Core migrations are stored in `TaskTracker.Infrastructure`; use `TaskTracker.Api` as the startup project so EF can load the connection string and DbContext registration. From the repository root, apply the migrations:

```powershell
dotnet ef database update --project .\AventraTaskTracker\src\TaskTracker.Infrastructure\TaskTracker.Infrastructure.csproj --startup-project .\AventraTaskTracker\src\TaskTracker.Api\TaskTracker.Api.csproj --context AppDbContext
```

Migrations seed two projects and three tasks. User passwords are not stored in migrations; the development user is seeded at API startup using Identity.

## Run locally

From the repository root, run the API and Web app in separate terminals:

```powershell
dotnet run --project .\AventraTaskTracker\src\TaskTracker.Api\TaskTracker.Api.csproj --launch-profile https
```

```powershell
dotnet run --project .\AventraTaskTracker\src\TaskTracker.Web\TaskTracker.Web.csproj --launch-profile https
```

- Swagger: <https://localhost:7221/swagger>
- Blazor Web app: <https://localhost:7149>

In Visual Studio, configure `TaskTracker.Api` and `TaskTracker.Web` as multiple startup projects. Apply database migrations and configure required API User Secrets before starting the API.

## Authentication

- ASP.NET Core Identity stores users and password hashes.
- `POST /api/auth/register` registers an account. The Web UI displays success and requires the user to log in separately.
- `POST /api/auth/login` verifies credentials and returns a JWT.
- Project and task API endpoints require a valid bearer token.
- The Web app sends the JWT in the `Authorization: Bearer` header and stores it in protected browser session storage for the current browser session. Logging out removes it. Log in again after the token expires.
- Swagger supports bearer-token authorization.

## API endpoints

| Method | Route | Description |
|---|---|---|
| `POST` | `/api/auth/register` | Register a user |
| `POST` | `/api/auth/login` | Log in and receive a JWT |
| `GET` | `/api/users` | List users (ID, username, email, display name) |
| `GET` | `/Project` | List projects |
| `GET` | `/Project/{id}` | Get a project |
| `POST` | `/Project` | Create a project |
| `PUT` | `/Project/{id}` | Update a project |
| `DELETE` | `/Project/{id}` | Delete a project |
| `GET` | `/TaskItem` | List all tasks |
| `GET` | `/TaskItem/project/{projectId}` | List tasks for a project |
| `POST` | `/TaskItem/project/{projectId}` | Create a task in a project |
| `PUT` | `/TaskItem/{id}` | Update a task |
| `PATCH` | `/TaskItem/{id}/status` | Change task status |
| `PATCH` | `/TaskItem/{id}/assignUser` | Assign a user to a task |
| `DELETE` | `/TaskItem/{id}` | Delete a task |

Project and task request validation uses FluentValidation. Project and task endpoints require authorization; registration and login are public. Swagger is enabled in Development.

## External integration

The Domain project defines `INotificationPublisher`. Infrastructure registers `LoggingNotificationPublisher`, which writes mock notifications to API logs when a task is created or its status changes. No cloud credentials or live external service are required locally.

For production, replace the logging implementation with an Azure Service Bus publisher authenticated using Managed Identity. A production implementation should include retry handling and consider an outbox so database updates and message publication remain reliable.

## Completed and deferred

**Implemented:** multi-project .NET solution; EF Core 8 and SQL Server migrations; seeded sample projects and tasks; Identity users and JWT login; protected project/task CRUD and user-list APIs; Blazor login, registration, project management, task listing and management; FluentValidation; local notification publisher.

**Deferred / limitations:** projects are shared among authenticated users (ownership filtering is not implemented); role-based authorization, health checks, and automated tests are not included; notification publishing is a logging stub rather than a live cloud service. Browser-session token storage is used for this assignment; a production browser app should consider a secure HttpOnly cookie-based design.