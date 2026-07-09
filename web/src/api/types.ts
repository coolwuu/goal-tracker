// Shapes mirror the API contract exactly (see backend GoalTracker.Api).

export interface Team {
  id: string
  name: string
  createdOn: string
}

export interface Member {
  id: string
  teamId: string
  displayName: string
  email: string
  createdOn: string
}

export type GoalStatus = 'Planned' | 'InProgress' | 'Done' | 'Missed'

export interface Goal {
  id: string
  memberId: string
  goalDate: string // YYYY-MM-DD
  title: string
  description: string | null
  status: GoalStatus
  createdOn: string
  modifiedOn: string
  // TODO(exercise: priority field) - a future `priority` field will land on
  // this shape; GoalCard/GoalForm are written so a badge/select can be added
  // without restructuring.
}

export interface CheckIn {
  id: string
  goalId: string
  note: string
  progressPercent: number
  createdOn: string
}

// RFC 7807 problem+json, as returned by the API on any error response.
export interface ProblemDetails {
  type?: string
  title: string
  status: number
  detail?: string
  errors?: Record<string, string[]>
}

// GET /api/overview?date= — a cross-team rollup for one date. Deliberately
// narrower than Goal (no description/dates): it's a read-only glance shape,
// not the full entity.
export interface OverviewGoal {
  goalId: string
  title: string
  status: GoalStatus
}

export interface OverviewMember {
  memberId: string
  displayName: string
  goals: OverviewGoal[]
}

export interface OverviewTeam {
  teamId: string
  teamName: string
  members: OverviewMember[]
}
