import type { GoalStatus } from '@/api/types'

export const GOAL_STATUSES: GoalStatus[] = ['Planned', 'InProgress', 'Done', 'Missed']

export const GOAL_STATUS_LABEL: Record<GoalStatus, string> = {
  Planned: 'Planned',
  InProgress: 'In progress',
  Done: 'Done',
  Missed: 'Missed',
}

export const GOAL_STATUS_BADGE: Record<GoalStatus, 'gray' | 'blue' | 'green' | 'red'> = {
  Planned: 'gray',
  InProgress: 'blue',
  Done: 'green',
  Missed: 'red',
}

// Decorative leading glyph for StatusBadge (aria-hidden — the text label
// remains the accessible name; see docs/ux-design-brief.md §5).
export const GOAL_STATUS_ICON: Record<GoalStatus, string> = {
  Planned: '○',
  InProgress: '◐',
  Done: '✓',
  Missed: '✕',
}

// Mirrors the backend's Domain/GoalStatusTransitions (the server is the
// source of truth — a 422 from an invalid PATCH is always handled inline).
// This is only used to grey out obviously-invalid buttons in the UI.
const ALLOWED_NEXT: Record<GoalStatus, GoalStatus[]> = {
  Planned: ['InProgress', 'Missed'],
  InProgress: ['Done', 'Missed'],
  Done: [],
  Missed: [],
}

export function nextStatusOptions(current: GoalStatus): GoalStatus[] {
  return ALLOWED_NEXT[current]
}
