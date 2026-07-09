<script setup lang="ts">
import { computed, onMounted, ref, watch } from 'vue'
import { useOverview } from '@/composables/useOverview'
import LoadingState from '@/components/LoadingState.vue'
import EmptyState from '@/components/EmptyState.vue'
import StatusBadge from '@/components/StatusBadge.vue'
import { formatGoalDate, todayIso } from '@/lib/date'
import type { GoalStatus } from '@/api/types'

interface OverviewRow {
  key: string
  teamName: string
  memberId: string
  displayName: string
  goalId: string | null
  title: string | null
  status: GoalStatus | null
}

const { overview, loading, fetchOverview } = useOverview()

const selectedDate = ref(todayIso())

onMounted(() => fetchOverview(selectedDate.value))
watch(selectedDate, (date) => fetchOverview(date))

// Flatten the nested team → member → goal[] response into one row per goal;
// a member with no goal that date gets a single "no goal set" row.
// TODO(exercise: per-team completion rate) - a stats column/summary would
// aggregate over `overview` (Done ÷ total per team) here.
const rows = computed<OverviewRow[]>(() => {
  const result: OverviewRow[] = []
  for (const team of overview.value) {
    for (const member of team.members) {
      if (member.goals.length === 0) {
        result.push({
          key: `${member.memberId}-empty`,
          teamName: team.teamName,
          memberId: member.memberId,
          displayName: member.displayName,
          goalId: null,
          title: null,
          status: null,
        })
      } else {
        for (const goal of member.goals) {
          result.push({
            key: goal.goalId,
            teamName: team.teamName,
            memberId: member.memberId,
            displayName: member.displayName,
            goalId: goal.goalId,
            title: goal.title,
            status: goal.status,
          })
        }
      }
    }
  }
  return result
})
</script>

<template>
  <div class="page">
    <div class="page-header">
      <div class="page-header__text">
        <h1>Overview</h1>
        <p class="page-header__subtitle">Every team's goals for {{ formatGoalDate(selectedDate) }}, at a glance.</p>
      </div>
      <div class="cluster overview-date-field">
        <div class="field" style="max-width: 180px">
          <label for="overview-date">Date</label>
          <input id="overview-date" v-model="selectedDate" type="date" />
        </div>
        <button type="button" class="btn btn--ghost btn--sm" @click="selectedDate = todayIso()">Today</button>
      </div>
    </div>

    <section class="section">
      <LoadingState v-if="loading" label="Loading overview…" />
      <EmptyState
        v-else-if="rows.length === 0"
        icon="◎"
        title="Nothing to show for this date"
        hint="Add a team, a member, and a goal to see them here."
      >
        <RouterLink class="btn btn--secondary" to="/teams">Manage teams</RouterLink>
      </EmptyState>
      <div v-else class="card overview-table-wrap">
        <table class="overview-table" :aria-label="`Daily goals overview for ${formatGoalDate(selectedDate)}`">
          <thead>
            <tr>
              <th scope="col">Team</th>
              <th scope="col">Member</th>
              <th scope="col">Task</th>
              <th scope="col">Status</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="row in rows" :key="row.key">
              <td data-col="team">{{ row.teamName }}</td>
              <td data-col="member">
                <RouterLink :to="{ name: 'member-detail', params: { memberId: row.memberId } }">
                  {{ row.displayName }}
                </RouterLink>
              </td>
              <td data-col="task">
                <RouterLink v-if="row.goalId" :to="{ name: 'goal-detail', params: { goalId: row.goalId } }">
                  {{ row.title }}
                </RouterLink>
                <span v-else class="badge badge--dashed">No goal set</span>
              </td>
              <td data-col="status">
                <StatusBadge v-if="row.status" :status="row.status" />
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </section>
  </div>
</template>

<style scoped>
.overview-date-field {
  align-items: flex-end;
}

.overview-table-wrap {
  padding: 0;
  overflow-x: auto;
}

.overview-table {
  width: 100%;
  border-collapse: collapse;
  font-size: var(--text-base);
}

.overview-table th,
.overview-table td {
  text-align: left;
  padding: 10px var(--space-5);
  white-space: nowrap;
}

.overview-table th {
  color: var(--color-text-muted);
  font-size: var(--text-xs);
  font-weight: var(--font-weight-semibold);
  text-transform: uppercase;
  letter-spacing: 0.04em;
  border-bottom: 1px solid var(--color-border);
}

.overview-table tbody tr {
  border-bottom: 1px solid var(--color-border);
}
.overview-table tbody tr:last-child {
  border-bottom: none;
}
.overview-table tbody tr:hover,
.overview-table tbody tr:focus-within {
  background: var(--color-bg-subtle);
}

/* Below 640px: stacked card-per-row instead of relying only on horizontal
   scroll. Pure CSS (display:block on tr/td, hide thead) — no JS needed. */
@media (max-width: 640px) {
  .overview-table thead {
    position: absolute;
    width: 1px;
    height: 1px;
    overflow: hidden;
    clip: rect(0, 0, 0, 0);
  }

  .overview-table,
  .overview-table tbody {
    display: block;
    width: 100%;
  }

  .overview-table tr {
    display: flex;
    flex-wrap: wrap;
    align-items: center;
    gap: 2px var(--space-2);
    border-bottom: 1px solid var(--color-border);
    padding: var(--space-3) var(--space-5);
  }

  .overview-table td {
    display: inline;
    padding: 0;
    white-space: normal;
  }

  .overview-table td[data-col='team']::after {
    content: '·';
    margin: 0 var(--space-1);
    color: var(--color-text-faint);
  }

  .overview-table td[data-col='task'],
  .overview-table td[data-col='status'] {
    flex-basis: 100%;
  }

  .overview-table td[data-col='task'] {
    margin-top: 2px;
  }
}
</style>
