# Finance Tracker

A personal finance application for managing income, expenses, budgets, and financial activities. The goal is a simple, secure, maintainable, and testable MVP.

The project currently consists of a backend API. The frontend has not been started yet.

## Tech Stack

- **Backend:** C# / .NET 10, ASP.NET Core Web API, Entity Framework Core, FluentValidation
- **Database:** PostgreSQL (Docker)
- **Frontend (planned):** React, TypeScript, Vite, Tailwind CSS, daisyUI
- **Testing:** xUnit

## Progress

### Done

- [x] Backend setup with Vertical Slice Architecture
- [x] Custom Mediator (CQRS) and Result Pattern
- [x] Validation pipeline with FluentValidation
- [x] PostgreSQL with EF Core migrations
- [x] Seeded default income and expense categories
- [x] Transactions API: create, get all, get by ID, update, delete
- [x] Categories API: create, get all, get by ID, update, deactivate
- [x] Budgets API: create, get by month, update, delete
- [x] Unit tests for handlers and validators
- [x] Local dev script (`tools/finance.sh`)

### Not Started

- [ ] Frontend

## Requirements

| Requirement | Notes |
| --- | --- |
| [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0) | Version `10.0.405` or a later `10.0.4xx` patch (see `global.json`) |
| [Docker](https://docs.docker.com/get-docker/) with Docker Compose | Runs the PostgreSQL database; Docker must be running |
| EF Core CLI (`dotnet-ef`) | Applies database migrations: `dotnet tool install --global dotnet-ef` |
| Bash (macOS, Linux, or WSL) | Runs `tools/finance.sh` |

Ports `5432` (database) and `5116` (API) must be free.

## Getting Started

Run all commands from the repository root.

### 1. Configure the database

```bash
cp .env.example tools/Database/.env
```

Open `tools/Database/.env` and replace `change-me` with your own password.

### 2. Set the API connection string

The API reads its connection string from .NET user secrets. Use the same database name, user, and password as in `tools/Database/.env`.

```bash
dotnet user-secrets set "ConnectionStrings:Default" \
  "Host=localhost;Port=5432;Database=finance_tracker;Username=finance;Password=<your-password>" \
  --project src/Finance.Api
```

### 3. Start the database and apply migrations

```bash
./tools/finance.sh start db
dotnet ef database update --project src/Finance.Api
```

### 4. Start the API

```bash
./tools/finance.sh start api
```

The API runs in the background at `http://localhost:5116`. Logs are written to `tools/.run/api.log`.

After the first setup, `./tools/finance.sh start` starts both the database and the API. Run the migration command again whenever new migrations are added.

### Other commands

| Command | Description |
| --- | --- |
| `./tools/finance.sh stop` | Stops the API and database; data is kept |
| `./tools/finance.sh reset` | Stops everything and **deletes all database data** |
| `./tools/finance.sh help` | Shows all commands and targets |
| `dotnet test finance-tracker.slnx` | Runs the tests |

## API

| Method | Endpoint | Description |
| --- | --- | --- |
| `POST` | `/api/transactions` | Create a transaction |
| `GET` | `/api/transactions` | List all transactions |
| `GET` | `/api/transactions/{id}` | Get a transaction |
| `PUT` | `/api/transactions/{id}` | Update a transaction |
| `DELETE` | `/api/transactions/{id}` | Delete a transaction |
| `POST` | `/api/categories` | Create a category |
| `GET` | `/api/categories?type={type}&includeInactive={bool}` | List categories; both filters are optional |
| `GET` | `/api/categories/{id}` | Get a category |
| `PUT` | `/api/categories/{id}` | Update a category |
| `DELETE` | `/api/categories/{id}` | Deactivate a category |
| `POST` | `/api/budgets` | Create a monthly budget for an expense category |
| `GET` | `/api/budgets?month={yyyy-MM-dd}` | List the budgets of a month |
| `PUT` | `/api/budgets/{id}` | Update a budget's amount |
| `DELETE` | `/api/budgets/{id}` | Delete a budget |

Each expense category can have one budget per month. When creating a budget, `month` must be the first day of the month. When listing budgets, any date within the month works. Only the amount of a budget can be updated, and deleting a budget removes it permanently.

In development, the OpenAPI document is available at `http://localhost:5116/openapi/v1.json`.

Example request, using the seeded **Food** category (`type`: `0` = income, `1` = expense):

```bash
curl -i -X POST http://localhost:5116/api/transactions \
  -H "Content-Type: application/json" \
  -d '{"amount":150.00,"type":1,"date":"2026-01-15","categoryId":"8f1c2a4e-1b6d-4f3a-9c21-5a7e0d2b1003","note":"Lunch"}'
```

Set a budget for the same category, then list that month's budgets:

```bash
curl -i -X POST http://localhost:5116/api/budgets \
  -H "Content-Type: application/json" \
  -d '{"amount":5000.00,"month":"2026-01-01","categoryId":"8f1c2a4e-1b6d-4f3a-9c21-5a7e0d2b1003"}'

curl -i "http://localhost:5116/api/budgets?month=2026-01-01"
```

Update or delete a budget, replacing `<budget-id>` with the ID returned when it was created:

```bash
curl -i -X PUT http://localhost:5116/api/budgets/<budget-id> \
  -H "Content-Type: application/json" \
  -d '{"amount":6000.00}'

curl -i -X DELETE http://localhost:5116/api/budgets/<budget-id>
```
