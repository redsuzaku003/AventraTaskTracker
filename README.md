# TaskTracker — Senior Full Stack Developer Assignment

A multi-project .NET 8 solution implementing a Task Tracker application with clean architecture, JWT-based authentication, a Blazor Web UI, and an extensible external integration interface.

---

## 🏗️ Solution Layout & Architecture

The solution follows clean architecture principles to enforce separation of concerns:

```text
TaskTracker/
├── src/
│   ├── TaskTracker.Domain/          # Core domain models, entities, and enums (Zero dependencies)
│   ├── TaskTracker.Infrastructure/  # EF Core DbContext, migrations, JWT logic, and external client stubs
│   ├── TaskTracker.Api/             # ASP.NET Core Web API controllers, Swagger, DI wiring
│   └── TaskTracker.Web/             # Blazor UI frontend with custom auth state management
└── README.md
