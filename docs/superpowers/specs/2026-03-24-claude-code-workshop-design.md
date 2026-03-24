# Claude Code Workshop — Design Spec

**Date**: 2026-03-24
**Status**: Reviewed
**Author**: Munther + Claude

## Purpose

A teaching repository that demonstrates Claude Code's agentic capabilities (agents, skills, hooks, MCP, worktrees, workflows) through a progressive, hands-on course. The .NET broker client portal backend serves as the example domain — not production code.

## Target Audience

.NET backend developers with zero Claude Code experience. After completing all modules, each developer can:

1. Configure any .NET project for agentic coding (CLAUDE.md, agents, skills, hooks, MCP)
2. Run multi-agent workflows (design → plan → implement → review → PR)
3. Use parallel agents and worktrees for concurrent feature development
4. Reference this repo for patterns and copy them into real projects

## Domain Model

Minimal CRUD for a broker client portal:

- **Client** — name, email, phone, created_at
- **Account** — client_id (FK), account_number, type (cash/margin), balance, opened_at
- **Transaction** — account_id (FK), type (deposit/withdrawal/trade), amount, description, executed_at

Relationships: Client 1→N Account 1→N Transaction

## Tech Stack

- .NET 8 Web API
- Entity Framework Core (code-first)
- PostgreSQL
- xUnit for tests

## Architecture

Simple layered: Controllers → Services → EF DbContext. No CQRS, no MediatR, no over-engineering. Just enough structure for agents to reason about boundaries.

## Concepts Primer

Key terms used throughout this workshop:

- **Claude Code** — Anthropic's CLI tool that acts as an AI coding assistant in your terminal
- **CLAUDE.md** — A markdown file that tells Claude about your project (stack, conventions, commands). Think of it as onboarding docs for your AI teammate
- **Agents** — Specialized Claude configurations scoped to a role (e.g., "database architect"). Each agent has its own model, tools, and instructions
- **Skills** — Reusable workflow recipes (like scripts) that Claude follows step-by-step. Invoked with `/skill-name`
- **Hooks** — Shell commands that run automatically at lifecycle points (before/after edits, on session start). Deterministic guardrails Claude cannot override
- **MCP (Model Context Protocol)** — An open standard that connects Claude to external tools and data sources (databases, GitHub, APIs)
- **Worktrees** — Git feature that lets you work on multiple branches simultaneously in separate directories. Claude uses these for parallel agent work
- **Plan Mode** — Read-only mode where Claude explores your codebase without making changes. Use it to investigate before committing to implementation (toggle with Shift+Tab)
- **Subagents** — Child agents dispatched by a parent agent to handle subtasks in isolation, keeping the main conversation context clean

## Module Design

### Module 00 — Prerequisites
**Objective**: Environment ready to go
**Estimated time**: 15-20 minutes
**Contents**:
- Install Claude Code CLI (`npm install -g @anthropic-ai/claude-code`)
- Install .NET 8 SDK
- Install/run PostgreSQL via Docker Compose (included in repo as `docker-compose.yml`)
- Verify all tools: `claude --version`, `dotnet --version`, `psql --version`
- 5-minute intro: what is agentic coding, how Claude Code works
- Read the Concepts Primer above

### Module 01a — Your First Session
**Objective**: Scaffold project + understand CLAUDE.md
**Estimated time**: 20-30 minutes
**Builds**:
- .NET 8 Web API project via Claude prompt
- `CLAUDE.md` describing: stack, conventions, folder structure, build/test commands
- Brief walkthrough of what CLAUDE.md does and why it matters

**Key lesson**: CLAUDE.md is how you teach Claude about YOUR project

**Success criteria**: You have a running .NET Web API (`dotnet run` works) and a CLAUDE.md that Claude reads on every session

### Module 01b — Rules & First Entity
**Objective**: Add project rules and build first feature with Claude
**Estimated time**: 30-40 minutes
**Builds**:
- `.claude/rules/dotnet-conventions.md` — naming, async patterns, nullable refs
- `.claude/rules/ef-core-patterns.md` — migration conventions, DbContext patterns
- `.claude/rules/api-design.md` — REST conventions, response formats, error handling
- `Client` entity + controller + service as first exercise

**Key lesson**: Rules files scope Claude's behavior to specific file types and patterns

**Success criteria**: Client CRUD endpoints work (`GET /api/clients`, `POST /api/clients`), Claude followed the naming conventions from your rules

