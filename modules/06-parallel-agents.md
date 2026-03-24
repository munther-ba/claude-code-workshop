# Module 06 — Parallel Agents with Git Worktrees

**Objective**: Use git worktrees to run multiple independent Claude Code sessions simultaneously, each building a different feature branch.
**Estimated time**: 30 minutes
**Prerequisites**: Module 05 completed. Git must be initialised in the project (the project includes a git repo).

---

## Concepts

### What Is a Git Worktree?

Normally, a git repository has one working directory — one set of files on disk at any time. If you are on `main` and want to work on a feature, you create a branch and switch to it. Switching branches means all your files change.

A **git worktree** lets you have multiple working directories from the same repository simultaneously. Each worktree is a separate folder on disk, checked out to a different branch. Changes in one worktree do not affect the others.

```
claude-code-workshop/          ← main branch (your original working directory)
claude-code-workshop-add-pagination/   ← feature/add-pagination branch
claude-code-workshop-add-filtering/    ← feature/add-filtering branch
```

### Why Worktrees for Claude Code?

Each Claude Code session is an interactive terminal process. To run two Claude sessions in parallel on two different features, you need two independent directories — otherwise they would step on each other's files.

Worktrees solve this: each session gets its own directory, its own branch, and its own working state.

### The `--worktree` Flag

```bash
claude --worktree feature-name
```

This command:
1. Creates a new git branch named `feature/feature-name`
2. Creates a new worktree directory for that branch
3. Starts a Claude Code session inside that worktree

Inside the worktree, all the project's Claude configuration is inherited:
- `.claude/rules/` — same path-scoped rules apply
- `.claude/agents/` — same agents are available (`@db-architect`, etc.)
- `.claude/skills/` — same skills work (`/add-entity`, etc.)
- `.claude/settings.json` — same hooks run
- `.mcp.json` — same MCP servers are available

### Worktree Isolation

The key guarantee: if Claude in worktree A modifies `ClientsController.cs` and Claude in worktree B also modifies `ClientsController.cs`, the changes do not conflict during development. Each worktree has its own copy of the file. You resolve conflicts when you merge the branches into `main`, using standard git workflow.

---

## What You'll Build

Two feature branches, each with an independent Claude Code session making changes:
- Worktree A (`add-pagination`): add pagination to the `GET /api/clients` endpoint
- Worktree B (`add-filtering`): add filtering by account type to the `GET /api/accounts` endpoint

---

## Steps

### Step 1 — Verify Git Is Initialised

```bash
cd /path/to/claude-code-workshop
git status
```

You should see the current branch (likely `main`) and a clean working tree.

```bash
git log --oneline -3
```

You should see recent commits.

---

### Step 2 — Understand What Worktrees Look Like

Before creating any worktrees, understand the directory structure they create:

```bash
git worktree list
```

Currently you should see only the main worktree:
```
/path/to/claude-code-workshop  abc1234 [main]
```

After creating worktrees, you would see additional entries for each feature branch.

---

### Step 3 — Start Worktree A: add-pagination

Open a terminal. Navigate to the project root. Run:

```bash
claude --worktree add-pagination
```

Claude Code will:
1. Create the branch `feature/add-pagination`
2. Create a worktree directory (typically adjacent to the project root, e.g., `../claude-code-workshop-add-pagination`)
3. Start a Claude Code session inside that worktree

You are now in a session scoped to the `feature/add-pagination` branch.

Inside this session, ask Claude:

```
Add pagination to the GET /api/clients endpoint. Use query parameters: ?page=1&pageSize=20. Return a paginated response with the items array, total count, current page, and total pages.
```

Claude will:
1. Read `ClientsController.cs` and `IClientService.cs`
2. Update the service interface to accept pagination parameters
3. Update the service implementation to use `.Skip()` and `.Take()`
4. Update the controller to accept and pass the query parameters
5. Return a structured response object

Wait for Claude to finish. Do not exit the session yet.

---

### Step 4 — Open a Second Terminal for Worktree B

Without closing the first terminal, open a **new terminal window or tab**.

