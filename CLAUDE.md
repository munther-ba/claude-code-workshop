# Client Portal API — Claude Code Workshop

## Project Overview
A .NET 8 Web API for a broker client portal. This is a **teaching repository** demonstrating Claude Code's agentic features.

## Tech Stack
- .NET 8, C# 12
- Entity Framework Core (code-first) with PostgreSQL
- xUnit for unit tests

## Architecture
Simple layered: Controllers → Services → EF DbContext
- Models: `src/ClientPortal.Api/Models/`
- Services: `src/ClientPortal.Api/Services/` (interface + implementation)
- Controllers: `src/ClientPortal.Api/Controllers/`
- Data: `src/ClientPortal.Api/Data/` (DbContext + Migrations)

## Commands
- Build: `dotnet build src/ClientPortal.Api/`
- Test: `dotnet test tests/ClientPortal.Tests/`
- Run: `dotnet run --project src/ClientPortal.Api/`
- Add migration: `cd src/ClientPortal.Api && dotnet ef migrations add <Name>`
- Apply migration: `cd src/ClientPortal.Api && dotnet ef database update`

## Conventions
- See `.claude/rules/` for detailed conventions
- Use `async/await` for all database operations
- Use `required` keyword for non-nullable string properties
- Prefer expression-bodied members for single-line methods