### Module 02 — Custom Agents
**Objective**: Create role-specific agents
**Estimated time**: 30-45 minutes
**Builds** (in `.claude/agents/`):
- `db-architect.md`:
  - Description: "EF Core schema design, migrations, indexes, query optimization"
  - Model: sonnet
  - Tools: Read, Grep, Bash
  - **Can do**: run `dotnet ef` migration commands, read schema files, search for entity configurations
  - **Cannot do**: edit source code directly, create files — it advises, you (or another agent) implement
  - Instructions: follow EF Core conventions from rules, always suggest indexes for FKs, prefer fluent API over attributes
- `api-designer.md`:
  - Description: "REST API endpoint design following team conventions"
  - Model: sonnet
  - Tools: Read, Write, Edit
  - **Can do**: read existing controllers for patterns, create/edit controller and service files
  - **Cannot do**: run shell commands, execute migrations — scoped to code authoring only
  - Instructions: follow REST rules, consistent response envelope, pagination pattern
- `code-reviewer.md`:
  - Description: "Code review against team standards"
  - Model: haiku (fast, cheap for review)
  - Tools: Read, Grep (read-only)
  - **Can do**: read any file, search codebase for patterns and anti-patterns
  - **Cannot do**: edit or create files — review only, no changes
  - Instructions: check naming, async usage, error handling, test coverage

**Exercise**: Use `@db-architect` to design Account and Transaction tables

**Key lesson**: Agents scope Claude's expertise and tool access per role

**Success criteria**: All 3 agent files are in `.claude/agents/`, you can invoke `@db-architect` and it responds with schema advice (not code edits)

### Module 03 — Skills & Workflows
**Objective**: Encode repeatable team processes
**Builds** (in `.claude/skills/`):
- `/add-entity <EntityName>`:
  - Creates: model class, DbContext configuration, migration, service interface + implementation, controller, unit test
  - Uses a checklist to ensure all steps are completed
  - Invokes `@db-architect` for schema decisions
- `/add-migration <MigrationName>`:
  - Checks for pending model changes
  - Generates EF Core migration
  - Applies to dev database
  - Verifies migration applied successfully
- `/review`:
  - Runs `@code-reviewer` agent against staged git changes
  - Outputs structured feedback: issues, suggestions, approval/rejection

**Exercise**: Use `/add-entity Transaction` to scaffold the full stack

**Key lesson**: Skills encode your team's repeatable workflows

**Estimated time**: 45-60 minutes
**Success criteria**: Running `/add-entity Transaction` scaffolds model, DbContext config, migration, service, controller, and test file — all following your rules

### Module 04 — Hooks & Automation
**Objective**: Add guardrails and automation
**Estimated time**: 20-30 minutes
**Builds** (in `.claude/settings.json`):
- `PostToolUse` (matcher: `Write|Edit`) → `dotnet format` auto-format
  - *Matchers filter hooks to trigger on specific tool calls. `Write|Edit` means this hook runs whenever Claude uses the Write or Edit tool.*
- `PreToolUse` (matcher: `Write|Edit`) → block edits to `appsettings.Production.json`, `Migrations/`
  - *A command hook returning exit code 2 blocks the tool call entirely.*
- `Stop` → `dotnet build` to catch compile errors after Claude finishes
- `PreToolUse` (matcher: `Write|Edit`) → warn on `.csproj` modifications

**Exercise**: Try to edit a protected file, observe the hook blocking it

**Key lesson**: Hooks give you deterministic guardrails Claude can't override

**Success criteria**: Editing a `.cs` file triggers auto-format; attempting to edit `appsettings.Production.json` is blocked with an error message

### Module 05 — MCP Integration
**Objective**: Connect Claude to real infrastructure
**Estimated time**: 30-45 minutes
**Builds** (in `.mcp.json`):
- PostgreSQL MCP server — query database, inspect schema, check indexes
- GitHub MCP server — read issues, create PRs, check CI status

Example `.mcp.json` structure:
```json
{
  "mcpServers": {
    "postgres": {
      "command": "npx",
      "args": ["-y", "@anthropic-ai/mcp-server-postgres", "postgresql://postgres:postgres@localhost:5432/clientportal"]
    },
    "github": {
      "command": "npx",
      "args": ["-y", "@anthropic-ai/mcp-server-github"],
      "env": { "GITHUB_TOKEN": "${GITHUB_TOKEN}" }
    }
  }
}
```

**Exercise**: Ask Claude to inspect the live DB schema and suggest a missing index

**Key lesson**: MCP connects Claude to your real infrastructure, not just code files

**Success criteria**: Claude can run a SQL query against your local PostgreSQL and return results in the conversation

**Note**: Module 07 requires MCP to be configured. Complete this module before attempting Module 07.

