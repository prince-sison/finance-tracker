---
name: add-feature-slice
description: Add a backend feature or endpoint (command or query, handler, validator, endpoint, tests) to Finance.Api as a vertical slice. Use when adding or extending API features such as categories or budgets.
---

# Add a feature slice

Use `src/Finance.Api/Features/Transactions` as the reference implementation.

## Layout

```
Features/<Feature>/
  Entity/   Enums/   DTOs/
  <Action>/                          # Create, GetAll, GetById, Update, Delete
    <Action><Name>Command.cs         # or ...Query.cs
    <Action><Name>Handler.cs
    <Action><Name>Validator.cs       # commands that accept input
    <Action><Name>Endpoint.cs
```

Handlers, validators and endpoints are registered by assembly scanning. Do not edit `Program.cs` for them.

## Conventions

- **Command/query:** `sealed record` implementing `IRequest<Result<T>>`, or `IRequest<Result>` when there is no value.
- **Handler:** `sealed`, implements `IRequestHandler<,>`, injects `FinanceDbContext` directly, passes `CancellationToken` to every EF call.
- **Errors:** return `Result.Failure` with `Error.NotFound`, `Error.Validation` or `Error.Conflict` and a `"Subject.Reason"` code. Do not throw for expected failures.
- **Queries:** project into the DTO with `Select`.
- **DTOs:** request DTOs are `sealed class` with `required` properties; response DTOs are `sealed record`.
- **Validator:** `AbstractValidator<TCommand>`; end each rule with `OverridePropertyName("camelCaseName")`. It runs through `ValidationBehavior`, so do not call it from the handler. Database-dependent rules belong in the handler.
- **Endpoint:** `sealed`, implements `IEndpoint`, route `/api/<plural>`, sets `WithName`, `WithTags` and `Produces...` for each outcome. Only send the request and map the result: `TypedResults` on success, `result.Error.ToProblem()` on failure.

## Money

Use `decimal`. Validate with `PrecisionScale(18, 2, true)` plus the allowed range, and configure the column with `HasPrecision(18, 2)`.

## Schema changes

1. Put the entity in `Features/<Feature>/Entity` and add a `DbSet` to `FinanceDbContext`.
2. Add an `IEntityTypeConfiguration<T>` in `Infrastructure/Persistence/Configurations` (applied automatically).
3. Run `dotnet ef migrations add <Name> --project src/Finance.Api` and review the generated migration.

## Tests

Place them in `tests/Finance.Tests/Features/<Feature>/<Action>/`.

- Validators: use `TestValidate` (see `CreateTransactionValidatorTests`).
- Handlers: use in-memory SQLite (see `DeleteTransactionHandlerTests`).

## Finish

1. Run `dotnet build finance-tracker.slnx` and `dotnet test finance-tracker.slnx`.
2. Update the API table and Progress list in `README.md`.
3. Add the new requests to `tools/Postman/finance-tracker.postman_collection.json`.
