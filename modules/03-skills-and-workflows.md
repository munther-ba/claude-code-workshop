# Module 03 — Skills and Reusable Workflows

**Objective**: Understand what skills are, how they encode multi-step workflows, and how to invoke them with arguments.
**Estimated time**: 25 minutes
**Prerequisites**: Module 02 completed — you understand agents and can invoke them.

---

## Concepts

### What Is a Skill?

A skill is a **reusable workflow recipe**. Where an agent is a *person* with a role (the database architect, the reviewer), a skill is a *procedure* — a checklist of steps to accomplish a repeatable task.

Skills are invoked with a slash command: `/skill-name`. You can pass arguments after the name:

```
/add-entity Watchlist
/add-migration AddWatchlistTable
/review
```

### The SKILL.md Format

Each skill lives in a directory inside `.claude/skills/`. The directory contains a `SKILL.md` file that defines the steps Claude should follow.

The special variable `$ARGUMENTS` is replaced with whatever you type after the skill name. So when you type `/add-entity Watchlist`, every occurrence of `$ARGUMENTS` in the skill becomes `Watchlist`.

```markdown
---
name: add-entity
description: Scaffold a new entity with model, DbContext config, migration, service, controller, and test
---

# Add Entity: $ARGUMENTS

Scaffold the complete stack for a new entity named **$ARGUMENTS**.

## Checklist — follow in order

1. **Model** — Create `src/ClientPortal.Api/Models/$ARGUMENTS.cs`
...
```

### Why Skills Instead of Just Asking Claude?

When you ask Claude "add a new entity called Watchlist", Claude might:
- Forget the migration step
- Skip the unit test
- Register the service in DI but forget the interface
- Add them in the wrong order (migration before code compiles)

A skill encodes the **correct, complete, ordered checklist** so nothing is skipped. It is like a runbook that Claude follows methodically.

### The Checklist Pattern

The `add-entity` skill uses a numbered checklist. Claude follows it in order and checks off each step. This is important for tasks where order matters — you cannot run `dotnet ef migrations add` before the model and DbContext are updated, or the migration will be wrong.

---

## What You'll Build

No permanent files. You will invoke the `/add-entity` skill as a **demo** and observe what gets created — then revert afterward.

---

## Steps

### Step 1 — Explore the Skills Directory

```bash
ls .claude/skills/
```

Output:
```
add-entity
add-migration
review
```

Each skill is a directory, not a flat file.

```bash
ls .claude/skills/add-entity/
ls .claude/skills/add-migration/
ls .claude/skills/review/
```

Each contains a single `SKILL.md` file.

---

### Step 2 — Read the add-entity Skill

```bash
cat .claude/skills/add-entity/SKILL.md
```

The checklist has 10 steps, in order:

1. Create the Model file
2. Update DbContext (add `DbSet`, fluent API config, indexes)
3. Create the Service Interface
4. Create the Service Implementation
5. Create the Controller
6. Register the service in `Program.cs` DI container
7. Create the Unit Tests
8. Run the migration: `dotnet ef migrations add Add$ARGUMENTS`
9. Verify: `dotnet build` and `dotnet test`
10. Commit all new/modified files

Notice the ordering: code is written before the migration runs. The migration step (8) comes after all the code steps (1-7) because EF Core needs to see the new `DbSet` and fluent configuration before it can generate the correct migration SQL.

---

### Step 3 — Read the add-migration Skill

```bash
cat .claude/skills/add-migration/SKILL.md
```

This skill handles the case where you have made manual model changes and need to create a migration. Its steps:

1. Check for pending model changes: `dotnet ef migrations has-pending-model-changes`
2. Generate the migration
3. **Review the generated SQL** — check for unintended `DROP TABLE` or `DROP COLUMN` operations
4. Apply to dev database: `dotnet ef database update`
5. Verify the build
6. Report what was created

The SQL review step (3) is the most important safety step. EF Core can sometimes generate destructive migrations if you rename a property — it drops the old column and creates a new one, losing data. This step catches that before applying.

---

### Step 4 — Read the review Skill