Navigate to the project root:
```bash
cd /path/to/claude-code-workshop
```

Start the second worktree:

```bash
claude --worktree add-filtering
```

Claude Code will:
1. Create the branch `feature/add-filtering`
2. Create a second worktree directory (e.g., `../claude-code-workshop-add-filtering`)
3. Start a Claude Code session inside that worktree

Inside this session, ask Claude:

```
Add filtering to the GET /api/accounts endpoint. Support filtering by account type using a query parameter: ?type=Brokerage. If the parameter is not provided, return all accounts.
```

While Claude works on filtering in terminal B, Claude in terminal A is either still working on pagination or has finished. Both sessions are running independently.

---

### Step 5 — Verify the Worktrees Are Independent

After both sessions have made changes, verify that the changes are isolated:

In terminal A (pagination worktree):
```bash
git branch
git diff HEAD
```
You should see: `* feature/add-pagination` and only pagination-related changes.

In terminal B (filtering worktree):
```bash
git branch
git diff HEAD
```
You should see: `* feature/add-filtering` and only filtering-related changes.

Back in the original project directory (your main terminal):
```bash
git branch -a
```
You should see both feature branches listed.

---

### Step 6 — Describe the Three Parallel Features

This workshop includes three features that would logically be built in parallel:

**Feature A — Pagination on Client list (add-pagination)**
- Controller: `GET /api/clients?page=1&pageSize=20`
- Service: `GetAllAsync(int page, int pageSize)` returning `PagedResult<Client>`
- Returns total count for UI pagination controls

**Feature B — Filtering on Account endpoint (add-filtering)**
- Controller: `GET /api/accounts?type=Brokerage`
- Service: `GetAllAsync(string? type)` with an optional filter
- Returns unfiltered results when `type` is not provided

**Feature C — Transaction history export (add-export)**
- Controller: `GET /api/accounts/{accountId}/transactions/export`
- Returns CSV file with transaction history
- Adds `Content-Disposition: attachment; filename=transactions.csv` header

Feature C is left as a further exercise — the pattern for starting the worktree is identical:
```bash
claude --worktree add-export
```

---

### Step 7 — Verify Worktrees with Git

After completing both sessions, list all worktrees:

```bash
git worktree list
```

Expected output:
```
/path/to/claude-code-workshop              abc1234 [main]
/path/to/claude-code-workshop-add-pagination   def5678 [feature/add-pagination]
/path/to/claude-code-workshop-add-filtering    ghi9012 [feature/add-filtering]
```

---

### Step 8 — Clean Up Worktrees

When you are done with a worktree, remove it:

```bash
git worktree remove ../claude-code-workshop-add-pagination
git worktree remove ../claude-code-workshop-add-filtering
```

The branches remain — only the working directories are removed.

---

## Exercise

Perform the two-terminal exercise:

**Terminal 1**:
```bash
claude --worktree add-pagination
```
Then ask Claude to add pagination to `GET /api/clients`.

**Terminal 2** (new terminal window, same project root):
```bash
claude --worktree add-filtering
```
Then ask Claude to add filtering to `GET /api/accounts`.

Let both run to completion. Then verify that:
1. Two branches exist (`feature/add-pagination`, `feature/add-filtering`)
2. Each branch has its own set of changes
3. The `main` branch is unchanged

---

## Success Criteria

- Two or more feature branches exist with independent changes from separate Claude sessions
- The main branch is unmodified by either worktree session
- You understand that all project configuration (agents, skills, hooks, rules) is inherited by worktrees
- You can clean up worktree directories with `git worktree remove`
- Changes in one worktree do not appear in the other

---

## What You Learned

- Git worktrees allow multiple working directories from the same repository simultaneously
- `claude --worktree feature-name` creates a branch, a worktree directory, and starts a session
- All Claude Code configuration (rules, agents, skills, hooks, MCP) is inherited by worktrees
- Running two Claude sessions in parallel means working on two features simultaneously without conflicts
- Worktree isolation ensures changes stay in their respective branches until you choose to merge
