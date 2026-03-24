# Module 05 — MCP Integration

**Objective**: Understand what MCP is, how the project's MCP servers are configured, and how Claude uses them to query a live PostgreSQL database.
**Estimated time**: 30 minutes
**Prerequisites**: Module 04 completed. Docker must be running and migrations applied (from Module 00).

---

## Concepts

### What Is MCP?

MCP stands for **Model Context Protocol** — an open protocol that lets Claude connect to external data sources and tools. Without MCP, Claude's world is your local filesystem and shell. With MCP, Claude can also:

- Query a live database
- Read issues and pull requests from GitHub
- Call APIs
- Access any data source that has an MCP server

Think of MCP servers as plugins. Each server provides a set of "tools" that Claude can invoke the same way it invokes built-in tools like `Read` or `Bash`. The difference is that MCP tools talk to external systems.

### How MCP Is Configured

MCP servers are defined in `.mcp.json` at the project root. Each server has:
- A **name** (used to identify the server in logs)
- A **command** and **args** to start the server process
- Optional **env** variables (for API keys, tokens)

When Claude Code starts, it reads `.mcp.json` and launches each MCP server as a subprocess. These servers stay running for the duration of the session.

### The PostgreSQL MCP Server

The `@anthropic-ai/mcp-server-postgres` package provides Claude with the ability to:
- List tables and their schemas
- Execute read-only SQL queries
- Describe column types and relationships

This lets Claude answer questions like "what tables exist?" and "show me the last 10 transactions for client 42" by running actual SQL queries against the live database.

### The GitHub MCP Server

The `@anthropic-ai/mcp-server-github` package lets Claude:
- Read repository information
- List and read issues and pull requests
- Search code in the repository

This is useful in Module 07 when you ask Claude to create a PR description.

---

## What You'll Build

No code changes. You will verify MCP is configured correctly and ask Claude questions that require live database access.

---

## Steps

### Step 1 — Verify Docker and the Database Are Running

```bash
docker ps
```

You should see `clientportal-db` in the list with status `Up`.

If it is not running:
```bash
docker compose up -d
```

Verify migrations are applied:
```bash
cd src/ClientPortal.Api && dotnet ef migrations list
```

Expected output:
```
20260324120438_InitialCreate (Applied)
```

---

### Step 2 — Inspect the MCP Configuration

```bash
cat .mcp.json
```

You should see:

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
      "env": {
        "GITHUB_TOKEN": "${GITHUB_TOKEN}"
      }
    }
  }
}
```

Key points:
- The PostgreSQL server receives the connection string as a command argument — no `.env` file needed
- The GitHub server reads `$GITHUB_TOKEN` from the environment — set this if you want GitHub features to work
- Both servers use `npx -y` which downloads the package on first use and caches it

---

### Step 3 — Understand What the MCP Servers Provide

The PostgreSQL MCP server exposes tools to Claude such as:
- `query` — run a SQL SELECT statement
- `describe_table` — get column names and types for a table
- `list_tables` — list all tables in the database

When you ask Claude "what tables exist?", it calls `list_tables` via MCP. Claude does not read the migrations or models — it queries the live database.

This distinction matters: MCP-based answers reflect the actual database state, not the code.

---

### Step 4 — Start a Session and Query the Database

Start a Claude Code session:

```bash
claude
```

Ask:

```
What tables exist in the database?
```

Claude will use the PostgreSQL MCP server to run a query. Expected answer should include the tables created by the migration:
- `Clients`
- `Accounts`
- `Transactions`
- Possibly the EF Core migration history table: `__EFMigrationsHistory`

---

### Step 5 — Ask for Schema Details

Follow up with:

```
Describe the schema of the Transactions table — what columns exist and what are their types?
```

Claude will query the database and return column information such as:
- `Id` — integer, primary key
- `AccountId` — integer, foreign key
- `Type` — character varying (text)
- `Amount` — numeric (decimal)
- `Description` — character varying, nullable
- `ExecutedAt` — timestamp with time zone

Compare this to `src/ClientPortal.Api/Models/Transaction.cs` — the database schema should match the model.

---

### Step 6 — Ask a Query That Requires Reasoning

Ask:

```
Are there any foreign key constraints on the Transactions table? If so, what do they reference?
```

Claude will query the database's information schema to find foreign key definitions. It should identify that `AccountId` references the `Accounts` table.

---

### Step 7 — Manage MCP Servers with the CLI

Claude Code provides CLI commands to manage MCP servers:

List currently configured servers:
```bash
claude mcp list
```

Add a new server (example — do not run this unless you have the server available):
```bash
claude mcp add my-server --command npx --args "-y @my-org/mcp-server-thing"
```

Remove a server:
```bash
claude mcp remove my-server
```

These commands modify `.mcp.json` for you. You can also edit `.mcp.json` directly in a text editor — there is no difference.

---

### Step 8 — Understand the Security Model

The PostgreSQL MCP server is **read-only by default**. It can run `SELECT` queries but cannot run `INSERT`, `UPDATE`, or `DELETE`. This is a safety boundary — Claude can inspect the database but cannot accidentally modify production data.

The connection string in `.mcp.json` is the same `postgres:postgres@localhost` used for development. In a production environment, you would use a read-only replica with restricted credentials.

---

### Step 9 — Seed Some Data (Optional)

If you want to query real data instead of an empty database, seed a few records using the API:

```bash
dotnet run --project src/ClientPortal.Api/ &
```

Then in another terminal:
```bash
curl -X POST http://localhost:5000/api/clients \
  -H "Content-Type: application/json" \
  -d '{"name": "Alice Smith", "email": "alice@example.com"}'
```

Then kill the app (`fg` + `Ctrl+C`) and ask Claude:

```
How many clients exist in the database? Show me their names and emails.
```

---

## Exercise

Start a Claude Code session and ask:

```
What tables exist in the database?
```

Then follow up with:

```
What indexes exist on the Accounts table?
```

Claude should query the live database via MCP and return accurate results based on the applied migration, not just read the source code.

If Claude returns table and index information that matches your migration, MCP is working correctly.

---

## Success Criteria

- `.mcp.json` exists with PostgreSQL and GitHub server definitions
- When Claude is asked "what tables exist?", it queries the live database via MCP (not reads source code)
- Claude can describe column types for any table in the database
- The PostgreSQL MCP server runs in read-only mode (Claude cannot INSERT or DELETE via MCP)
- You understand the difference between Claude reading models vs. querying the database

---

## What You Learned

- MCP (Model Context Protocol) connects Claude to external data sources and tools
- MCP servers are configured in `.mcp.json` with a command, args, and optional env variables
- The PostgreSQL MCP server gives Claude the ability to query the live database
- Claude's MCP-based answers reflect the actual database state, not just what's in the code
- You can add, list, and remove MCP servers with the `claude mcp` CLI commands
- MCP servers run as subprocesses that Claude Code manages for the session lifetime
