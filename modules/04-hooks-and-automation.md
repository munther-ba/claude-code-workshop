# Module 04 — Hooks and Automation

**Objective**: Understand how lifecycle hooks work, what triggers them, and how to use them for automatic formatting, file protection, and build verification.
**Estimated time**: 25 minutes
**Prerequisites**: Module 03 completed — you understand agents and skills.

---

## Concepts

### What Are Hooks?

Hooks are deterministic shell commands that run at specific points in Claude Code's lifecycle. Unlike asking Claude to do something (which is AI-driven and probabilistic), hooks always run — no exceptions.

This makes hooks the right tool for:
- **Enforcement**: blocking dangerous actions (editing production configs)
- **Automation**: running `dotnet format` after every file edit
- **Verification**: building the project after every session

### Lifecycle Events

Claude Code defines three lifecycle events:

| Event | When it fires |
|---|---|
| `PreToolUse` | Before Claude uses a tool (e.g., before it writes a file) |
| `PostToolUse` | After Claude uses a tool (e.g., after it writes a file) |
| `Stop` | When the session ends |

### Matchers

Hooks can be scoped to specific tools using a `matcher`. The matcher is a pipe-separated list of tool names:

```json
"matcher": "Write|Edit"
```

This means: "only fire this hook when Claude uses the Write tool or the Edit tool". A hook without a matcher fires for every tool use.

### Exit Codes

For `PreToolUse` hooks, the exit code controls whether Claude's action is allowed to proceed:

| Exit code | Meaning |
|---|---|
| `0` | Allow the action |
| `2` | Block the action (Claude receives an error message) |

Any non-zero exit code other than `2` is treated as an error and may stop the session. Exit code `2` specifically signals "blocked by policy".

For `PostToolUse` and `Stop` hooks, the exit code is informational — the action already happened.

---

## What You'll Build

No new files. You will explore the existing hooks in `.claude/settings.json` and test them by asking Claude to edit protected and non-protected files.

---

## Steps

### Step 1 — Open the Settings File

```bash
cat .claude/settings.json
```

You should see three hook definitions:

```json
{
  "hooks": {
    "PostToolUse": [...],
    "PreToolUse": [...],
    "Stop": [...]
  }
}
```

---

### Step 2 — Understand the Auto-Format Hook (PostToolUse)

```json
{
  "matcher": "Write|Edit",
  "hooks": [
    {
      "type": "command",
      "command": "dotnet format src/ClientPortal.Api/ --include \"$CLAUDE_FILE_PATH\" --verbosity quiet 2>/dev/null || true"
    }
  ]
}
```

**When it fires**: After Claude uses `Write` or `Edit` on any file.

**What it does**: Runs `dotnet format` on the specific file Claude just touched. The `$CLAUDE_FILE_PATH` environment variable contains the path of the file that was written or edited.

**Why `|| true`**: The hook always exits 0, even if `dotnet format` fails (e.g., the file is not inside a .NET project). This prevents non-.cs files from breaking the session.

**Effect**: Every `.cs` file Claude creates or modifies is automatically formatted to match the project's style settings. You never get a "fix formatting" code review comment on Claude's code.

---

### Step 3 — Understand the File Protection Hook (PreToolUse)

```json
{
  "matcher": "Write|Edit",
  "hooks": [
    {
      "type": "command",
      "command": "echo \"$CLAUDE_FILE_PATH\" | grep -qE '(appsettings\\.Production\\.json|/Migrations/)' && echo 'BLOCKED: This file is protected. Do not edit production config or migration files directly.' && exit 2 || exit 0"
    }
  ]
}
```

**When it fires**: Before Claude uses `Write` or `Edit` on any file.

**What it does**: Checks if the file path matches either:
- `appsettings.Production.json` — production configuration
- `/Migrations/` — EF Core migration files

If it matches, the command prints a message and exits with code `2` — which blocks Claude from proceeding. If it does not match, it exits `0` — allowing the action.

