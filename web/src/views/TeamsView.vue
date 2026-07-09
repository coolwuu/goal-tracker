<script setup lang="ts">
import { nextTick, onMounted, reactive, ref } from 'vue'
import { useTeams } from '@/composables/useTeams'
import { useMembers } from '@/composables/useMembers'
import { useErrorToast } from '@/composables/useErrorToast'
import LoadingState from '@/components/LoadingState.vue'
import EmptyState from '@/components/EmptyState.vue'
import Avatar from '@/components/Avatar.vue'
import { formatDateTime } from '@/lib/date'
import type { Member } from '@/api/types'

interface MemberFormState {
  displayName: string
  email: string
  adding: boolean
  error: string | null
}

const { teams, loading: teamsLoading, fetchTeams, createTeam } = useTeams()
const { showError } = useErrorToast()

// One useMembers() instance per team, created lazily and cached in a plain
// (non-reactive) map — the composable's own refs stay reactive on their own;
// this map is just bookkeeping so each team gets exactly one instance.
const memberPanels: Record<string, ReturnType<typeof useMembers>> = {}
function panelFor(teamId: string) {
  if (!memberPanels[teamId]) {
    memberPanels[teamId] = useMembers(teamId)
  }
  return memberPanels[teamId]!
}
function membersOf(teamId: string): Member[] {
  return panelFor(teamId).members.value
}
function membersLoadingOf(teamId: string): boolean {
  return panelFor(teamId).loading.value
}

const memberForms = reactive<Record<string, MemberFormState>>({})
function formFor(teamId: string): MemberFormState {
  let form = memberForms[teamId]
  if (!form) {
    form = { displayName: '', email: '', adding: false, error: null }
    memberForms[teamId] = form
  }
  return form
}

// ---- New team disclosure ----
const newTeamOpen = ref(false)
const newTeamName = ref('')
const newTeamNameError = ref<string | null>(null)
const creatingTeam = ref(false)
const newTeamTriggerEl = ref<HTMLButtonElement | null>(null)
const newTeamInputEl = ref<HTMLInputElement | null>(null)

// ---- Add-member disclosure (one open at a time, app-wide) ----
const openAddMemberTeamId = ref<string | null>(null)
const addMemberTriggerEls: Record<string, HTMLButtonElement | null> = {}
const memberNameInputEls: Record<string, HTMLInputElement | null> = {}
const memberEmailInputEls: Record<string, HTMLInputElement | null> = {}

function setAddMemberTriggerEl(teamId: string, el: Element | null) {
  addMemberTriggerEls[teamId] = el as HTMLButtonElement | null
}
function setMemberNameInputEl(teamId: string, el: Element | null) {
  memberNameInputEls[teamId] = el as HTMLInputElement | null
}
function setMemberEmailInputEl(teamId: string, el: Element | null) {
  memberEmailInputEls[teamId] = el as HTMLInputElement | null
}

// ---- Highlight-flash for newly created rows ----
const flashedTeamId = ref<string | null>(null)
const flashedMemberId = ref<string | null>(null)

function flashTeam(teamId: string) {
  flashedTeamId.value = teamId
  setTimeout(() => {
    if (flashedTeamId.value === teamId) flashedTeamId.value = null
  }, 1000)
}
function flashMember(memberId: string) {
  flashedMemberId.value = memberId
  setTimeout(() => {
    if (flashedMemberId.value === memberId) flashedMemberId.value = null
  }, 1000)
}

onMounted(async () => {
  await fetchTeams()
  if (teams.value.length === 0) {
    // The empty-state CTA and the create action are the same control here.
    newTeamOpen.value = true
  } else {
    await Promise.all(teams.value.map((t) => panelFor(t.id).fetchMembers()))
  }
})

function openNewTeam() {
  newTeamOpen.value = true
  nextTick(() => newTeamInputEl.value?.focus())
}

function closeNewTeam() {
  // Zero teams: this panel is the only entry point — nothing to hide behind.
  if (teams.value.length === 0) return
  newTeamOpen.value = false
  newTeamNameError.value = null
  nextTick(() => newTeamTriggerEl.value?.focus())
}

