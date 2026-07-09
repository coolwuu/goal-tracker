---
name: pr-writeup
description: Draft a pull-request description for the current change from the git diff, using our template (summary, changes, testing, risks). Use when asked to "write the PR", "draft a PR description", "summarize this change for review", or right before opening a PR.
---

# PR write-up

1. Look at the actual change first:
   - `git diff --stat` for the shape,
   - `git diff` (and `git diff --staged`) for the detail.

2. Fill this template — concise and reviewer-first:

   ```markdown
   ## Summary
   <1–2 sentences: the user-visible outcome and why it matters.>

   ## Changes
   - <one bullet per meaningful change, grouped by area — API / web / tests>

   ## Testing
   - <commands you ran and the result, e.g. `dotnet test` ✅ (68 passed), coverage 96%>
   - <manual or UI checks, if any>

   ## Risks & rollout
   - <migrations? API-contract or status-lifecycle changes? config? — or "none">
   ```

3. Ground every line in the real diff — don't invent changes. Explicitly flag
   anything that touches a **migration**, the **status lifecycle**, or the
   **API contract**, since those need a closer review.
