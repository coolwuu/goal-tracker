import { ref } from 'vue'
import { membersApi, type CreateMemberInput } from '@/api/members'
import { ApiError } from '@/api/http'
import type { Member } from '@/api/types'
import { useErrorToast } from './useErrorToast'

export function useMembers(teamId: string) {
  const members = ref<Member[]>([])
  const loading = ref(false)
  const { showError } = useErrorToast()

  async function fetchMembers() {
    loading.value = true
    try {
      members.value = await membersApi.listForTeam(teamId)
    } catch (err) {
      showError(err)
    } finally {
      loading.value = false
    }
  }

  // See useTeams.createTeam — returns a result so the caller can show a
  // duplicate-email error inline in addition to the global banner.
  async function createMember(
    input: CreateMemberInput,
  ): Promise<{ ok: true; member: Member } | { ok: false; error: ApiError }> {
    try {
      const member = await membersApi.create(teamId, input)
      members.value = [...members.value, member]
      return { ok: true, member }
    } catch (err) {
      const error = err instanceof ApiError ? err : new ApiError(0, { title: 'Something went wrong', status: 0 })
      return { ok: false, error }
    }
  }

  return { members, loading, fetchMembers, createMember }
}