```bash
cat .claude/skills/review/SKILL.md
```

This skill is a dispatcher:

1. Get staged changes: `git diff --cached --name-only`
2. Pass those files to the `@code-reviewer` agent
3. Collect and report the agent's findings

The review skill is how you trigger a code review without manually typing `@code-reviewer review file X, file Y, file Z`. It automates the git diff step and dispatches to the right agent.

---

### Step 5 — Understand How Skills Differ from Agents

| | Agent | Skill |
|---|---|---|
| Invoked with | `@agent-name` | `/skill-name` |
| What it is | A role/persona | A procedure/checklist |
| Accepts arguments | No | Yes (`$ARGUMENTS`) |
| Has tool restrictions | Yes | Inherits session tools |
| Can invoke agents | N/A | Yes (review skill invokes @code-reviewer) |

Skills can invoke agents. The `/review` skill delegates to `@code-reviewer`. This is how you compose the two features.

---

### Step 6 — Demo: Invoke the add-entity Skill

Start a Claude Code session:

```bash
claude
```

Invoke the skill:

```
/add-entity Watchlist
```

Claude will follow the checklist in `SKILL.md` step by step. Watch it:

1. Create `src/ClientPortal.Api/Models/Watchlist.cs`
2. Update `src/ClientPortal.Api/Data/AppDbContext.cs`
3. Create `src/ClientPortal.Api/Services/IWatchlistService.cs`
4. Create `src/ClientPortal.Api/Services/WatchlistService.cs`
5. Create `src/ClientPortal.Api/Controllers/WatchlistsController.cs`
6. Update `src/ClientPortal.Api/Program.cs`
7. Create `tests/ClientPortal.Tests/Services/WatchlistServiceTests.cs`
8. Run: `cd src/ClientPortal.Api && dotnet ef migrations add AddWatchlist`
9. Run: `dotnet build src/ClientPortal.Api/ && dotnet test tests/ClientPortal.Tests/`
10. Create a git commit

This can take several minutes — Claude is running real commands and waiting for real output.

---

### Step 7 — Observe the Output

As Claude works through the checklist, note:
- Does it follow the EF Core conventions from the rules (fluent API, not data annotations)?
- Does the service implementation use `async/await`?
- Does the controller use the correct HTTP status codes?
- Does the migration get created after the code is ready?

---

### Step 8 — Revert the Demo Changes

This was a demo. Revert everything:

```bash
git reset HEAD~1                        # Undo the commit Claude made
git checkout -- src/ tests/             # Revert all code changes
```

If Claude created a migration, also revert that:
```bash
git checkout -- src/ClientPortal.Api/Migrations/
```

And drop the Watchlist table if it was applied to the database:
```bash
cd src/ClientPortal.Api && dotnet ef database update <previous-migration-name>
```

Use `dotnet ef migrations list` to find the previous migration name.

---

## Exercise

In a Claude Code session, run:

```
/add-entity Watchlist
```

But this time, **observe specifically**:
1. What is the first file Claude creates?
2. At what step number does the migration run?
3. Does Claude run `dotnet build` before or after the migration?
4. Does the generated `WatchlistsController.cs` use `CreatedAtAction` for the POST endpoint?

Revert all changes when done.

---

## Success Criteria

- You can explain the difference between a skill and an agent
- You know that `$ARGUMENTS` in a SKILL.md is replaced by what you type after `/skill-name`
- The `/add-entity` skill scaffolds model, service, controller, test, and migration in the correct order
- The `/review` skill dispatches to the `@code-reviewer` agent
- The `/add-migration` skill includes a SQL review step to catch destructive changes

---

## What You Learned

- Skills are reusable workflow recipes invoked with `/skill-name`
- The `SKILL.md` file in each skill directory defines the steps Claude follows
- `$ARGUMENTS` is a variable replaced by whatever you pass after the skill name
- Skills enforce ordering — the migration step always comes after the code is written
- Skills can compose agents — the `/review` skill delegates review work to `@code-reviewer`
- The three skills in this project handle: scaffolding a new entity, adding a migration, and reviewing code
