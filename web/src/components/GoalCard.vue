<script setup lang="ts">
import { computed, ref } from 'vue'
import type { Goal, GoalStatus } from '@/api/types'
import StatusBadge from './StatusBadge.vue'
import { GOAL_STATUS_LABEL, nextStatusOptions } from '@/lib/goalStatus'

const props = defineProps<{
  goal: Goal
  /** Inline message when the last status change was an invalid transition (422). */
  statusError?: string | null
  saving?: boolean
}>()

const emit = defineEmits<{
  'update-status': [status: GoalStatus]
  'update-goal': [input: { title: string; description?: string }]
}>()

const editing = ref(false)
const title = ref(props.goal.title)
const description = ref(props.goal.description ?? '')

const nextOptions = computed(() => nextStatusOptions(props.goal.status))

const STATUS_ACCENT: Record<GoalStatus, string> = {
  Planned: 'var(--color-status-planned)',
  InProgress: 'var(--color-status-inprogress)',
  Done: 'var(--color-status-done)',
  Missed: 'var(--color-status-missed)',
}

const STATUS_ACTION_CLASS: Partial<Record<GoalStatus, string>> = {
  Done: 'btn--success-tint',
  Missed: 'btn--danger-tint',
}

function actionClassFor(status: GoalStatus): string {
  return STATUS_ACTION_CLASS[status] ?? 'btn--secondary'
}

function startEdit() {
  title.value = props.goal.title
  description.value = props.goal.description ?? ''
  editing.value = true
}

function cancelEdit() {
  editing.value = false
}

function save() {
  emit('update-goal', { title: title.value, description: description.value || undefined })
  editing.value = false
}
</script>

<template>
  <article
    class="card goal-card"
    :class="{ 'goal-card--editing': editing }"
    :style="{ '--goal-card-accent': STATUS_ACCENT[goal.status] }"
  >
    <template v-if="!editing">
      <header class="goal-card__header">
        <RouterLink :to="{ name: 'goal-detail', params: { goalId: goal.id } }" class="goal-card__title-link">
          <h3>{{ goal.title }}</h3>
        </RouterLink>
        <StatusBadge :status="goal.status" />
        <!-- TODO(exercise: priority field) - a priority badge would render
             here, next to StatusBadge, once the backend field exists. -->
      </header>

      <p v-if="goal.description" class="goal-card__description">{{ goal.description }}</p>

      <div class="cluster goal-card__actions">
        <button
          v-for="opt in nextOptions"
          :key="opt"
          class="btn btn--sm"
          :class="actionClassFor(opt)"
          :disabled="saving"
          :aria-label="`Mark '${goal.title}' as ${GOAL_STATUS_LABEL[opt]}`"
          @click="emit('update-status', opt)"
        >
          Mark {{ GOAL_STATUS_LABEL[opt] }}
        </button>
        <button class="btn btn--ghost btn--sm" @click="startEdit">Edit</button>
        <RouterLink :to="{ name: 'goal-detail', params: { goalId: goal.id } }" class="btn btn--ghost btn--sm">
          Check-ins →
        </RouterLink>
      </div>

      <p v-if="statusError" class="field-error">{{ statusError }}</p>
    </template>

    <form v-else class="stack" @submit.prevent="save">
      <div class="field">
        <label :for="`title-${goal.id}`">Title</label>
        <input :id="`title-${goal.id}`" v-model="title" type="text" required />
      </div>
      <div class="field">
        <label :for="`desc-${goal.id}`">Description</label>
        <textarea :id="`desc-${goal.id}`" v-model="description" rows="2" />
      </div>
      <div class="form-actions">
        <button type="button" class="btn btn--ghost btn--sm" @click="cancelEdit">Cancel</button>
        <button type="submit" class="btn btn--primary btn--sm">Save</button>
      </div>
    </form>
  </article>
</template>

<style scoped>
.goal-card {
  padding: 16px 18px;
  border-left: 4px solid var(--goal-card-accent, var(--color-border));
  transition: border-color 0.15s ease;
}

/* Obvious which card is mid-edit if the user scrolls. */
.goal-card--editing {
  border-color: var(--color-primary);
}

.goal-card__header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
}

.goal-card__title-link h3 {
  color: var(--color-text);
}
.goal-card__title-link:hover h3 {
  color: var(--color-primary);
}

.goal-card__description {
  margin-top: 6px;
  color: var(--color-text-muted);
  font-size: 14px;
}

.goal-card__actions {
  margin-top: 12px;
}
</style>
