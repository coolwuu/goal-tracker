import { http } from './http'
import type { CheckIn } from './types'

export interface CreateCheckInInput {
  note: string
  progressPercent: number
}

export const checkInsApi = {
  listForGoal: (goalId: string) => http.get<CheckIn[]>(`/goals/${goalId}/checkins`),
  create: (goalId: string, input: CreateCheckInInput) =>
    http.post<CheckIn>(`/goals/${goalId}/checkins`, input),
}
