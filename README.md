# Clean Architecture — .NET 9 Starter Template

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![Clean Architecture](https://img.shields.io/badge/Architecture-Clean-2496ED?style=flat-square)
![License](https://img.shields.io/badge/License-MIT-green?style=flat-square)

A production-ready **.NET 9 Web API** starter built on **Clean Architecture** with CQRS,
a generic repository, JWT auth with permissions, soft delete, auditing, and a built-in
**code scaffolder**. Clone it and start building features — the plumbing is done.

---

## 🧱 Architecture

```
┌─────────────────────────────────────────────┐
│  Api            Controllers, Middleware,     │  ← entry point
│                 Filters, DI composition       │
├─────────────────────────────────────────────┤
│  Infrastructure EF Core, Repositories, Auth, │  ← implementations
│                 Services, Persistence         │
├─────────────────────────────────────────────┤
│  Application    CQRS (MediatR), Validators,  │  ← use cases
│                 DTOs, Abstractions            │
├─────────────────────────────────────────────┤
│  Domain         Entities, Enums, Events       │  ← core (no deps)
└─────────────────────────────────────────────┘
        Dependencies point INWARD only.
```

The **Domain** has no dependencies. **Application** depends only on Domain (via
abstractions). **Infrastructure** and **Api** depend inward and provide the
implementations. Business logic never depends on frameworks.

## ✨ Features

- **CQRS** with [MediatR](https://github.com/jbogard/MediatR) — commands & queries as vertical slices
- **Validation** via FluentValidation, wired as a MediatR pipeline behavior
- **Generic Repository + Unit of Work** over EF Core
- **JWT authentication** + role and **permission-based authorization**
- **Soft delete** with global query filters
- **Auditing** (created/modified/deleted by + timestamps) applied automatically
- **Domain events** support
- **Consistent API responses** (`Result<TSuccess, TError>` + typed responses)
- **Global exception handling** middleware
- **Distributed caching** — `ICacheService` over Redis, with an in-memory
  fallback so it works locally with zero setup (fail-open on cache outages)
- **Localization** (az / en / ru) via JSON resources
- **Swagger** grouped by area
- **Unit tests** — xUnit + NSubstitute
- 🛠️ **Code Scaffolder** (`tools/CleanArchitecture.Scaffolder`) — generate a full
  feature slice (command/query/handler/DTO) from the terminal

## 📂 Project Structure

```
CleanArchitecture.Domain/          Entities, enums, domain events
CleanArchitecture.Application/      CQRS handlers, validators, DTOs, abstractions
CleanArchitecture.Infrastructure/   EF Core, repositories, auth, services, migrations
CleanArchitecture.Api/              Controllers, middleware, filters, composition root
tools/CleanArchitecture.Scaffolder/ Feature code generator
tests/CleanArchitecture.UnitTests/  xUnit + NSubstitute unit tests
```

## 🚀 Getting Started

```bash
# 1. Clone
git clone https://github.com/Aghamuradli/clean-architecture-dotnet.git
cd clean-architecture-dotnet

# 2. Set your connection string in CleanArchitecture.Api/appsettings.Development.json
#    (defaults to localhost SQL Server, AutoMigrate = true)

# 3. Run — migrations apply automatically on startup
cd CleanArchitecture.Api
dotnet run
```

- API: `http://localhost:5xxx` · Swagger: `/swagger`
- To add a migration:
  ```bash
  dotnet ef migrations add <Name> \
    --project CleanArchitecture.Infrastructure \
    --startup-project CleanArchitecture.Api
  ```

## 🧩 Reference Feature: Users

A complete vertical slice you can copy for your own features:

- `Features/Users/Commands/RegisterUser` — command + handler + **validator**
- `Features/Users/Queries/GetUsers` — query + handler + **DTO**
- `Controllers/Panel/UsersController` — thin controller delegating to MediatR

## ✅ Testing

```bash
dotnet test
```

Unit tests (xUnit + NSubstitute) cover the command/query handlers and validators
in `tests/CleanArchitecture.UnitTests`.

## ⚡ Caching

`ICacheService` provides a simple `GetOrCreateAsync` / `RemoveAsync` API. Set a
`Redis` connection string to use Redis; leave it empty and it falls back to an
in-memory cache — no Redis needed to run locally. See the `Users` feature for a
read-through cache + invalidation example.

## 🛠️ Tech Stack

.NET 9 · ASP.NET Core · EF Core · SQL Server · Redis · MediatR · FluentValidation · AutoMapper · JWT · xUnit · Swagger

## 📄 License

MIT — free to use for your own projects.
