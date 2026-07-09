import { ref } from 'vue'
import { checkInsApi, type CreateCheckInInput } from '@/api/checkins'
import type { CheckIn } from '@/api/types'
import { useErrorToast } from './useErrorToast'

export function useCheckIns(goalId: string) {
  const checkIns = ref<CheckIn[]>([])
  const loading = ref(false)
  const { showError } = useErrorToast()

  async function fetchCheckIns() {
    loading.value = true
    try {
      checkIns.value = await checkInsApi.listForGoal(goalId)
    } catch (err) {
      showError(err)
    } finally {
      loading.value = false
    }
  }

  async function addCheckIn(input: CreateCheckInInput): Promise<CheckIn | null> {
    try {
      const checkIn = await checkInsApi.create(goalId, input)
      // Newest first, matching the timeline display order.
      checkIns.value = [checkIn, ...checkIns.value]
      return checkIn
    } catch (err) {
      showError(err)
      return null
    }
  }

  return { checkIns, loading, fetchCheckIns, addCheckIn }
}
