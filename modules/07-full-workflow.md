# Module 07 — Full Agentic Workflow

**Objective**: Execute a complete feature development cycle using every Claude Code feature — Plan Mode, agents, MCP, skills, and a final git commit — on a single meaningful feature.
**Estimated time**: 45 minutes
**Prerequisites**: ALL previous modules completed. MCP must be working (Module 05). Docker must be running with migrations applied.

---

## Concepts

### Putting It All Together

In the previous modules you learned each feature in isolation. This module shows how they work together in a real development session.

The workflow you will follow:

1. **Plan Mode** — Read the codebase to understand patterns before writing any code
2. **@api-designer** — Spec the new endpoint
3. **@db-architect + MCP** — Validate the query strategy against the live database
4. **Implementation** — Write the actual code
5. **/review** — Code review against team standards
6. **Commit** — Create a git commit with a meaningful message

### What Is Plan Mode?

Plan Mode is a read-only mode in Claude Code. When active, Claude can read files and run read-only commands (like `git log`, `dotnet ef migrations list`), but it **cannot** write or edit any files.

You enter and exit Plan Mode by pressing **Shift+Tab**.

Use Plan Mode for the investigation phase of a feature — understand the codebase, identify patterns, plan the approach — before switching to Normal Mode and actually making changes. This prevents Claude from making premature changes before it fully understands the context.

### The Feature: Dashboard Summary Endpoint

You will build: `GET /api/dashboard`

This endpoint returns a portfolio summary for the authenticated broker:
- Total number of clients
- Total number of accounts
- Total portfolio value (sum of all account balances)
- Number of transactions in the last 30 days

This requires joining data across three tables (Clients, Accounts, Transactions) — a non-trivial query that benefits from `@db-architect`'s analysis.

---

## What You'll Build

- `src/ClientPortal.Api/Services/IDashboardService.cs`
- `src/ClientPortal.Api/Services/DashboardService.cs`
- `src/ClientPortal.Api/Controllers/DashboardController.cs`
- Registration in `Program.cs`
- A git commit with the complete feature

---

## Steps

### Step 1 — Enter Plan Mode

Start a Claude Code session:

```bash
claude
```

Press **Shift+Tab** to enter Plan Mode.

You should see an indicator that Plan Mode is active (the prompt or header may show `[Plan Mode]` or similar).

In Plan Mode, tell Claude:

```
I want to add a dashboard summary endpoint: GET /api/dashboard. Before we write any code, help me understand the existing patterns. Read the existing controllers and services to understand the structure.
```

Claude will read:
- `ClientsController.cs`, `AccountsController.cs`, `TransactionsController.cs`
- `IClientService.cs`, `ClientService.cs`
- `IAccountService.cs`, `AccountService.cs`
- `AppDbContext.cs`

Because you are in Plan Mode, Claude is reading — not writing. This is the investigation phase.

---

### Step 2 — Ask Claude to Identify Patterns

Still in Plan Mode, ask:

```
Based on what you've read, what patterns should the new DashboardController and DashboardService follow? Describe the structure before we write any code.
```

Claude should describe:
- File-scoped namespaces
- Constructor injection pattern
- Service interface + implementation pair
- Thin controller (no business logic)
- `async Task<IActionResult>` return type
- Correct HTTP status code for a GET endpoint (200 OK)

This is Claude planning the approach using the patterns it observed.

---

### Step 3 — Consult the API Designer Agent

Still in Plan Mode, ask:

```
@api-designer design the response schema for GET /api/dashboard. What properties should the response object have and what types?
```

The api-designer agent (read-only tools in Plan Mode — no writes can happen) should suggest a response DTO:

```csharp
public class DashboardSummaryDto
{
    public int TotalClients { get; set; }
    public int TotalAccounts { get; set; }
    public decimal TotalPortfolioValue { get; set; }
    public int RecentTransactionCount { get; set; }
}
```

Or a similar structure. The key is that the design is **proposed and agreed on** before any code is written.

---

### Step 4 — Consult the Database Architect Agent

Still in Plan Mode, ask:

```
@db-architect what is the most efficient query strategy for the dashboard summary? We need: total clients count, total accounts count, sum of all account balances, and count of transactions in the last 30 days. Check the existing schema and any indexes.
```

The db-architect agent will:
1. Read the migration to understand the schema
2. Use MCP to query the live database for index information
3. Recommend a query strategy

