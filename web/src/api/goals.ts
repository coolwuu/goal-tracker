import { http } from './http'
import type { Goal, GoalStatus } from './types'

export interface CreateGoalInput {
  goalDate: string // YYYY-MM-DD
  title: string
  description?: string
  // TODO(exercise: priority field) - add `priority` here once the backend
  // field exists.
}

export interface UpdateGoalInput {
  title: string
  description?: string
}

export const goalsApi = {
  listForMember: (memberId: string, date?: string) => {
    const query = date ? `?date=${date}` : ''
    return http.get<Goal[]>(`/members/${memberId}/goals${query}`)
  },
  get: (id: string) => http.get<Goal>(`/goals/${id}`),
  create: (memberId: string, input: CreateGoalInput) =>
    http.post<Goal>(`/members/${memberId}/goals`, input),
  update: (id: string, input: UpdateGoalInput) => http.put<Goal>(`/goals/${id}`, input),
  updateStatus: (id: string, status: GoalStatus) =>
    http.patch<Goal>(`/goals/${id}/status`, { status }),
}

// TODO(exercise: carry over yesterday's goals) - a future
// POST /api/goals/carry-over endpoint will clone a member's goals from one
// date to another. It would attach here as `goalsApi.carryOver(...)` and be
// triggered from a button in MemberDetailView's goal-list header.
