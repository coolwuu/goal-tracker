#!/usr/bin/env bash
# SessionStart hook — loads the right context when a Claude Code session begins.
# (The workshop's "SectionStart: open the right context" idea, made real.)
# Whatever this prints goes into the session context.
cd "${CLAUDE_PROJECT_DIR:-.}" || exit 0

echo "📋 Goal Tracker — read CLAUDE.md first (architecture · conventions · domain)."
echo "   Quality bar before commit: dotnet test green + ≥95% line coverage."

if command -v openspec >/dev/null 2>&1; then
  changes="$(openspec list 2>/dev/null)"
  if [ -n "$changes" ]; then
    echo "   Active spec changes (openspec/changes/):"
    printf '%s\n' "$changes" | sed 's/^/     /'
  fi
fi
exit 0
