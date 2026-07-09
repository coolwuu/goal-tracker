import { ref } from 'vue'
import { ApiError } from '@/api/http'
import type { ProblemDetails } from '@/api/types'

// Module-scoped singleton: a small shared "store" via a composable, which is
// all this app needs (see CLAUDE guidance: prefer composables over Pinia at
// this size). Any component can call showError()/clearError(); ErrorBanner
// renders whatever is here.
const problem = ref<ProblemDetails | null>(null)

export function useErrorToast() {
  function showError(err: unknown) {
    if (err instanceof ApiError) {
      problem.value = err.problem
    } else if (err instanceof Error) {
      problem.value = { title: err.message, status: 0 }
    } else {
      problem.value = { title: 'Something went wrong', status: 0 }
    }
  }

  function clearError() {
    problem.value = null
  }

  return { problem, showError, clearError }
}
