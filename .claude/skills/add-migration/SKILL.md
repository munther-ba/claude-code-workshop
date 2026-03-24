---
name: add-migration
description: Generate and apply an EF Core migration with validation
---

# Add Migration: $ARGUMENTS

Generate and validate an EF Core migration named **$ARGUMENTS**.

## Steps

1. **Check for pending changes**
   Run: `cd src/ClientPortal.Api && dotnet ef migrations has-pending-model-changes`
   If no pending changes, stop and report "No model changes detected."

2. **Generate migration**
   Run: `cd src/ClientPortal.Api && dotnet ef migrations add $ARGUMENTS`
   Verify: Migration files created in `Migrations/`

3. **Review generated SQL**
   Run: `cd src/ClientPortal.Api && dotnet ef migrations script --idempotent`
   Check: SQL looks correct, no destructive operations (DROP TABLE/COLUMN) unless intended

4. **Apply to dev database**
   Run: `cd src/ClientPortal.Api && dotnet ef database update`
   Verify: Command succeeds without errors

5. **Verify build**
   Run: `dotnet build src/ClientPortal.Api/`
   Expected: BUILD SUCCEEDED

6. **Report** — List what was created/modified in the migration
