---
name: review
description: Run code review against staged changes using the code-reviewer agent
---

# Code Review

Review the current staged changes against team standards.

## Steps

1. **Get staged changes**
   Run: `git diff --cached --name-only`
   If no staged changes, check `git diff --name-only` for unstaged changes.
   If nothing changed, report "No changes to review."

2. **Dispatch code-reviewer agent**
   Use the `@code-reviewer` agent to review each changed file.
   Provide the agent with:
   - The list of changed files
   - The diff content (`git diff --cached` or `git diff`)

3. **Collect feedback**
   The code-reviewer will output issues in this format:
   - **File**: path
   - **Line**: number
   - **Issue**: description
   - **Fix**: suggestion

4. **Summary**
   Report the review result:
   - APPROVED — no issues found
   - CHANGES REQUESTED — list all issues with fixes
