import { ref } from 'vue'
import { goalsApi, type CreateGoalInput, type UpdateGoalInput } from '@/api/goals'
import { ApiError } from '@/api/http'
import type { Goal, GoalStatus } from '@/api/types'
import { useErrorToast } from './useErrorToast'

export function useGoals(memberId: string) {
  const goals = ref<Goal[]>([])
  const loading = ref(false)
  const { showError } = useErrorToast()

  async function fetchGoals(date?: string) {
    loading.value = true
    try {
      goals.value = await goalsApi.listForMember(memberId, date)
    } catch (err) {
      showError(err)
    } finally {
      loading.value = false
    }
  }

  async function createGoal(input: CreateGoalInput): Promise<Goal | null> {
    try {
      const goal = await goalsApi.create(memberId, input)
      goals.value = [...goals.value, goal]
      return goal
    } catch (err) {
      showError(err)
      return null
    }
  }

  async function updateGoal(id: string, input: UpdateGoalInput): Promise<Goal | null> {
    try {
      const goal = await goalsApi.update(id, input)
      goals.value = goals.value.map((g) => (g.id === id ? goal : g))
      return goal
    } catch (err) {
      showError(err)
      return null
    }
  }

  // Status changes get their own result type (rather than swallow-and-toast)
  // so the caller can render an invalid-transition (422) inline next to the
  // goal, instead of only in the global banner.
  async function updateGoalStatus(
    id: string,
    status: GoalStatus,
  ): Promise<{ ok: true; goal: Goal } | { ok: false; error: ApiError }> {
    try {
      const goal = await goalsApi.updateStatus(id, status)
      goals.value = goals.value.map((g) => (g.id === id ? goal : g))
      return { ok: true, goal }
    } catch (err) {
      const error = err instanceof ApiError ? err : new ApiError(0, { title: 'Something went wrong', status: 0 })
      return { ok: false, error }
    }
  }

  return { goals, loading, fetchGoals, createGoal, updateGoal, updateGoalStatus }
}
