<script setup lang="ts">
import { onMounted, ref, watch } from 'vue'
import { membersApi } from '@/api/members'
import { teamsApi } from '@/api/teams'
import type { Goal, GoalStatus, Member, Team } from '@/api/types'
import { useGoals } from '@/composables/useGoals'
import { useErrorToast } from '@/composables/useErrorToast'
import Breadcrumbs from '@/components/Breadcrumbs.vue'
import LoadingState from '@/components/LoadingState.vue'
import EmptyState from '@/components/EmptyState.vue'
import GoalCard from '@/components/GoalCard.vue'
import { formatGoalDate, todayIso } from '@/lib/date'

const props = defineProps<{ memberId: string }>()

const { showError } = useErrorToast()

const member = ref<Member | null>(null)
const team = ref<Team | null>(null)
const memberLoading = ref(false)

const selectedDate = ref(todayIso())

const { goals, loading: goalsLoading, fetchGoals, createGoal, updateGoal, updateGoalStatus } = useGoals(
  props.memberId,
)

const statusErrors = ref<Record<string, string>>({})
const savingStatusFor = ref<string | null>(null)

const title = ref('')
const description = ref('')
const goalDate = ref(selectedDate.value)
const creatingGoal = ref(false)

async function loadMember() {
  memberLoading.value = true
  try {
    member.value = await membersApi.get(props.memberId)
    team.value = await teamsApi.get(member.value.teamId)
  } catch (err) {
    showError(err)
  } finally {
    memberLoading.value = false
  }
}

onMounted(() => {
  loadMember()
  fetchGoals(selectedDate.value)
})

watch(selectedDate, (date) => {
  goalDate.value = date
  fetchGoals(date)
})

async function submitGoal() {
  const t = title.value.trim()
  if (!t) return
  creatingGoal.value = true
  const goal = await createGoal({
    goalDate: goalDate.value,
    title: t,
    description: description.value.trim() || undefined,
  })
  creatingGoal.value = false
  if (goal) {
    title.value = ''
    description.value = ''
    // The composable optimistically appends the new goal regardless of date;
    // resync from the server if it was created for a different day than the
    // one currently shown.
    if (goal.goalDate !== selectedDate.value) {
      fetchGoals(selectedDate.value)
    }
  }
}

async function handleStatusChange(goal: Goal, status: GoalStatus) {
  savingStatusFor.value = goal.id
  const result = await updateGoalStatus(goal.id, status)
  savingStatusFor.value = null

  const { [goal.id]: _removed, ...rest } = statusErrors.value
  if (result.ok) {
    statusErrors.value = rest
  } else if (result.error.status === 422) {
    statusErrors.value = { ...rest, [goal.id]: result.error.problem.detail || result.error.problem.title }
  } else {
    statusErrors.value = rest
    showError(result.error)
  }
}

function handleGoalUpdate(goal: Goal, input: { title: string; description?: string }) {
  updateGoal(goal.id, input)
}
</script>

<template>
  <div class="page">
    <Breadcrumbs
      :items="[
        { label: 'Teams', to: { name: 'teams' } },
        { label: team?.name ?? '…', to: team ? { name: 'teams', hash: `#team-${team.id}` } : undefined },
        { label: member?.displayName ?? '…' },
      ]"
    />

    <div class="page-header">
      <div class="page-header__text">
        <h1>{{ member?.displayName ?? 'Member' }}</h1>
        <p v-if="member" class="page-header__subtitle">{{ member.email }}</p>
      </div>
      <div class="field" style="max-width: 180px">
        <label for="view-date">Viewing date</label>
        <input id="view-date" v-model="selectedDate" type="date" />
      </div>
    </div>

    <section class="section">
      <div class="card">
        <h2>New goal</h2>
        <form class="stack" @submit.prevent="submitGoal">
          <div class="form-row">
            <div class="field">
              <label for="goal-title">Title</label>
              <input id="goal-title" v-model="title" type="text" required placeholder="e.g. Ship the payments API" />
            </div>
            <div class="field" style="max-width: 170px">
              <label for="goal-date-input">Date</label>
              <input id="goal-date-input" v-model="goalDate" type="date" required />
            </div>
          </div>
          <div class="field">
            <label for="goal-description">Description</label>
            <textarea id="goal-description" v-model="description" rows="2" placeholder="Optional details" />
          </div>
          <!-- TODO(exercise: priority field) - a priority select would attach here. -->
          <div class="form-actions">
            <button class="btn btn--primary" type="submit" :disabled="creatingGoal">
              {{ creatingGoal ? 'Creating…' : 'Create goal' }}
            </button>
          </div>
        </form>
      </div>
    </section>

    <section class="section">
      <div class="section-title">
        <h2>Goals for {{ formatGoalDate(selectedDate) }}</h2>
        <!--
          TODO(exercise: carry over yesterday's goals) - a "Carry over from
          yesterday" button goes here, calling a future
          POST /api/goals/carry-over then fetchGoals(selectedDate).
        -->
      </div>
      <LoadingState v-if="goalsLoading" label="Loading goals…" />
      <EmptyState
        v-else-if="goals.length === 0"
        icon="◎"
        title="No goals for this date"
        hint="Create one above to get started."
      />
      <div v-else class="stack">
        <GoalCard
          v-for="goal in goals"
          :key="goal.id"
          :goal="goal"
          :status-error="statusErrors[goal.id]"
          :saving="savingStatusFor === goal.id"
          @update-status="(status) => handleStatusChange(goal, status)"
          @update-goal="(input) => handleGoalUpdate(goal, input)"
        />
      </div>
    </section>
  </div>
</template>
