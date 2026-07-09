#!/usr/bin/env bash
# PreToolUse hook (matcher: Bash) — before a `git commit` actually runs, run the
# tests and BLOCK the commit if they fail. This is the workshop's "PreCommit
# guardrail"; in Claude Code the real event is PreToolUse intercepting the Bash
# tool. Exit code 2 tells Claude Code to block the call and read stderr.
input="$(cat)"
cmd="$(printf '%s' "$input" \
  | grep -oE '"command"[[:space:]]*:[[:space:]]*"[^"]*"' | head -1 \
  | sed -E 's/.*"command"[[:space:]]*:[[:space:]]*"([^"]*)".*/\1/')"

# Only gate real commits — every other Bash call passes straight through.
case "$cmd" in
  *"git commit"*) ;;
  *) exit 0 ;;
esac

cd "${CLAUDE_PROJECT_DIR:-.}" || exit 0
log="$(mktemp -t goaltracker-precommit.XXXXXX)"
echo "⛔ PreCommit hook: running tests before allowing the commit…" >&2
if dotnet test --nologo --verbosity quiet >"$log" 2>&1; then
  echo "✅ Tests passed — commit allowed." >&2
  rm -f "$log"
  exit 0
else
  echo "❌ Tests failed — commit blocked. Fix them first:" >&2
  tail -n 20 "$log" >&2
  echo "(full log: $log)" >&2
  exit 2
fi
