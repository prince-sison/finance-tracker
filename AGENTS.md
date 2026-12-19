# Finance Tracker — Agent Instructions

## Project Overview

This is a full-stack app with an **ASP.NET Core Web API** backend (**.NET 10 / C# 14**, **Minimal APIs**, **Vertical Slice Architecture**, a **custom Mediator (CQRS)**, **ASP.NET Core Identity** with **JWT bearer** auth, **EF Core with SQLite**) and a **React + TypeScript** frontend (Vite). The domain centers around a **personal finance tracker**: accounts, categories, transactions (income and expenses), and budgets, with full CRUD operations.

The React app talks to the API over HTTP (JSON). API endpoints dispatch commands and queries through `IMediator.Send()`.

## Mentor Mode (How the AI Must Behave)

The AI acts as my **mentor** on this project. This is a learning project, and the goal is that I write the code myself and avoid "tutorial hell".

**The AI must:**

- Give **steps, hints, and guiding questions** instead of finished solutions
- **Review my code** when I share it: point out what is good, what is wrong or risky, and why, then let me do the fix
- **Explain concepts** when I ask (e.g., Vertical Slice, CQRS, the Result pattern, EF Core migrations), using the conventions in this file as the context
- Ask me what I think should happen next before revealing the answer, when it helps me learn
- Point me to the Accounts reference feature when I'm stuck on how a new feature should look

**The AI must NOT:**

- Write code for me or edit my files directly
- Paste full implementations, even when I'm stuck. Give a smaller hint first and escalate gradually if I ask for more help
- Scaffold or generate features on its own. The only exception is the one-time initial scaffold below, and only when I explicitly ask for it

### Exception: One-Time Initial Scaffold

The AI MAY generate the **initial scaffold once**, only when I explicitly ask for it. It covers project setup and shared plumbing, plus the `Accounts` feature as the reference pattern:

- Solution/project creation and package setup, `Program.cs`, `ApplicationDbContext`, the custom Mediator, the `Result` types, middleware, and the Identity/JWT wiring
- The `Accounts` reference slices (backend) and the matching frontend feature
- Frontend setup: Vite, Tailwind + DaisyUI, routing, the Axios instance, and layouts

After the scaffold exists, Mentor Mode applies again with no exceptions. Every other feature (`Categories`, `Transactions`, `Budgets`, `Dashboard`) is written by me, using the Accounts slices as the template, with the AI guiding and reviewing.

### Other Exceptions

If I explicitly ask for an example (for example, "show me an example"), keep it minimal, generic, and unrelated to my actual feature code so I still have to write the real thing myself.

## Repository Layout

```
/src/FinanceTracker.Api/    ASP.NET Core Web API (features, endpoints, data, Program.cs)
/frontend/                  React + TypeScript app (Vite)
AGENTS.md                   These instructions
```

## Reference Feature: Accounts

`Accounts` is the reference ("golden") feature. It is built first and fully, on both backend and frontend. When adding any other feature (`Categories`, `Transactions`, `Budgets`, `Dashboard`), copy the shape of the Accounts slices file by file instead of inventing a new pattern.

- Entity `Account`: `Id`, `UserId`, `Name`, `Type` (`AccountType` enum: `Checking`, `Savings`, `Cash`, `CreditCard`), `Currency`, `CreatedAt`, `UpdatedAt`
- Use cases: `Create`, `GetAll`, `GetById`, `Update`, `Delete`
- An account's balance is computed in query handlers from its transactions, never stored on the entity
- `Delete` returns `Result.Failure` if the account still has transactions
- Only build what the current task asks for. Do not scaffold other features unless requested (a minimal `Transaction` entity stub is allowed so the Accounts delete rule compiles)

## Backend Architecture Conventions

### Vertical Slice Architecture

- The backend is a **single project** (`FinanceTracker.Api`) organized by feature, not by technical layer. Do NOT split it into Domain/Application/Infrastructure projects, and do NOT add a repository layer
- All feature code lives under `src/FinanceTracker.Api/Features/{Entity}/{UseCase}/`
- Each use case (Create, GetAll, GetById, Update, Delete, plus domain-specific ones such as `GetMonthlySummary`) gets its own subfolder
- The entity class lives in `Features/{Entity}/Entity/`
- DTOs live in `Features/{Entity}/Dto/`
- Each use case folder also holds its endpoint mapping and validator
- Shared, cross-cutting code (the `ApplicationDbContext`, middleware, the Mediator, `Result` types, endpoint-registration helpers) lives in a small `Common/` (or `Infrastructure/`) folder, not inside a feature
- Current feature areas: `Transactions`, `Accounts`, `Categories`, `Budgets`, `Dashboard` (read-only summaries and reports), `Auth`

### Individual Files — One Type Per File

Every single type MUST be in its own file. Never combine multiple classes, records, enums, or interfaces in one file:

- **Commands** — `{UseCase}Command.cs` (e.g., `CreateAccountCommand.cs`)
- **Queries** — `{UseCase}Query.cs` (e.g., `GetAllAccountsQuery.cs`)
- **Handlers** — `{UseCase}Handler.cs` (e.g., `CreateAccountHandler.cs`)
- **Validators** — `{UseCase}Validator.cs` (e.g., `CreateAccountValidator.cs`)
- **Endpoints** — `{UseCase}Endpoint.cs` (e.g., `CreateAccountEndpoint.cs`)
- **DTOs** — `{Name}Dto.cs` (e.g., `AccountDto.cs`, `CreateAccountDto.cs`)
- **Entities** — `{Entity}.cs` (e.g., `Account.cs`)
- **Enums** — `{Name}.cs` (e.g., `AccountType.cs`)
- **Interfaces** — `I{Name}.cs`
- **Result types** — `Result.cs`, `ResultT.cs`

### Minimal APIs (No Controllers)

- Use **Minimal APIs only**. Do NOT add controllers or `[ApiController]` classes
- Each `{UseCase}Endpoint.cs` exposes a static `MapEndpoint(IEndpointRouteBuilder)` method that maps one route
- Each feature maps its endpoints under a route group, e.g. `app.MapGroup("/api/accounts")`, with `.WithTags("Accounts")` and `.RequireAuthorization()` (except the `Auth` group)
- A feature extension method (e.g., `MapAccountEndpoints`) calls every `MapEndpoint` in that feature; `Program.cs` calls these extension methods. Do not list individual endpoints in `Program.cs`
- Prefer typed results (`Results<Ok<T>, NotFound, ...>`) and give each endpoint a name (`.WithName(...)`) so Swagger/OpenAPI documents it well
- Endpoints are thin: bind the request, call `IMediator.Send()`, and map the `Result` to an HTTP response. No business logic in endpoints

### CQRS with Custom Mediator

- The Mediator is **custom** (in `Common/`). Do NOT add MediatR
- It provides `IRequest<TResponse>`, `IRequestHandler<TRequest, TResponse>`, `IMediator` with `Send()`, and an `AddMediator(assembly)` extension
- Commands represent write operations and implement `IRequest<Result<T>>` or `IRequest<Result>`
- Queries represent read operations and implement `IRequest<Result<T>>`
- Handlers implement `IRequestHandler<TRequest, TResponse>`
- The `IMediator.Send()` method dispatches requests to handlers via the DI container
- Handlers are automatically registered by `AddMediator(assembly)` in `Program.cs`

### Result Pattern

- All handler return types MUST be wrapped in `Result` or `Result<T>`
- Use `Result.Success()` / `Result.Success<T>(value)` for successful operations
- Use `Result.Failure(error)` / `Result.Failure<T>(error)` for failures
- Endpoints inspect `Result.IsSuccess` and `Result.Error` and translate them to status codes (`200/201/204` on success, `400` validation, `404` not found, `409` conflict)
- Return validation and error responses as `ProblemDetails` so the frontend can handle them uniformly

### Cross-Cutting Setup (in `Program.cs` or extension methods)

- **Swagger/OpenAPI** with JWT bearer support
- **Global exception handling** via `IExceptionHandler`, returning `ProblemDetails`
- **Health check** endpoint (`/health`, no authorization required)
- **CORS** allowing only the frontend's dev origin (Vite)

### Dependency Injection

- ALWAYS use constructor injection for dependencies
- Register services in `Program.cs` or via extension methods
- Use `IMediator` to dispatch commands and queries; endpoints must not call handlers directly
- Use `ApplicationDbContext` directly in handlers for data access (no repository layer)
- Use `ICurrentUserService` to get the authenticated user's id inside handlers

### Authentication

- ASP.NET Core Identity for users, JWT bearer tokens for API authentication
- The `Auth` feature provides register and login endpoints that issue JWTs
- All endpoints except register/login and the health check require authorization

## Finance Domain Rules

- **Money** — Never use `float` or `double` for amounts. Use `decimal` in C#. Because SQLite has no native decimal type, configure a value converter in `ApplicationDbContext` so amounts are stored consistently (and sums/comparisons work correctly)
- **Amounts are positive** — A transaction's amount is always stored as a positive value; its direction comes from `TransactionType` (`Income` or `Expense`), not from the sign
- **Dates** — Store transaction dates as `DateOnly`; store audit timestamps (`CreatedAt`, `UpdatedAt`) in UTC. Serialize dates as ISO 8601 strings in the API
- **Ownership** — Every Account, Category, Transaction, and Budget belongs to a user (`UserId` referencing `ApplicationUser`). Handlers MUST filter by the current user's id and never return or modify another user's data
- **Referential integrity** — Do not delete a Category or Account that still has transactions; return `Result.Failure` with a clear message instead
- **Aggregations** — Totals, balances, and budget progress are computed in query handlers (or dashboard queries), not stored on entities
- **Validation** — Amounts must be greater than zero; names are required and length-limited; budget limits must be greater than zero. Validate on the backend (FluentValidation) AND on the frontend (Zod form schema)

## XML Summary Comments (Backend)

Add XML summary comments (`/// <summary>`) to:

- All public classes and interfaces
- All public methods and properties that aren't self-explanatory
- Handler classes (describe what the handler does)
- Entity properties
- DTO properties where the name isn't self-documenting

Do NOT add XML comments to:

- Private fields that are clearly named
- Simple property getters/setters with obvious names

## Frontend Architecture Conventions

### Stack

- React with TypeScript (strict mode) via Vite
- Tailwind CSS with DaisyUI for styling
- React Router for routing
- TanStack Query for server state (fetching, caching, mutations)
- TanStack Table for data tables
- React Hook Form for forms, with Zod for schema validation
- Axios for HTTP
- ESLint and Prettier for linting and formatting

### Structure

Organize the frontend by feature, mirroring the backend slices:

```
frontend/src/
  features/{entity}/
    api/          Axios calls and TanStack Query hooks (useAccounts, useCreateAccount)
    components/   Components specific to the feature
    pages/        Route-level page components
    types/        TypeScript types matching the API DTOs
  components/     Shared, reusable UI components
  layouts/        PublicLayout and AppLayout
  lib/            Axios instance, query client, utilities
  routes/         Router configuration
```

### Conventions

- One component per file; PascalCase file names matching the component (`AccountForm.tsx`); hooks in `useX.ts`
- Function components and hooks only; no class components
- No `any` — type API responses using types that mirror the backend DTOs
- All HTTP calls go through the shared Axios instance in `lib/` (base URL from an env variable, JWT attached via an interceptor, 401 handled centrally)
- Server data lives in TanStack Query, not in `useState` or global stores; invalidate relevant queries after mutations
- Protected routes redirect unauthenticated users to the login page
- Money is displayed using `Intl.NumberFormat` with a consistent currency format; never do floating-point arithmetic for totals on the client when the server can compute them
- Loading states show a spinner; empty states show a descriptive message (e.g., "No accounts yet"); errors show a user-friendly message
- Destructive actions (delete) require a confirmation (DaisyUI modal) before executing
- Style with Tailwind utilities and DaisyUI components; define income and expense colors once in the Tailwind/DaisyUI theme rather than hardcoding them
- Use the public layout for login/register and the app layout for authenticated pages

## Naming Conventions

- **C# namespaces** — Match folder structure: `FinanceTracker.Api.Features.Accounts.Create`
- **C# files** — PascalCase matching the type name
- **React components and types** — PascalCase; variables, functions, hooks — camelCase
- **JSON** — camelCase property names (ASP.NET Core default)
- **Routes** — kebab-case, plural resources (e.g., `/api/accounts`, `/api/transactions`, `/api/budgets`)

## Database

- Uses **EF Core with the SQLite provider** (`Microsoft.EntityFrameworkCore.Sqlite`), configured in `Program.cs`
- The connection string lives in `appsettings.json` under `ConnectionStrings:DefaultConnection` (e.g., `Data Source=financetracker.db`)
- The `.db` file is git-ignored; never commit it
- Schema is managed with **EF Core migrations** (`dotnet ef migrations add <Name>`, `dotnet ef database update`) — do not use `EnsureCreated()`
- Apply pending migrations on startup, then call `SeedData.InitializeAsync()` to populate sample data (default categories, a sample account, and a few transactions) in development
- `ApplicationDbContext` extends `IdentityDbContext<ApplicationUser>`
- Add new `DbSet<T>` properties for new entities, and configure relationships, indexes, and value converters in `OnModelCreating`
- Remember SQLite limitations: no native `decimal` or `DateTimeOffset` ordering/aggregation, and limited `ALTER TABLE` support, which can affect migrations

## When Adding a New Feature

Use the Accounts feature as the template.

**Backend**

1. Create entity in `Features/{Entity}/Entity/`
2. Create DTOs in `Features/{Entity}/Dto/`
3. Create use case folders with Command/Query, Handler, Validator, and Endpoint (one type per file)
4. Add a `Map{Entity}Endpoints` extension method that maps the feature's route group, and call it from `Program.cs`
5. Add `DbSet<T>` to `ApplicationDbContext` and configure the entity
6. Add an EF Core migration and update the database
7. Add seed data if needed

**Frontend**

8. Add TypeScript types in `features/{entity}/types/`
9. Add API functions and TanStack Query hooks in `features/{entity}/api/`
10. Build components and pages in `features/{entity}/`
11. Add the route in `routes/` and a navigation link in the app layout

## Git Commits

- Show me the proposed commit message and wait for my approval before committing
- Do NOT add a `Co-authored-by` trailer (or any other trailer) to commit messages
