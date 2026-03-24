# Claude Code Workshop

Learn Claude Code's agentic features through a hands-on .NET project.

---

## Quick Start

```bash
# 1. Clone the repository
git clone <repo-url> claude-code-workshop
cd claude-code-workshop

# 2. Start PostgreSQL
docker compose up -d

# 3. Open the project and launch Claude Code
cd src/ClientPortal.Api
claude
```

---

## What You'll Learn

- How to write effective `CLAUDE.md` files to give Claude persistent project context
- How to define path-scoped rules that shape Claude's behavior per directory
- How to build custom agents with focused roles and restricted tool sets
- How to create reusable skills (workflow recipes) for repeatable tasks
- How to automate guardrails and actions with lifecycle hooks
- How to connect Claude to external data sources using MCP servers
- How to run parallel agents across Git worktrees for concurrent development
- How to orchestrate a full feature delivery cycle end-to-end with Claude

---

## Modules

| # | Title | Estimated Time | What You Learn |
|---|-------|---------------|----------------|
| 00 | Prerequisites | 15–20 min | Install required tools, start PostgreSQL with Docker |
| 01a | Your First Session | 20–30 min | Write a `CLAUDE.md`, establish project context |
| 01b | Rules & First Entity | 30–40 min | Path-scoped rules, building a feature with Claude |
| 02 | Custom Agents | 30–45 min | Role-specific agents with tool restrictions |
| 03 | Skills & Workflows | 45–60 min | Reusable workflow recipes as skills |
| 04 | Hooks & Automation | 20–30 min | Lifecycle hooks and automated guardrails |
| 05 | MCP Integration | 30–45 min | Connect Claude to PostgreSQL and GitHub via MCP |
| 06 | Parallel Agents | 30–40 min | Git worktrees and concurrent agent development |
| 07 | Full Workflow | 90–120 min | End-to-end: plan → design → implement → review → PR |

---

## Prerequisites

| Requirement | Version |
|-------------|---------|
| Node.js | 18 or higher |
| .NET SDK | 8 or higher |
| Docker Desktop | Latest stable |
| Claude Code CLI | Latest (`npm install -g @anthropic-ai/claude-code`) |

---

## Project Structure

```
claude-code-workshop/
├── src/
│   └── ClientPortal.Api/       # ASP.NET Core Web API (the workshop project)
├── tests/
│   └── ClientPortal.Tests/     # xUnit test project
├── .claude/
│   ├── agents/                 # Custom agent definitions (.md files)
│   ├── rules/                  # Path-scoped rule files
│   ├── skills/                 # Reusable workflow skill files
│   └── settings.json           # Claude Code settings and hooks
├── modules/                    # Workshop module instructions (00–07)
├── docs/                       # Supporting documentation
├── docker-compose.yml          # PostgreSQL container configuration
└── CLAUDE.md                   # Top-level project context for Claude
```

---

## Concepts Primer

| Concept | What It Is |
|---------|------------|
| **Claude Code** | Anthropic's CLI that embeds Claude as an agentic coding assistant in your terminal |
| **CLAUDE.md** | A markdown file Claude reads automatically to understand project conventions, architecture, and rules |
| **Agents** | Markdown files in `.claude/agents/` that define a focused persona with a specific role, instructions, and allowed tools |
| **Skills** | Reusable workflow recipes stored in `.claude/skills/` that Claude can invoke to execute multi-step processes consistently |
| **Hooks** | Event triggers defined in `.claude/settings.json` that run shell commands before or after Claude uses specific tools |
| **MCP** | Model Context Protocol — a standard for connecting Claude to external servers (databases, APIs, services) as live context sources |
| **Worktrees** | Git worktrees allow multiple branches to be checked out simultaneously, enabling parallel agents to work on separate tasks at once |
| **Plan Mode** | A Claude Code mode where Claude outlines its intended steps before executing, allowing you to review and approve the plan first |
| **Subagents** | Agents spawned by Claude during a session to delegate focused subtasks, enabling parallel or specialized work within a single workflow |

---

## Troubleshooting

**PostgreSQL connection failed**
Check that Docker Desktop is running, then verify the connection settings in `docker-compose.yml` match what your application expects.

```bash
docker compose ps        # confirm the container is up
docker compose logs db   # inspect PostgreSQL logs
```

---

**`dotnet ef` not found**
The EF Core CLI tool is not installed globally. Install it with:

```bash
dotnet tool install --global dotnet-ef
```

---

**Hooks not firing**
Verify that `.claude/settings.json` is valid JSON and that the matcher names in your hook definitions exactly match the tool names Claude uses (e.g., `Bash`, `Write`, `Edit`).

---

**Agent not found**
Confirm the agent definition file lives in `.claude/agents/` and has a `.md` extension. The filename becomes the agent's identifier.

---

**MCP server timeout**
Ensure `npx` can reach the internet to download packages on first use. Check your network connection and any proxy configuration. Run the MCP server command manually to see its output:

```bash
npx -y <mcp-package-name>
```

---

## Links

- Claude Code documentation: https://code.claude.com
- Report issues or ask questions: open an issue in this repository
