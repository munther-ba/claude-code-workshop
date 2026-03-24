# Module 00 — Prerequisites & Setup

**Objective**: Install all required tools and understand what agentic coding is before diving into Claude Code.
**Estimated time**: 20 minutes
**Prerequisites**: None — this is the starting point.

---

## Concepts

### What Is Agentic Coding?

Traditional AI coding assistants (GitHub Copilot, ChatGPT) respond to a single prompt and hand the result back to you. You paste the code, run the tests, fix errors, and repeat — the AI never sees the outcome of its own suggestions.

**Agentic coding** breaks that loop. Claude Code is an AI that can:
- Read files across your entire project
- Run terminal commands (`dotnet build`, `git diff`, `dotnet ef migrations add`)
- Write and edit files directly
- React to the output of those commands and try again

Instead of answering *"How do I add pagination?"*, Claude Code can *actually add pagination* — read the controller, write the changes, build the project, read the compiler errors, and fix them, all in one session.

### What Is Claude Code?

Claude Code is Anthropic's official CLI tool for agentic development. It runs in your terminal and connects to Claude (Sonnet, Haiku, or Opus) with deep access to your local filesystem and shell.

Key differences from other tools:

| Feature | ChatGPT / Copilot | Claude Code |
|---|---|---|
| Sees your whole codebase | No (paste only) | Yes (reads files directly) |
| Runs shell commands | No | Yes |
| Remembers project context | No | Yes (via CLAUDE.md) |
| Multi-step tasks | No | Yes |
| Customizable agents/rules | No | Yes |

### What This Workshop Teaches

This workshop uses a pre-built .NET 8 Web API — a broker client portal with Clients, Accounts, and Transactions. The project is **fully working** and already configured with Claude Code agents, rules, skills, and hooks. Your job is to learn how to use all of it.

---

## What You'll Build

In this module you will not write any code. You will:
- Install Claude Code CLI
- Install .NET 8 SDK
- Install Docker Desktop and start PostgreSQL
- Verify all tools are working

---

## Steps

### Step 1 — Install Claude Code CLI

Claude Code is distributed as an npm package.

```bash
npm install -g @anthropic-ai/claude-code
```

Verify the installation:

```bash
claude --version
```

Expected output (version number may differ):
```
claude-code/1.x.x
```

> **Note**: You need Node.js 18+ installed. If `npm` is not available, install Node.js from https://nodejs.org first.

You will be prompted to authenticate with your Anthropic API key the first time you run `claude`. Have your key ready from https://console.anthropic.com.

---

### Step 2 — Install .NET 8 SDK

Download the .NET 8 SDK from https://dotnet.microsoft.com/download/dotnet/8.0 for your platform.

Verify the installation:

```bash
dotnet --version
```

Expected output:
```
8.x.xxx
```

---

### Step 3 — Install Docker Desktop

Docker Desktop is required to run PostgreSQL locally without a system installation.

Download from https://www.docker.com/products/docker-desktop/ and follow the installer for your OS. Start Docker Desktop after installation.

Verify Docker is running:

```bash
docker info
```

You should see server information — no errors about the daemon not being reachable.

---

### Step 4 — Start PostgreSQL

Open a terminal in the project root (`claude-code-workshop/`). The project includes a `docker-compose.yml` that starts a PostgreSQL 16 container with the correct database name and credentials.

```bash
docker compose up -d
```

Expected output:
```
[+] Running 2/2
 ✔ Network claude-code-workshop_default  Created
 ✔ Container clientportal-db             Started
```

The container is configured with:
- **User**: `postgres`
- **Password**: `postgres`
- **Database**: `clientportal`
- **Port**: `5432`

---

### Step 5 — Apply Database Migrations

The project has EF Core migrations ready. Apply them to create the schema:

```bash
cd src/ClientPortal.Api && dotnet ef database update
```

Expected output ends with:
```
Applying migration '20260324120438_InitialCreate'.
Done.
```

---

### Step 6 — Verify Everything

Run all three checks:

```bash
claude --version
```
```
claude-code/1.x.x
```

```bash
dotnet --version
```
```
8.x.xxx
```

```bash
psql -h localhost -U postgres -d clientportal -c "SELECT 1"
```
```
 ?column?
----------
        1
(1 row)
```

> If `psql` is not installed locally, you can verify via Docker: `docker exec clientportal-db psql -U postgres -d clientportal -c "SELECT 1"`

---

## Exercise

Answer these questions before moving on — either by researching or from what you read above:

1. What is the difference between Claude Code and GitHub Copilot in terms of tool access?
2. Why does Claude Code need to run shell commands, not just read files?
3. What does the `-g` flag in `npm install -g` do, and why does it matter here?

---

## Success Criteria

You have completed this module when all three verification commands succeed:
- `claude --version` returns a version string
- `dotnet --version` returns `8.x.xxx`
- The `psql` query returns `1`

---

## What You Learned

- Agentic coding means the AI can read files, run commands, and react to results — not just generate text
- Claude Code is different from Copilot/ChatGPT because it has real tool access to your project
- The workshop project is a .NET 8 Web API with PostgreSQL, running in Docker
- All required tools are now installed and verified
