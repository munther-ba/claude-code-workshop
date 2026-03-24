# Module 01b — Rules and Your First Entity Edit

**Objective**: Understand path-scoped rule files and see how they guide Claude when editing code.
**Estimated time**: 25 minutes
**Prerequisites**: Module 01a completed — you have had your first Claude Code session.

---

## Concepts

### What Are Rules?

Rules are Markdown files in `.claude/rules/` that contain coding conventions. Unlike CLAUDE.md (which is always loaded), rules are **path-scoped** — they only load when Claude is working on files that match the configured paths.

This is important: when Claude is editing a controller file, it automatically gets the API design conventions. When it is editing a model or migration, it gets the EF Core patterns. It does not load all rules for all files — only the relevant ones.

This keeps the context focused and prevents Claude from drowning in irrelevant guidance.

### The Frontmatter Format

Each rule file begins with YAML frontmatter:

```markdown
---
paths:
  - "src/**/*.cs"
  - "tests/**/*.cs"
---

# Rule content here...
```

The `paths` array is a list of glob patterns. If the file Claude is editing matches any of these patterns, this rule file is injected into Claude's context automatically.

### Why This Matters

Without rules, Claude would rely on general .NET knowledge and might:
- Use data annotations instead of fluent API for EF Core configuration
- Return `void` from service methods instead of `async Task`
- Name methods without the `Async` suffix
- Use `new List<T>()` instead of the collection expression `[]`

With rules, Claude is aligned to *your team's* conventions — not just generic best practices.

---

## What You'll Build

No new files. You will explore the existing rule files and observe how they influence Claude's code generation when adding a `Phone` field validation to the `Client` model.

---

## Steps

### Step 1 — Explore the Rules Directory

```bash
ls .claude/rules/
```

Output:
```
api-design.md
dotnet-conventions.md
ef-core-patterns.md
```

Three rule files, each scoped to different parts of the codebase.

---

### Step 2 — Read the .NET Conventions Rule

```bash
cat .claude/rules/dotnet-conventions.md
```

The frontmatter shows this rule applies to all `.cs` files:

```yaml
---
paths:
  - "src/**/*.cs"
  - "tests/**/*.cs"
---
```

The conventions it enforces:
- `PascalCase` for public members, `_camelCase` for private fields
- All async methods must end in `Async` suffix
- Use `required` keyword for non-nullable strings
- Use expression-bodied members for single-line methods
- File-scoped namespaces (`namespace X;` not `namespace X { }`)
- Collection expressions (`[]`) over `new List<T>()`)
- Nullable reference types (`string?`) — NRT is enabled

---

### Step 3 — Read the EF Core Patterns Rule

```bash
cat .claude/rules/ef-core-patterns.md
```

Frontmatter scopes this to models and data files:

```yaml
---
paths:
  - "src/**/Data/**"
  - "src/**/Models/**"
---
```

Key patterns:
- Use fluent API in `OnModelCreating` for all configuration (never data annotations)
- Always add indexes on foreign key columns
- Add unique indexes where appropriate (e.g., Email, AccountNumber)
- `DbSet<T>` as expression-bodied property: `public DbSet<T> Items => Set<T>();`
- Navigation properties: use `null!` for required refs, `[]` for collections
- Migrations: one per feature, descriptive names

---

### Step 4 — Read the API Design Rule

```bash
cat .claude/rules/api-design.md
```

Frontmatter scopes this to controllers only:

```yaml
---
paths:
  - "src/**/Controllers/**"
---
```

Key conventions:
- Route pattern: `api/[controller]` for top-level, `api/parents/{parentId}/children` for nested
- Plural nouns for resource names
- Correct HTTP status codes (200, 201 with CreatedAtAction, 204, 404)
- Controller methods: `GetAll`, `GetById`, `Create`, `Update`, `Delete`
- Thin controllers — business logic in services

---

### Step 5 — Look at the Current Client Model

```bash
cat src/ClientPortal.Api/Models/Client.cs
```

You will see:

```csharp
namespace ClientPortal.Api.Models;

public class Client
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public string? Phone { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Account> Accounts { get; set; } = [];
}
```

Notice how this already follows the conventions:
- File-scoped namespace
- `required` for non-nullable strings (`Name`, `Email`)
- `string?` for nullable (`Phone`)
- Collection expression `[]` for `Accounts`

---

### Step 6 — Ask Claude to Add Phone Validation

Start a Claude Code session:

```bash
claude
```

Ask Claude to add validation:

```
Add a validation attribute to the Phone property in the Client model — it should only accept strings matching E.164 format (e.g., +15551234567). Also update ClientsController.cs to return 400 if validation fails on Create/Update.
```

Watch what Claude does:
1. It reads `src/ClientPortal.Api/Models/Client.cs` — triggering the `ef-core-patterns.md` rule (since it matches `src/**/Models/**`)
2. It reads `src/ClientPortal.Api/Controllers/ClientsController.cs` — triggering the `api-design.md` rule

**Observe whether Claude follows these specific conventions from the rules:**

- Does it use data annotations (`[RegularExpression]`) or fluent API?
  - For a validation attribute in a controller context, data annotations on DTOs are acceptable. But if Claude adds EF configuration, it should use fluent API.
- Does the controller return `400 BadRequest` and not some other status code?
- Does any new service method Claude adds end in `Async`?
- Does it use `required` or `string?` correctly for any new properties?

---

### Step 7 — Review What Claude Generated

After Claude finishes, review the changes:

```bash
git diff src/ClientPortal.Api/Models/Client.cs
git diff src/ClientPortal.Api/Controllers/ClientsController.cs
```

Check:
- Are naming conventions followed (PascalCase, Async suffix)?
- Are HTTP status codes correct?
- Is the controller still thin (no business logic in the controller method)?

---

### Step 8 — Revert the Changes

This exercise is about observation, not production changes. Revert:

```bash
git checkout src/ClientPortal.Api/Models/Client.cs
git checkout src/ClientPortal.Api/Controllers/ClientsController.cs
```

---

## Exercise

Open a new Claude Code session. Ask Claude:

```
Without making any changes, tell me: if I were to add a new property `RiskProfile` (a required string) to the Client model, what conventions would you follow and why?
```

Claude should describe:
- Using `required string RiskProfile` (from the `required` keyword convention in `dotnet-conventions.md`)
- Using file-scoped namespace (already present)
- Not using data annotations for EF configuration — using fluent API in `AppDbContext` (from `ef-core-patterns.md`)

If Claude's answer references the conventions correctly without you spelling them out, the rules are working.

---

## Success Criteria

- You can explain what the `paths` frontmatter does in a rule file
- You understand why `ef-core-patterns.md` does NOT load when Claude edits a controller
- When Claude edits `Client.cs`, it follows the naming and async conventions from the rules
- When Claude edits `ClientsController.cs`, it follows the API design conventions from the rules

---

## What You Learned

- Rule files in `.claude/rules/` are injected into Claude's context automatically based on file paths
- The `paths` frontmatter in each rule file controls when that rule is loaded
- Rules enforce team conventions without requiring you to re-explain them every session
- The three rules in this project cover: .NET naming/style, EF Core patterns, and REST API design
- Path scoping keeps rules focused — a controller rule does not pollute a migration edit