async function submitNewTeam() {
  const trimmed = newTeamName.value.trim()
  newTeamNameError.value = null
  if (!trimmed) return
  creatingTeam.value = true
  const result = await createTeam(trimmed)
  creatingTeam.value = false
  if (result.ok) {
    newTeamName.value = ''
    closeNewTeam()
    flashTeam(result.team.id)
  } else {
    showError(result.error)
    const fieldError = result.error.problem.errors?.name?.[0] ?? result.error.problem.errors?.Name?.[0]
    if (fieldError) {
      newTeamNameError.value = fieldError
      nextTick(() => newTeamInputEl.value?.focus())
    }
  }
}

function toggleAddMember(teamId: string) {
  if (openAddMemberTeamId.value === teamId) {
    closeAddMember(teamId)
    return
  }
  openAddMemberTeamId.value = teamId
  formFor(teamId)
  nextTick(() => memberNameInputEls[teamId]?.focus())
}

function closeAddMember(teamId: string) {
  if (openAddMemberTeamId.value === teamId) {
    openAddMemberTeamId.value = null
  }
  nextTick(() => addMemberTriggerEls[teamId]?.focus())
}

async function submitMember(teamId: string) {
  const form = formFor(teamId)
  const name = form.displayName.trim()
  const email = form.email.trim()
  form.error = null
  if (!name || !email) return
  form.adding = true
  const result = await panelFor(teamId).createMember({ displayName: name, email })
  form.adding = false
  if (result.ok) {
    form.displayName = ''
    form.email = ''
    closeAddMember(teamId)
    flashMember(result.member.id)
  } else {
    showError(result.error)
    const fieldError = result.error.problem.errors?.email?.[0] ?? result.error.problem.errors?.Email?.[0]
    if (fieldError) {
      form.error = fieldError
      nextTick(() => memberEmailInputEls[teamId]?.focus())
    }
  }
}
</script>

