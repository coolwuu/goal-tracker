import { ref } from 'vue'
import { teamsApi } from '@/api/teams'
import { ApiError } from '@/api/http'
import type { Team } from '@/api/types'
import { useErrorToast } from './useErrorToast'

export function useTeams() {
  const teams = ref<Team[]>([])
  const loading = ref(false)
  const { showError } = useErrorToast()

  async function fetchTeams() {
    loading.value = true
    try {
      teams.value = await teamsApi.list()
    } catch (err) {
      showError(err)
    } finally {
      loading.value = false
    }
  }

  // Returns a result (rather than swallow-and-toast) so callers can show a
  // duplicate-name error inline next to the field, in addition to the
  // global banner — same pattern as useGoals.updateGoalStatus.
  async function createTeam(name: string): Promise<{ ok: true; team: Team } | { ok: false; error: ApiError }> {
    try {
      const team = await teamsApi.create(name)
      teams.value = [...teams.value, team]
      return { ok: true, team }
    } catch (err) {
      const error = err instanceof ApiError ? err : new ApiError(0, { title: 'Something went wrong', status: 0 })
      return { ok: false, error }
    }
  }

  return { teams, loading, fetchTeams, createTeam }
}
