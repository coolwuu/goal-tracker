#!/usr/bin/env bash
# PostToolUse hook (matcher: Edit|Write|MultiEdit) — runs after every file edit.
# Appends a line to a change-audit log, so there's a clean, automatic trail of
# what the agent touched. Fast and non-destructive — the kind of "boring good"
# hook the workshop recommends.
input="$(cat)"
file="$(printf '%s' "$input" \
  | grep -oE '"file_path"[[:space:]]*:[[:space:]]*"[^"]*"' | head -1 \
  | sed -E 's/.*"file_path"[[:space:]]*:[[:space:]]*"([^"]*)".*/\1/')"
[ -z "$file" ] && exit 0

log="${CLAUDE_PROJECT_DIR:-.}/.claude/change-audit.log"
printf '%s  edited %s\n' "$(date '+%Y-%m-%d %H:%M:%S')" "$file" >> "$log"

# --- Want auto-formatting instead? (slower: it loads MSBuild) -----------------
# Replace the printf line above with:
#   case "$file" in
#     *.cs) dotnet format "${CLAUDE_PROJECT_DIR}/GoalTracker.sln" --include "$file" >/dev/null 2>&1 ;;
#   esac
exit 0