### Module 06 — Parallel Agents & Worktrees
**Objective**: Run concurrent feature development
**Builds**:
- 3 parallel features via worktrees:
  - Worktree A: Add pagination to Client list endpoint
  - Worktree B: Add filtering/search to Account endpoint
  - Worktree C: Add transaction history export endpoint
- Demonstrates: `claude --worktree`, `isolation: worktree` in agents, background subagent dispatch
- Each worktree inherits the project's agents, skills, hooks, and rules

**Exercise**: Run the parallel dispatch, observe 3 branches created simultaneously

**Key lesson**: Worktrees + agents = parallel development without merge conflicts

**Estimated time**: 30-40 minutes
**Success criteria**: 3 feature branches exist with independent changes, no merge conflicts

### Module 07 — Full End-to-End Workflow
**Objective**: Run the complete agentic workflow on a real feature
**Estimated time**: 90-120 minutes
**Prerequisites**: All previous modules completed (especially Module 05 — MCP must be configured)
**Scenario**: "Add a dashboard summary endpoint returning client portfolio stats"
**Steps**:
1. **Plan Mode** — press Shift+Tab to enter Plan Mode. Claude switches to read-only: it explores your codebase and asks questions without making changes. Use this to investigate existing patterns before committing to implementation.
2. **Design** — `@api-designer` specs the endpoint (request/response shape, query strategy)
3. **Schema** — `@db-architect` adds any needed DB views or optimized queries. Claude uses MCP to inspect the live database.
4. **Implement** — press Shift+Tab to return to Normal Mode. Code the feature using Claude with full tool access. Hooks auto-format and verify the build.
5. **Review** — `/review` checks the code against team standards using the code-reviewer agent
6. **PR** — Claude creates a GitHub PR via MCP with description and test plan

**Exercise**: Run the full workflow from initial prompt to merged PR

**Key lesson**: This is the day-to-day workflow — agents, skills, hooks, and MCP working together

**Success criteria**: A GitHub PR exists with the dashboard endpoint, passing build, and a review comment from the code-reviewer agent

## Repository Structure

```
claude-code-workshop/
├── CLAUDE.md
├── .claude/
│   ├── agents/
│   │   ├── db-architect.md
│   │   ├── api-designer.md
│   │   └── code-reviewer.md
│   ├── skills/
│   │   ├── add-entity/
│   │   │   └── SKILL.md
│   │   ├── add-migration/
│   │   │   └── SKILL.md
│   │   └── review/
│   │       └── SKILL.md
│   ├── settings.json
│   └── rules/
│       ├── dotnet-conventions.md
│       ├── ef-core-patterns.md
│       └── api-design.md
├── .mcp.json
├── src/
│   └── ClientPortal.Api/
│       ├── Controllers/
│       ├── Models/
│       ├── Services/
│       ├── Data/
│       │   ├── AppDbContext.cs
│       │   └── Migrations/
│       ├── Program.cs
│       └── ClientPortal.Api.csproj
├── tests/
│   └── ClientPortal.Tests/
├── modules/
│   ├── 00-prerequisites.md
│   ├── 01-your-first-session.md
│   ├── 02-custom-agents.md
│   ├── 03-skills-and-workflows.md
│   ├── 04-hooks-and-automation.md
│   ├── 05-mcp-integration.md
│   ├── 06-parallel-agents.md
│   └── 07-full-workflow.md
└── README.md
```

## Branch Strategy

- `main` — contains Module 00 + 01 completed state (starting point)
- Tags: `module-02-complete` through `module-07-complete` as checkpoints
- Developers can `git checkout module-03-complete` to jump to any module's finished state

## Infrastructure

- `docker-compose.yml` — PostgreSQL 16 pre-configured (port 5432, user: postgres, password: postgres, db: clientportal)
- Developers run `docker compose up -d` in Module 00 and forget about it

## Troubleshooting

The README will include a troubleshooting section covering:
- PostgreSQL MCP connection failures (check Docker is running, verify connection string)
- `dotnet ef` not found (install `dotnet tool install --global dotnet-ef`)
- Hooks not firing (verify `.claude/settings.json` syntax, check matcher names)
- Agent not found (verify file is in `.claude/agents/` with correct `.md` extension)
- MCP server timeout (check `npx` can download packages, verify network access)

## What This Repo Does NOT Cover

- Production deployment, CI/CD pipelines
- Authentication/authorization
- Complex business logic or domain-driven design
- Frontend or client-side code
- Performance testing or optimization

## Success Criteria

- A new developer can clone the repo, follow Module 00-01, and have their first Claude-assisted code in under 30 minutes
- Each module is completable in 30-60 minutes
- All Claude Code configs (.claude/, .mcp.json) are version-controlled and well-commented
- The repo serves as a long-term reference for agent/skill/hook patterns
