---
name: add-entity
description: Scaffold a new entity with model, DbContext config, migration, service, controller, and test
---

# Add Entity: $ARGUMENTS

Scaffold the complete stack for a new entity named **$ARGUMENTS**.

## Checklist — follow in order

1. **Model** — Create `src/ClientPortal.Api/Models/$ARGUMENTS.cs`
   - Add properties with appropriate types
   - Use `required` for non-nullable strings
   - Add navigation properties if related to existing entities

2. **DbContext** — Update `src/ClientPortal.Api/Data/AppDbContext.cs`
   - Add `DbSet<$ARGUMENTS>` property
   - Add fluent API configuration in `OnModelCreating`
   - Add indexes on foreign keys and unique fields

3. **Service Interface** — Create `src/ClientPortal.Api/Services/I${ARGUMENTS}Service.cs`
   - Standard CRUD: GetAllAsync, GetByIdAsync, CreateAsync, UpdateAsync, DeleteAsync
   - Add filtered queries if entity has a parent (e.g., GetByParentIdAsync)

4. **Service Implementation** — Create `src/ClientPortal.Api/Services/${ARGUMENTS}Service.cs`
   - Implement all interface methods using AppDbContext
   - Use async/await for all database operations

5. **Controller** — Create `src/ClientPortal.Api/Controllers/${ARGUMENTS}sController.cs`
   - Follow REST conventions from `.claude/rules/api-design.md`
   - Use nested route if entity has a parent

6. **Register in DI** — Update `src/ClientPortal.Api/Program.cs`
   - Add `builder.Services.AddScoped<I${ARGUMENTS}Service, ${ARGUMENTS}Service>();`

7. **Test** — Create `tests/ClientPortal.Tests/Services/${ARGUMENTS}ServiceTests.cs`
   - Use InMemory database
   - Test CreateAsync, GetByIdAsync (found + not found), DeleteAsync

8. **Migration** — Run: `cd src/ClientPortal.Api && dotnet ef migrations add Add$ARGUMENTS`

9. **Verify** — Run: `dotnet build src/ClientPortal.Api/ && dotnet test tests/ClientPortal.Tests/`

10. **Commit** — Stage all new/modified files and commit
