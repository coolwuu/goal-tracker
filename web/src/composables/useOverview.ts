import { ref } from 'vue'
import { overviewApi } from '@/api/overview'
import type { OverviewTeam } from '@/api/types'
import { useErrorToast } from './useErrorToast'

export function useOverview() {
  const overview = ref<OverviewTeam[]>([])
  const loading = ref(false)
  const { showError } = useErrorToast()

  async function fetchOverview(date?: string) {
    loading.value = true
    try {
      overview.value = await overviewApi.get(date)
    } catch (err) {
      showError(err)
    } finally {
      loading.value = false
    }
  }

  return { overview, loading, fetchOverview }
}
