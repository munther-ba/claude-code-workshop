# Claude Code Workshop — Design Spec

**Date**: 2026-03-24
**Status**: Draft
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

## Module Design

### Module 00 — Prerequisites
**Objective**: Environment ready to go
**Contents**:
- Install Claude Code CLI (`npm install -g @anthropic-ai/claude-code`)
- Install .NET 8 SDK
- Install/run PostgreSQL (Docker option included)
- Verify all tools: `claude --version`, `dotnet --version`, `psql --version`
- 5-minute intro: what is agentic coding, how Claude Code works

### Module 01 — Your First Session
**Objective**: Scaffold project + understand CLAUDE.md
**Builds**:
- .NET 8 Web API project via Claude prompt
- `CLAUDE.md` describing: stack, conventions, folder structure, build/test commands
- `.claude/rules/dotnet-conventions.md` — naming, async patterns, nullable refs
- `.claude/rules/ef-core-patterns.md` — migration conventions, DbContext patterns
- `.claude/rules/api-design.md` — REST conventions, response formats, error handling
- `Client` entity + controller + service as first exercise

**Key lesson**: CLAUDE.md is how you teach Claude about YOUR project

### Module 02 — Custom Agents
**Objective**: Create role-specific agents
**Builds** (in `.claude/agents/`):
- `db-architect.md`:
  - Description: "EF Core schema design, migrations, indexes, query optimization"
  - Model: sonnet
  - Tools: Read, Grep, Bash
  - Instructions: follow EF Core conventions from rules, always suggest indexes for FKs, prefer fluent API over attributes
- `api-designer.md`:
  - Description: "REST API endpoint design following team conventions"
  - Model: sonnet
  - Tools: Read, Write, Edit
  - Instructions: follow REST rules, consistent response envelope, pagination pattern
- `code-reviewer.md`:
  - Description: "Code review against team standards"
  - Model: haiku (fast, cheap for review)
  - Tools: Read, Grep (read-only)
  - Instructions: check naming, async usage, error handling, test coverage

**Exercise**: Use `@db-architect` to design Account and Transaction tables

**Key lesson**: Agents scope Claude's expertise and tool access per role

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

### Module 04 — Hooks & Automation
**Objective**: Add guardrails and automation
**Builds** (in `.claude/settings.json`):
- `PostToolUse` (matcher: Write|Edit) → `dotnet format` auto-format
- `PreToolUse` (matcher: Write|Edit) → block edits to `appsettings.Production.json`, `Migrations/`
- `Stop` → `dotnet build` to catch compile errors after Claude finishes
- `PreToolUse` (matcher: Write|Edit) → warn on `.csproj` modifications

**Exercise**: Try to edit a protected file, observe the hook blocking it

**Key lesson**: Hooks give you deterministic guardrails Claude can't override

### Module 05 — MCP Integration
**Objective**: Connect Claude to real infrastructure
**Builds** (in `.mcp.json`):
- PostgreSQL MCP server — query database, inspect schema, check indexes
- GitHub MCP server — read issues, create PRs, check CI status

**Exercise**: Ask Claude to inspect the live DB schema and suggest a missing index

**Key lesson**: MCP connects Claude to your real infrastructure, not just code files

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

### Module 07 — Full End-to-End Workflow
**Objective**: Run the complete agentic workflow on a real feature
**Scenario**: "Add a dashboard summary endpoint returning client portfolio stats"
**Steps**:
1. **Plan Mode** — explore codebase, understand existing patterns (Shift+Tab to enter)
2. **Design** — `@api-designer` specs the endpoint (request/response shape, query strategy)
3. **Schema** — `@db-architect` adds any needed DB views or optimized queries
4. **Implement** — code the feature using Claude with full tool access
5. **Review** — `/review` checks the code against team standards
6. **PR** — Claude creates a GitHub PR with description and test plan

**Exercise**: Run the full workflow from initial prompt to merged PR

**Key lesson**: This is the day-to-day workflow — agents, skills, hooks, and MCP working together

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