<template>
  <div class="page">
    <div class="page-header">
      <div class="page-header__text">
        <h1>Teams & Members</h1>
        <p class="page-header__subtitle">Manage teams and who's on them.</p>
      </div>
      <button
        v-if="!teamsLoading && teams.length > 0"
        ref="newTeamTriggerEl"
        type="button"
        class="btn btn--primary btn--sm"
        :aria-expanded="newTeamOpen"
        aria-controls="new-team-panel"
        @click="openNewTeam"
      >
        + New team
      </button>
    </div>

    <Transition name="disclosure">
      <div v-if="newTeamOpen" id="new-team-panel" class="card" @keydown.escape="closeNewTeam">
        <h2>New team</h2>
        <form class="form-row" @submit.prevent="submitNewTeam">
          <div class="field">
            <label for="new-team-name">Team name</label>
            <input
              id="new-team-name"
              ref="newTeamInputEl"
              v-model="newTeamName"
              type="text"
              required
              placeholder="e.g. Engineering"
              :aria-invalid="newTeamNameError ? 'true' : undefined"
              :aria-describedby="newTeamNameError ? 'new-team-name-error' : undefined"
            />
            <p v-if="newTeamNameError" id="new-team-name-error" class="field-error">{{ newTeamNameError }}</p>
          </div>
          <div class="form-actions">
            <button v-if="teams.length > 0" type="button" class="btn btn--ghost btn--sm" @click="closeNewTeam">
              Cancel
            </button>
            <button class="btn btn--primary btn--sm" type="submit" :disabled="creatingTeam">
              {{ creatingTeam ? 'Creating…' : 'Create team' }}
            </button>
          </div>
        </form>
      </div>
    </Transition>

    <section class="section">
      <LoadingState v-if="teamsLoading" label="Loading teams…" />
      <EmptyState
        v-else-if="teams.length === 0"
        icon="◎"
        title="No teams yet"
        hint="Create your first team above to get started."
      />
      <div v-else class="stack">
        <article
          v-for="team in teams"
          :id="`team-${team.id}`"
          :key="team.id"
          class="card team-panel"
          :class="{ flash: flashedTeamId === team.id }"
        >
          <header class="team-panel__header">
            <div>
              <h2>{{ team.name }}</h2>
              <p class="page-header__subtitle">Created {{ formatDateTime(team.createdOn) }}</p>
            </div>
            <div class="cluster team-panel__meta">
              <span class="chip">{{ membersOf(team.id).length }} member{{ membersOf(team.id).length === 1 ? '' : 's' }}</span>
              <button
                :ref="(el) => setAddMemberTriggerEl(team.id, el as Element | null)"
                type="button"
                class="btn btn--secondary btn--sm"
                :aria-expanded="openAddMemberTeamId === team.id"
                :aria-controls="`add-member-panel-${team.id}`"
                @click="toggleAddMember(team.id)"
              >
                + Add member
              </button>
            </div>
          </header>

          <Transition name="disclosure">
            <form
              v-if="openAddMemberTeamId === team.id"
              :id="`add-member-panel-${team.id}`"
              class="team-panel__add-member"
              @submit.prevent="submitMember(team.id)"
              @keydown.escape="closeAddMember(team.id)"
            >
              <div class="form-row">
                <div class="field">
                  <label :for="`member-name-${team.id}`">Display name</label>
                  <input
                    :id="`member-name-${team.id}`"
                    :ref="(el) => setMemberNameInputEl(team.id, el as Element | null)"
                    v-model="formFor(team.id).displayName"
                    type="text"
                    required
                    placeholder="e.g. Alice Chen"
                  />
                </div>
                <div class="field">
                  <label :for="`member-email-${team.id}`">Email</label>
                  <input
                    :id="`member-email-${team.id}`"
                    :ref="(el) => setMemberEmailInputEl(team.id, el as Element | null)"
                    v-model="formFor(team.id).email"
                    type="email"
                    required
                    placeholder="alice@example.com"
                    :aria-invalid="formFor(team.id).error ? 'true' : undefined"
                    :aria-describedby="formFor(team.id).error ? `member-email-error-${team.id}` : undefined"
                  />
                </div>
              </div>
              <p v-if="formFor(team.id).error" :id="`member-email-error-${team.id}`" class="field-error">
                {{ formFor(team.id).error }}
              </p>
              <div class="form-actions">
                <button type="button" class="btn btn--ghost btn--sm" @click="closeAddMember(team.id)">Cancel</button>
                <button type="submit" class="btn btn--primary btn--sm" :disabled="formFor(team.id).adding">
                  {{ formFor(team.id).adding ? 'Adding…' : 'Add member' }}
                </button>
              </div>
            </form>
          </Transition>

          <LoadingState v-if="membersLoadingOf(team.id)" label="Loading members…" />
          <EmptyState v-else-if="membersOf(team.id).length === 0" dense icon="◎" title="No members yet">
            <button type="button" class="text-button" @click="toggleAddMember(team.id)">Add the first member</button>
          </EmptyState>
          <ul v-else class="team-panel__members">
            <li v-for="member in membersOf(team.id)" :key="member.id">
              <RouterLink
                :to="{ name: 'member-detail', params: { memberId: member.id } }"
                class="member-row"
                :class="{ flash: flashedMemberId === member.id }"
              >
                <Avatar :name="member.displayName" :seed="member.id" />
                <span class="member-row__name">{{ member.displayName }}</span>
                <span class="member-row__email">{{ member.email }}</span>
                <span class="member-row__chevron" aria-hidden="true">›</span>
              </RouterLink>
            </li>
          </ul>
        </article>
      </div>
    </section>
  </div>
</template>

<style scoped>
.team-panel__header {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  gap: var(--space-3);
  flex-wrap: wrap;
}

.team-panel__meta {
  flex-shrink: 0;
}

.team-panel__add-member {
  margin: var(--space-4) 0;
  padding: var(--space-4);
  background: var(--color-bg-subtle);
  border-radius: var(--radius-md);
}

.team-panel__members {
  list-style: none;
  margin: var(--space-3) 0 0;
  padding: 0;
  border-top: 1px solid var(--color-border);
}

.team-panel__members li + li {
  border-top: 1px solid var(--color-border);
}
</style>
