import { http } from './http'
import type { OverviewTeam } from './types'

export const overviewApi = {
  get: (date?: string) => http.get<OverviewTeam[]>(`/overview${date ? `?date=${date}` : ''}`),
}
