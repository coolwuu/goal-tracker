<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { goalsApi } from '@/api/goals'
import { membersApi } from '@/api/members'
import { teamsApi } from '@/api/teams'
import type { Goal, Member, Team } from '@/api/types'
import { useCheckIns } from '@/composables/useCheckIns'
import { useErrorToast } from '@/composables/useErrorToast'
import Breadcrumbs from '@/components/Breadcrumbs.vue'
import LoadingState from '@/components/LoadingState.vue'
import EmptyState from '@/components/EmptyState.vue'
import StatusBadge from '@/components/StatusBadge.vue'
import CheckInItem from '@/components/CheckInItem.vue'
import { formatDateTime, formatGoalDate } from '@/lib/date'

const props = defineProps<{ goalId: string }>()

const { showError } = useErrorToast()

const goal = ref<Goal | null>(null)
const member = ref<Member | null>(null)
const team = ref<Team | null>(null)
const loading = ref(false)

const { checkIns, loading: checkInsLoading, fetchCheckIns, addCheckIn } = useCheckIns(props.goalId)

const note = ref('')
const progress = ref(0)
const submitting = ref(false)

async function load() {
  loading.value = true
  try {
    goal.value = await goalsApi.get(props.goalId)
    member.value = await membersApi.get(goal.value.memberId)
    team.value = await teamsApi.get(member.value.teamId)
  } catch (err) {
    showError(err)
  } finally {
    loading.value = false
  }
}

onMounted(() => {
  load()
  fetchCheckIns()
})

async function submitCheckIn() {
  const n = note.value.trim()
  if (!n) return
  submitting.value = true
  const checkIn = await addCheckIn({ note: n, progressPercent: progress.value })
  submitting.value = false
  if (checkIn) {
    note.value = ''
  }
}
</script>

<template>
  <div class="page">
    <Breadcrumbs
      :items="[
        { label: 'Teams', to: { name: 'teams' } },
        { label: team?.name ?? '…', to: team ? { name: 'teams', hash: `#team-${team.id}` } : undefined },
        {
          label: member?.displayName ?? '…',
          to: member ? { name: 'member-detail', params: { memberId: member.id } } : undefined,
        },
        { label: goal?.title ?? '…' },
      ]"
    />

    <LoadingState v-if="loading" label="Loading goal…" />

    <template v-else-if="goal">
      <div class="page-header">
        <div class="page-header__text">
          <h1>{{ goal.title }}</h1>
          <p v-if="goal.description" class="page-header__subtitle">{{ goal.description }}</p>
        </div>
        <StatusBadge :status="goal.status" size="lg" />
      </div>
      <p class="page-header__subtitle" style="margin-bottom: 24px">
        Goal date: {{ formatGoalDate(goal.goalDate) }} · Created {{ formatDateTime(goal.createdOn) }}
      </p>

      <section class="section">
        <div class="card">
          <h2>Add check-in</h2>
          <form class="stack" @submit.prevent="submitCheckIn">
            <div class="field">
              <label for="checkin-note">Note</label>
              <textarea id="checkin-note" v-model="note" rows="2" required placeholder="What changed?" />
            </div>
            <div class="field">
              <label for="checkin-progress">Progress — {{ progress }}%</label>
              <input id="checkin-progress" v-model.number="progress" type="range" min="0" max="100" step="5" />
            </div>
            <div class="form-actions">
              <button class="btn btn--primary" type="submit" :disabled="submitting">
                {{ submitting ? 'Saving…' : 'Add check-in' }}
              </button>
            </div>
          </form>
        </div>
      </section>

      <section class="section">
        <div class="section-title">
          <h2>Check-in timeline</h2>
        </div>
        <LoadingState v-if="checkInsLoading" label="Loading check-ins…" />
        <EmptyState
          v-else-if="checkIns.length === 0"
          icon="◎"
          title="No check-ins yet"
          hint="Log the first update above."
        />
        <ul v-else class="card check-in-list">
          <CheckInItem v-for="c in checkIns" :key="c.id" :check-in="c" />
        </ul>
      </section>
    </template>
  </div>
</template>

<style scoped>
.check-in-list {
  list-style: none;
  margin: 0;
  padding: 4px 20px;
}
</style>
