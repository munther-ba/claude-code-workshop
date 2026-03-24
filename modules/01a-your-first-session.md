# Module 01a — Your First Claude Code Session

**Objective**: Start a Claude Code session, understand how it reads project context, and learn what CLAUDE.md does.
**Estimated time**: 20 minutes
**Prerequisites**: Module 00 completed — Claude Code CLI installed and authenticated.

---

## Concepts

### The CLAUDE.md File

When you start a Claude Code session, one of the first things Claude does is look for a `CLAUDE.md` file in the project root. This file is the **onboarding document for the AI** — the same way a new developer would read a README or a wiki, Claude reads CLAUDE.md to understand:

- What the project does
- How it's structured
- What commands to use (build, test, run)
- What conventions to follow

Without CLAUDE.md, Claude would have to reverse-engineer all of this from the source code. With a well-written CLAUDE.md, Claude immediately knows the context and gives much better answers.

Think of CLAUDE.md as a contract between your team and your AI assistant: *"Here is everything you need to know to be useful in this codebase."*

### What Claude Reads at Session Start

When you type `claude` and start a session, Claude Code automatically:
1. Reads `CLAUDE.md` from the project root
2. Reads any `.claude/rules/` files (covered in Module 01b)
3. Reads `.mcp.json` to know what external tools are available

It does NOT read all your source files upfront. It reads them on demand as needed.

---

## What You'll Build

No files are created in this module. You will interact with Claude and observe how it uses CLAUDE.md.

---

## Steps

### Step 1 — Open a Terminal in the Project Root

```bash
cd /path/to/claude-code-workshop
```

Verify you are in the right place:

```bash
ls
```

Expected output:
```
CLAUDE.md   docker-compose.yml   docs   src   tests
```

---

### Step 2 — Start a Claude Code Session

```bash
claude
```

Claude Code will start and display a welcome prompt. You should see something like:

```
> Welcome to Claude Code. Type your question or task.
```

---

### Step 3 — Ask Claude What the Project Does

Type this prompt and press Enter:

```
What does this project do?
```

Watch what happens. Claude will:
1. Read `CLAUDE.md`
2. Possibly read a few source files
3. Give you a description of the project

You should see Claude reference the fact that this is a .NET 8 Web API for a broker client portal, with Clients, Accounts, and Transactions, using Entity Framework Core and PostgreSQL.

---

### Step 4 — Inspect the CLAUDE.md File Yourself

Open `CLAUDE.md` in a text editor or read it in the terminal:

```bash
cat CLAUDE.md
```

You will see sections for:
- **Project Overview** — what the API is for
- **Tech Stack** — .NET 8, C# 12, EF Core, PostgreSQL, xUnit
- **Architecture** — the layered folder structure
- **Commands** — how to build, test, run, and manage migrations
- **Conventions** — a pointer to the `.claude/rules/` directory

This is exactly what Claude read in Step 3. The quality of Claude's answer depends directly on the quality of this file.

---

### Step 5 — See How Changing CLAUDE.md Changes Claude's Behavior

Open `CLAUDE.md` and temporarily add a line to the top of the Conventions section:

```markdown
## Conventions
- **IMPORTANT**: Always prefix all new variable names with `wp_` (workshop policy).
- See `.claude/rules/` for detailed conventions
```

Save the file. Now ask Claude:

```
What naming convention should I use for local variables?
```

Claude will now tell you about the `wp_` prefix — because that's what you wrote in CLAUDE.md.

**Revert the change before continuing:**

Remove the line you just added and save the file. CLAUDE.md should be back to its original state.

This demonstrates a critical point: CLAUDE.md is live. Changes take effect in the current session without restarting.

---

### Step 6 — Ask Claude to Explain the Architecture

Ask Claude:

```
Explain the project architecture — what layers exist and how data flows from an HTTP request to the database?
```

Claude should describe:
- The Controllers layer receiving HTTP requests
- The Services layer containing business logic
- The EF Core DbContext connecting to PostgreSQL
- The folder structure: `Models/`, `Services/`, `Controllers/`, `Data/`

If Claude's answer matches the architecture described in `CLAUDE.md` and the source folders, the session is working correctly.

---

### Step 7 — Exit the Session

```
exit
```

or press `Ctrl+C`.

---

## Exercise

Start a new Claude Code session and ask:

```
What commands do I use to build the project, run tests, and add a new migration?
```

Claude should give you the exact commands from CLAUDE.md:
- Build: `dotnet build src/ClientPortal.Api/`
- Test: `dotnet test tests/ClientPortal.Tests/`
- Add migration: `cd src/ClientPortal.Api && dotnet ef migrations add <Name>`

If Claude's answer matches those commands, your CLAUDE.md is being read correctly.

---

## Success Criteria

- Claude starts without errors when you type `claude` in the project root
- When asked "what does this project do?", Claude reads `CLAUDE.md` and gives an accurate description of the broker client portal
- When you temporarily modify CLAUDE.md, Claude's behavior changes to reflect the new content
- When you revert CLAUDE.md, Claude returns to the original behavior

---

## What You Learned

- `CLAUDE.md` is the AI onboarding document — it tells Claude what your project is and how to work in it
- Claude reads `CLAUDE.md` at the start of every session, not all source files
- Changing CLAUDE.md changes Claude's behavior immediately, without restarting
- A well-written `CLAUDE.md` is the single most impactful thing you can do to improve Claude's usefulness in your codebase
