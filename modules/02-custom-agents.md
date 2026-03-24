# Module 02 — Custom Agents

**Objective**: Understand what agents are, how their frontmatter controls model selection and tool access, and how to invoke them for specialised tasks.
**Estimated time**: 25 minutes
**Prerequisites**: Module 01b completed — you understand rules and have explored the project structure.

---

## Concepts

### What Is an Agent?

An agent is a specialised Claude configuration scoped to a specific role. While a regular Claude Code session is a generalist that can do anything, an agent is opinionated:

- It has a defined **role** (database architect, API designer, code reviewer)
- It has a specific **model** (Haiku for speed, Sonnet for design work)
- It has a **restricted tool set** (some agents can only read files, others can run Bash commands)
- It has a **system prompt** that shapes its personality and focus

You invoke an agent by typing `@agent-name` in your Claude Code session.

### The Agent Frontmatter

Each agent file in `.claude/agents/` starts with YAML frontmatter:

```markdown
---
name: db-architect
description: EF Core schema design, migrations, indexes, query optimization
model: sonnet
tools:
  - Read
  - Grep
  - Bash
---
```

- **name**: how you invoke the agent (`@db-architect`)
- **description**: shown when Claude decides which agent to recommend
- **model**: which Claude model handles this agent's requests
- **tools**: the tools this agent is allowed to use

The `tools` list is a security and focus boundary. An agent not listed with `Write` or `Edit` literally cannot modify files.

### Model Selection Strategy

The workshop uses two models:

| Model | Used For | Why |
|---|---|---|
| `haiku` | code-reviewer | Fast and cheap — it just reads files and reports issues, no heavy reasoning needed |
| `sonnet` | db-architect, api-designer | More capable — these agents make design decisions that affect the whole system |

Choosing the right model per agent is a cost-performance optimisation. A code review on a 50-line change does not need the same model as designing a new database schema.

---

## What You'll Build

No new files. You will explore the three existing agent files and invoke them in a session.

---

## Steps

### Step 1 — Explore the Agents Directory

```bash
ls .claude/agents/
```

Output:
```
api-designer.md
code-reviewer.md
db-architect.md
```

---

### Step 2 — Read the db-architect Agent

```bash
cat .claude/agents/db-architect.md
```

Key observations:
- **model: sonnet** — uses the full Sonnet model for database design decisions
- **tools: Read, Grep, Bash** — can read files, search code, and run shell commands
- Its role is to **advise and analyze** — it explicitly states it does NOT edit source code files directly
- It CAN run `dotnet ef` commands via Bash (inspect migrations, generate SQL scripts)

The agent's system prompt says: *"You advise and analyze — you do NOT edit source code files directly."* This is a soft constraint written into the instructions. Combined with the fact that `Write` and `Edit` are not in its tool list, it has both a semantic and technical boundary against modifying files.

---

### Step 3 — Read the api-designer Agent

```bash
cat .claude/agents/api-designer.md
```

Key observations:
- **model: sonnet** — design decisions need the capable model
- **tools: Read, Write, Edit, Grep** — this agent CAN create and modify files
- It is constrained to `Controllers/` and `Services/` directories (soft constraint in instructions)
- It explicitly CANNOT run shell commands — no `dotnet` commands allowed
- If a migration is needed, it describes the schema change and defers to `@db-architect`

Notice how the tool list does NOT include `Bash`. The api-designer can write code, but it cannot build, test, or migrate the database. That's intentional — it designs, not operates.

---

### Step 4 — Read the code-reviewer Agent

```bash
cat .claude/agents/code-reviewer.md
```

Key observations:
- **model: haiku** — code review is mechanical (check conventions), not creative
- **tools: Read, Grep** — read-only, cannot create or modify any files
- Its output format is structured: File, Line, Issue, Fix — and ends with `APPROVED` or `CHANGES REQUESTED`

This agent is the most constrained. It has no write access, no bash access, and uses the cheapest model. This is intentional — code review should be fast and cheap.

---

### Step 5 — Compare the Three Agents Side by Side

| Property | db-architect | api-designer | code-reviewer |
|---|---|---|---|
| Model | sonnet | sonnet | haiku |
| Can read files | Yes | Yes | Yes |
| Can write files | No | Yes | No |
| Can run Bash | Yes | No | No |
| Primary purpose | Schema/query advice | Create controllers + services | Review code against standards |

---

### Step 6 — Invoke the db-architect Agent

Start a Claude Code session:

```bash
claude
```

Ask the database architect:

```
@db-architect suggest indexes for the Transaction table
```

Watch what the agent does:
1. It reads the `Transaction` model to understand the schema
2. It may run `dotnet ef migrations list` or read migration files to see what indexes already exist
3. It will analyze foreign keys and query patterns
4. It will suggest specific indexes with reasoning

Expected suggestions should include:
- An index on `AccountId` (foreign key — already required by `ef-core-patterns.md`)
- Possibly an index on `ExecutedAt` for time-range queries
- Possibly an index on `Type` if filtered queries are expected

**Importantly**: the agent will describe the indexes — it will NOT edit `AppDbContext.cs` itself, because `Write` and `Edit` are not in its tool list.

---

### Step 7 — Try to Make db-architect Edit a File

In the same session, ask:

```
@db-architect please update AppDbContext.cs to add those indexes
```

The agent should decline or explain it cannot make direct edits. It will describe what changes to make so you or the api-designer can implement them.

This is the tool boundary in action.

---

### Step 8 — Invoke the code-reviewer Agent

Ask:

```
@code-reviewer review the ClientsController.cs file
```

The agent should read `src/ClientPortal.Api/Controllers/ClientsController.cs` and check:
1. Naming conventions (PascalCase, Async suffix)
2. Correct HTTP status codes
3. Thin controller pattern (no business logic)
4. Proper use of constructor injection

It will output a structured review ending with `APPROVED` or `CHANGES REQUESTED`.

---

## Exercise

Start a fresh Claude Code session and run:

```
@db-architect suggest indexes for the Transaction table
```

Observe:
1. Which files does the agent read?
2. Does it try to run any `dotnet ef` commands?
3. Does it attempt to edit any files?
4. Does it give a reasoned recommendation with specific index names?

If the agent reads schema files and gives recommendations without editing code, and optionally runs EF commands to inspect the database state, the agent is working within its constraints.

---

## Success Criteria

- You can explain what the `tools` frontmatter in an agent file controls
- You understand why `code-reviewer` uses `haiku` and `db-architect` uses `sonnet`
- When you ask `@db-architect` to suggest indexes, it analyzes the schema without editing files
- When you ask `@code-reviewer` to review a controller, it gives structured feedback and cannot modify files
- All 3 agents respond appropriately within their defined tool constraints

---

## What You Learned

- Agents are specialised Claude configurations defined in `.claude/agents/` as Markdown files with frontmatter
- The `tools` list in frontmatter is a real technical boundary — not just a guideline
- Model selection per agent is a deliberate cost-performance decision
- The three agents in this project cover three distinct roles: schema design (db-architect), code generation (api-designer), and quality review (code-reviewer)
- Invoking an agent with `@agent-name` in a session scopes the response to that agent's role and permissions