It may suggest:
- Separate `COUNT` queries vs. a single query with multiple aggregates
- Whether the `ExecutedAt` column on Transactions needs an index for the 30-day window query
- Whether the query should use EF Core LINQ or raw SQL for performance

---

### Step 5 — Exit Plan Mode

Press **Shift+Tab** to exit Plan Mode and return to Normal Mode.

You should see the mode indicator return to normal. Now Claude can create and edit files.

---

### Step 6 — Implement the Feature

Tell Claude:

```
Now implement the dashboard endpoint following the patterns we discussed. Create:
1. IDashboardService with a GetSummaryAsync method
2. DashboardService implementing the query using EF Core
3. DashboardController with GET /api/dashboard returning the summary
4. Register DashboardService in Program.cs
```

Claude will create the files. Watch the hooks fire:
- As each `.cs` file is written, the PostToolUse hook runs `dotnet format` on it
- If Claude accidentally tries to edit a migration file, the PreToolUse hook blocks it

---

### Step 7 — Verify the Build

After Claude finishes, verify the project builds:

```bash
dotnet build src/ClientPortal.Api/
```

Expected:
```
Build succeeded.
0 Warning(s)
0 Error(s)
```

If there are errors, share them with Claude:

```
The build failed with these errors: [paste errors]. Please fix them.
```

---

### Step 8 — Run the Review Skill

Stage the new files:

```bash
git add src/ClientPortal.Api/Services/IDashboardService.cs
git add src/ClientPortal.Api/Services/DashboardService.cs
git add src/ClientPortal.Api/Controllers/DashboardController.cs
git add src/ClientPortal.Api/Program.cs
```

Run the review skill:

```
/review
```

The review skill will:
1. Run `git diff --cached --name-only` to find the staged files
2. Pass them to `@code-reviewer`
3. `@code-reviewer` (using Haiku model) will check all conventions
4. Report `APPROVED` or `CHANGES REQUESTED`

If `CHANGES REQUESTED`, ask Claude to fix the specific issues the reviewer found, then re-stage and re-run `/review`.

---

### Step 9 — Test the Endpoint Manually

Run the application:

```bash
dotnet run --project src/ClientPortal.Api/
```

In another terminal, call the endpoint:

```bash
curl http://localhost:5000/api/dashboard
```

Expected response:
```json
{
  "totalClients": 0,
  "totalAccounts": 0,
  "totalPortfolioValue": 0.00,
  "recentTransactionCount": 0
}
```

(Numbers will be 0 if the database is empty — that is correct behavior.)

---

### Step 10 — Create the Commit

Back in the Claude Code session, ask:

```
Create a git commit for the dashboard endpoint. Write a meaningful commit message describing what was added and why.
```

Claude will:
1. Verify the staged files
2. Write a commit message that describes the change
3. Run `git commit`

A good commit message might be:
```
feat: add GET /api/dashboard summary endpoint

Returns aggregate portfolio statistics including client count,
account count, total portfolio value, and recent transaction
activity for the last 30 days.
```

---

### Step 11 — Observe the Stop Hook

Exit the session:

```
exit
```

The Stop hook fires and runs `dotnet build`. You see the last 5 lines of build output confirming the project is clean.

---

## Exercise

Complete the full workflow without referring back to these steps:

1. Start Claude Code
2. Enter Plan Mode, investigate, consult agents
3. Exit Plan Mode, implement the feature
4. Run `/review` and address any issues
5. Create a commit with a meaningful message

Time yourself. A developer familiar with Claude Code can complete this workflow in under 15 minutes.

---

## Success Criteria

- A commit exists containing the dashboard endpoint (IDashboardService, DashboardService, DashboardController)
- The project builds with no errors after the commit
- `/review` returns `APPROVED` (or all `CHANGES REQUESTED` items were fixed)
- `curl http://localhost:5000/api/dashboard` returns a valid JSON response
- You used Plan Mode for investigation before switching to Normal Mode for implementation
- You consulted at least one agent (@api-designer or @db-architect) during the design phase

---

## What You Learned

- Plan Mode (Shift+Tab) gives Claude read-only access for investigation before writing any code
- Consulting `@api-designer` before writing helps agree on the API shape upfront
- Consulting `@db-architect` with MCP active lets Claude analyze the query strategy against real data
- The `/review` skill automates the code review step using `@code-reviewer`
- The full workflow — plan, design, implement, review, commit — is faster with Claude Code than manual development because each step is augmented by a specialised tool
- Hooks run automatically throughout: formatting on write, protection on protected files, build check on exit