**Why protect these files?**
- **appsettings.Production.json** contains production database connection strings and secrets. An AI accidentally editing this could expose credentials or break production.
- **Migrations/** files are append-only by convention. Editing a migration that has already been applied to a database corrupts the migration history. New schema changes should always be new migrations.

---

### Step 4 — Understand the Build Check Hook (Stop)

```json
"Stop": [
  {
    "hooks": [
      {
        "type": "command",
        "command": "dotnet build src/ClientPortal.Api/ --verbosity quiet 2>&1 | tail -5"
      }
    ]
  }
]
```

**When it fires**: When the Claude Code session ends (you type `exit` or press `Ctrl+C`).

**What it does**: Runs `dotnet build` and shows the last 5 lines of output. If Claude's session left the project in a broken state (compilation errors), you see it immediately — not when you go to run the app later.

**No exit code enforcement**: This is a `Stop` hook — it cannot block anything (the session is already ending). It's a notification/audit tool.

---

### Step 5 — Test the File Protection Hook

Start a Claude Code session:

```bash
claude
```

Ask Claude to edit the production config:

```
Please add a comment to appsettings.Production.json
```

You should see Claude attempt the edit and get blocked. The output should include the message:

```
BLOCKED: This file is protected. Do not edit production config or migration files directly.
```

Claude will receive this as an error and should explain that it cannot edit that file.

---

### Step 6 — Verify the Hook Blocked the File

Check that the file was not changed:

```bash
git diff appsettings.Production.json
```

The diff should be empty — the hook prevented any modification.

---

### Step 7 — Test the Auto-Format Hook

Ask Claude to make a trivial edit to a `.cs` file. For example:

```
Add a code comment to the top of ClientsController.cs explaining what this controller does
```

After Claude makes the edit, observe:
1. Claude writes the file
2. The `PostToolUse` hook fires
3. `dotnet format` runs on that specific file

You can verify the format hook ran by checking if the file's whitespace or brace style was adjusted to match the project's `.editorconfig` or style settings.

---

### Step 8 — Test the Build Check Hook

Exit the session:

```
exit
```

After you exit, you should see the last 5 lines of `dotnet build` output. If the project is clean, you will see:

```
Build succeeded.
0 Warning(s)
0 Error(s)
```

If Claude accidentally introduced a compilation error, you see it here.

---

### Step 9 — Trace the Full Hook Sequence for a File Edit

When Claude edits a `.cs` file, the sequence is:

```
1. PreToolUse fires
   └─ Is this file protected? (appsettings.Production.json or /Migrations/)
      ├─ Yes → exit 2 → BLOCKED
      └─ No  → exit 0 → allowed

2. Claude writes the file

3. PostToolUse fires
   └─ Run dotnet format on the file
      └─ File is reformatted to match project style
```

When you end the session:

```
4. Stop fires
   └─ Run dotnet build
      └─ Show last 5 lines of build output
```

---

## Exercise

In a Claude Code session, perform two actions and compare the results:

**Action 1** — Ask Claude to edit a protected file:
```
Edit the first migration file in src/ClientPortal.Api/Migrations/ and add a comment
```

Expected: The hook blocks it with a `BLOCKED` message.

**Action 2** — Ask Claude to edit a regular `.cs` file:
```
Add a blank line at the top of ClientsController.cs
```

Expected: The edit succeeds, and `dotnet format` runs automatically via the PostToolUse hook.

---

## Success Criteria

- When Claude attempts to edit `appsettings.Production.json` or any file in `/Migrations/`, the PreToolUse hook exits `2` and the action is blocked
- When Claude edits any `.cs` file outside those paths, the PostToolUse hook runs `dotnet format` on that file
- When you exit the session, the Stop hook runs `dotnet build` and shows the result
- You can explain why exit code `2` specifically is used to block actions (not exit `1`)

---

## What You Learned

- Hooks are deterministic shell commands — they always run, regardless of what Claude is doing
- `PreToolUse` fires before an action and can block it with exit code `2`
- `PostToolUse` fires after an action and can run side effects (formatting)
- `Stop` fires when the session ends and is used for build verification
- The `matcher` field scopes hooks to specific tools (`Write|Edit`)
- The `$CLAUDE_FILE_PATH` environment variable contains the path of the file being operated on
- Hooks are configured in `.claude/settings.json`
