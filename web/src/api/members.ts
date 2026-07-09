import { http } from './http'
import type { Member } from './types'

export interface CreateMemberInput {
  displayName: string
  email: string
}

export const membersApi = {
  listForTeam: (teamId: string) => http.get<Member[]>(`/teams/${teamId}/members`),
  get: (id: string) => http.get<Member>(`/members/${id}`),
  create: (teamId: string, input: CreateMemberInput) =>
    http.post<Member>(`/teams/${teamId}/members`, input),
}
