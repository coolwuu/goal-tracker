import { http } from './http'
import type { Team } from './types'

export const teamsApi = {
  list: () => http.get<Team[]>('/teams'),
  get: (id: string) => http.get<Team>(`/teams/${id}`),
  create: (name: string) => http.post<Team>('/teams', { name }),
}

// Cross-team rollup lives in ./overview.ts (GET /api/overview?date=) — it
// isn't scoped to a single team, so it doesn't belong in this module.
