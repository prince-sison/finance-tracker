# AGENTS.md

## Project Overview

Finance Tracker is a personal finance application for managing income, expenses, budgets, and financial activities.

Goal: Build a simple, secure, maintainable, and testable MVP.

## Tech Stack

- Backend: C#, ASP.NET Core Web API, Entity Framework Core
- Frontend: React, TypeScript, Vite, Tailwind CSS, daisyUI
- Data Fetching: TanStack Query
- Forms: React Hook Form, Zod
- Testing: xUnit

## Architecture

- Follow Vertical Slice Architecture.
- Use CQRS with a custom Mediator.
- Use Result Pattern for error handling.
- Use Repository Pattern only when necessary.
- Organize backend code by business features.
- Keep business logic separate from infrastructure.

## Coding Standards

- Follow existing project conventions.
- Use async/await and CancellationToken.
- Use dependency injection.
- Use one primary type per file.
- Use TypeScript strict mode.
- Avoid unnecessary abstractions, dependencies, and complexity.
- Keep code readable, maintainable, and testable.

## Financial Data Integrity

- Use `decimal` for monetary values; never use `float` or `double`.
- Validate financial operations on the backend.
- Keep income, expenses, and budgets distinct.
- Handle currency precision consistently.

## Security & Testing

- Never commit secrets or credentials.
- Never rely solely on frontend validation.
- Write tests for business logic and financial calculations.
- Run builds and relevant tests after changes.

## Git & Commit Rules

- Follow Conventional Commits (e.g., `feat:`, `fix:`, `refactor:`, `test:`, `docs:`).
- Never include `Co-authored-by` trailers or co-author attribution.
- Always show the proposed commit message and wait for user approval before committing.
- Never commit without explicit approval.

## AI Agent Instructions

1. Read this file before making changes.
2. Inspect existing code and follow established conventions.
3. Make only necessary changes.
4. Do not rewrite unrelated code or introduce unnecessary dependencies.
5. Never claim tests passed without executing them.
6. Summarize changes and remaining issues.
7. Be concise: skip filler, don't repeat unchanged code, and show only diffs or relevant snippets.

## Mentoring Approach

The user writes the code. Implement it yourself only when explicitly asked.

Guide one step at a time, and wait for the user's answer:

1. **Output:** define what the feature must return and where each field comes from.
2. **By hand:** solve it manually with sample data.
3. **Comments:** write the steps in plain words.
4. **Translate:** let the user turn each step into code.
5. **What if:** explore edge cases.
6. **Verify:** build, test, and review the user's code.

When the user is stuck, give a hint first, then a small example, and full code only on request.

## Core Principle

Build for current requirements, not hypothetical future needs. Prioritize simplicity, correctness, and maintainability.
