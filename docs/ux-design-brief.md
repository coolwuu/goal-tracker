# Goal Tracker — UX/Visual Design Brief

Scope: (1) merge `/teams` + `/teams/:teamId` into one **Teams & Members** page,
(2) lift visual quality app-wide via tokens + component polish. No new features,
no per-team stats/charts. Written against the current codebase (`web/src/**`,
`web/src/style.css`) so every instruction maps onto an existing file/class.

---

## 1. Design rationale

Keep the current indigo-on-neutral identity — don't reskin, sharpen it. Deepen
the neutral scale slightly (cooler, more contrast between surface/bg/border),
introduce a real type scale and a 4px spacing rhythm so hierarchy comes from
layout, not just bold text, and replace the flat 4-color status system with a
colorblind-safe palette (slate / blue / teal-green / vermillion) where the two
**terminal** states (Done, Missed) get solid high-contrast badges and the two
**transient** states (Planned, In progress) get soft tints — so a table or goal
board reads at a glance without reading every label. For Teams & Members, use
**always-expanded team panels** (not an accordion, not master–detail): the
manager's job here is glanceable review of a handful of teams plus occasional
add actions — collapsing teams behind a click hides exactly what the page
exists to show, and with 2–6 teams in a demo there's no scale problem an
accordion would be solving. Every "create" action (team, member) starts
collapsed behind a small trigger button and reveals an inline form in place —
no modals, one consistent interaction language for the whole app. Reuse the
existing hand-rolled component set (`StatusBadge`, `GoalCard`, `EmptyState`,
`.card`) — evolve tokens and add two small components (`Avatar`, a check-in
timeline) so this reads as a polish pass, not a rewrite.

---

## 2. Design tokens

Drop-in replacement for the `:root` block in `web/src/style.css`. Keeps the
existing variable **names** used elsewhere in the app where possible (so
existing component CSS mostly keeps working); additions are new names.

```css
:root {
  /* ---- neutrals (cooler, more range than current) ---- */
  --color-bg: #f5f6fb;
  --color-bg-subtle: #eceef5;       /* nested/hover surfaces, table row hover */
  --color-surface: #ffffff;
  --color-border: #e1e4ec;
  --color-border-strong: #c7ccd9;   /* hover borders, dividers that need to read */
  --color-text: #161a23;
  --color-text-muted: #5b6472;
  --color-text-faint: #93a0b2;

  /* ---- brand ---- */
  --color-primary: #4f46e5;
  --color-primary-hover: #4338ca;
  --color-primary-active: #3730a3;
  --color-primary-bg: #eef0ff;
  --color-focus-ring: #4f46e5;      /* used with outline, not box-shadow — see a11y */

  /* ---- status (colorblind-safe: Okabe–Ito-inspired blue/teal-green/vermillion,
         avoids a pure red/green pair). Each color works BOTH as dark text on its
         own light "-bg" tint, and as white text on itself as a solid fill —
         contrast spot-checked via WCAG relative-luminance formula:
         slate 7.6:1, blue 6.7:1, teal-green 5.5:1, vermillion 5.2:1 (all ≥ 4.5:1 AA). */
  --color-status-planned: #475569;       /* soft/tinted badge only */
  --color-status-planned-bg: #eef1f5;
  --color-status-inprogress: #1d4ed8;    /* soft/tinted badge only */
  --color-status-inprogress-bg: #e3ecfd;
  --color-status-done: #047857;          /* solid badge, white text/icon */
  --color-status-done-bg: #e1f5ec;
  --color-status-missed: #c2410c;        /* solid badge, white text/icon */
  --color-status-missed-bg: #fce8db;

  /* generic semantic (banners, field errors — distinct from status-* above) */
  --color-danger: #dc2626;
  --color-danger-bg: #fef2f2;
  --color-success: #16a34a;
  --color-success-bg: #f0fdf4;
  --color-warning: #d97706;
  --color-warning-bg: #fffbeb;
  --color-info: #2563eb;
  --color-info-bg: #eff6ff;

  /* ---- avatar palette (decorative only — never used to convey status) ----
     Chosen at ~600/700 weight so white initials stay ≥4.5:1; avoid 500-weight
     ambers/yellows (measured ~2–3:1 with white — fails AA). */
  --avatar-1: #4f46e5; /* indigo */
  --avatar-2: #be123c; /* rose-700 */
  --avatar-3: #0d9488; /* teal-600 */
  --avatar-4: #b45309; /* amber-700 */
  --avatar-5: #7c3aed; /* violet-600 */
  --avatar-6: #0369a1; /* sky-700 */

  /* ---- type scale (px, matches existing file convention — no rem/root dependency) ---- */
  --text-xs: 12px;
  --text-sm: 13px;
  --text-base: 15px;   /* body */
  --text-md: 16px;     /* card titles, emphasized body */
  --text-lg: 19px;     /* h2 / section titles */
  --text-xl: 25px;     /* h1 page titles (was 22px) */
  --line-height-tight: 1.25;
  --line-height-normal: 1.55;
  --font-weight-medium: 500;
  --font-weight-semibold: 600;
  --font-weight-bold: 700;

  /* ---- spacing (4px grid) ---- */
  --space-1: 4px;
  --space-2: 8px;
  --space-3: 12px;
  --space-4: 16px;
  --space-5: 20px;
  --space-6: 24px;
  --space-8: 32px;
  --space-10: 40px;
  --space-12: 48px;
  --space-16: 64px;

  /* ---- radius (slightly softer/larger than current) ---- */
  --radius-sm: 8px;    /* was 6px */
  --radius-md: 12px;   /* was 10px */
  --radius-lg: 20px;   /* was 16px */
  --radius-full: 999px;

  /* ---- shadow (layered, more considered depth) ---- */
  --shadow-xs: 0 1px 2px rgba(15, 23, 42, 0.05);
  --shadow-sm: 0 1px 3px rgba(15, 23, 42, 0.08), 0 1px 2px rgba(15, 23, 42, 0.04);
  --shadow-md: 0 8px 20px rgba(15, 23, 42, 0.10), 0 2px 6px rgba(15, 23, 42, 0.05);

  --font-sans:
    -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial,
    sans-serif; /* keep system stack — no webfont; a demo shouldn't depend on network */

  color-scheme: light;
}

/* Breakpoints — no CSS custom-media without a build step; use these literal
   values consistently in @media rules across all files:
   480px (tight mobile), 640px (mobile→small tablet), 768px, 1024px (desktop). */
```

### Optional dark mode (P2 — do after the light theme is solid)

Toggle via `document.documentElement.dataset.theme = 'dark' | 'light'`
persisted in `localStorage`; apply it in an inline snippet in `index.html`
*before* the app mounts to avoid a flash of the wrong theme. A small icon
button in the app bar (sun/moon) flips it. Same variable names, only these
need dark values — solid Done/Missed badges are reused as-is (they already
sit on a fixed white-text/dark-fill contrast independent of page theme):

```css
[data-theme='dark'] {
  --color-bg: #0f1218;
  --color-bg-subtle: #171b23;
  --color-surface: #1a1e27;
  --color-border: #2a2f3b;
  --color-border-strong: #3a4150;
  --color-text: #e7eaf0;
  --color-text-muted: #9aa3b2;
  --color-text-faint: #6b7383;

  --color-primary: #818cf8;
  --color-primary-hover: #a5b4fc;
  --color-primary-bg: rgba(129, 140, 248, 0.16);

  --color-status-planned: #cbd5e1;
  --color-status-planned-bg: rgba(203, 213, 225, 0.14);
  --color-status-inprogress: #93c5fd;
  --color-status-inprogress-bg: rgba(147, 197, 253, 0.16);
  /* status-done / status-missed unchanged: solid fill + white text/icon */

  --shadow-xs: none;
  --shadow-sm: 0 1px 0 rgba(0, 0, 0, 0.4);
  --shadow-md: 0 8px 20px rgba(0, 0, 0, 0.45);

  color-scheme: dark;
}
```

Re-run the AA contrast check on the dark values specifically before shipping —
don't assume the light-theme math transfers.

---

## 3. The merged "Teams & Members" page

**Route:** keep `/teams` (`TeamsView.vue`), fold `TeamDetailView.vue`'s content
into it, delete `TeamDetailView.vue`. Remove the `/teams/:teamId` route, or —
if you want deep-linkable teams for free — keep it registered as a redirect to
`/teams` (`router.push({ name: 'teams', hash: '#team-' + teamId })`) so old
links still land somewhere sensible. Update the middle breadcrumb segment in
`MemberDetailView.vue` and `GoalDetailView.vue` (currently `{ name:
'team-detail', params: { teamId } }`) to point at `{ name: 'teams', hash:
'#team-' + team.id }` instead.

**Layout choice: stacked, always-expanded team panels** (not an accordion, not
a two-pane master–detail). Rationale: a manager's primary task here is
*reviewing* who's on which team, and *occasionally* adding a team or member —
an accordion optimizes for "hide most content most of the time," which is the
wrong bet when there are only a handful of teams and the whole point of
merging the two pages was to remove a click, not add one back. A master–detail
pane also forces an explicit "select a team first" step before members are
visible, which duplicates the navigation the merge is meant to eliminate. Data
loading: fetch the team list once, then fetch each team's members in parallel
(`useMembers(team.id)` per team, `Promise.all` at mount) — trivial at demo
scale (2–6 teams), no pagination needed.

### Wireframe — desktop (≥768px)

```
┌──────────────────────────────────────────────────────────────────────┐
│ ◎ Goal Tracker                                Overview   Teams        │  ← AppShell
├──────────────────────────────────────────────────────────────────────┤
│  Teams & Members                                      [ + New team ] │  ← collapsed by default
│  Manage teams and who's on them.                                     │
│                                                                        │
│  ╭ (only while expanded) ─────────────────────────────────────────╮  │
│  │ Team name  [___________________________]   [Cancel] [Create]  │  │
│  ╰──────────────────────────────────────────────────────────────╯  │
│                                                                        │
│  ┌ Engineering ····················· 2 members ·· [ + Add member ]┐  │
│  │ Created Jul 6, 2026                                             │  │
│  │ ──────────────────────────────────────────────────────────────  │  │
│  │ (AC) Alice Chen                    alice.chen@example.com    ›  │  │
│  │ (BN) Bob Nguyen                    bob.nguyen@example.com    ›  │  │
│  └──────────────────────────────────────────────────────────────┘  │
│                                                                        │
│  ┌ Design ··························· 1 member ··· [ + Add member ]┐  │
│  │ Created Jul 6, 2026                                             │  │
│  │ ──────────────────────────────────────────────────────────────  │  │
│  │ (CD) Carol Diaz                    carol.diaz@example.com     ›  │  │
│  └──────────────────────────────────────────────────────────────┘  │
└──────────────────────────────────────────────────────────────────────┘
```
`(AC)` = a small round `Avatar` with initials, not literal parentheses text.

### Wireframe — mobile (~360–420px)

```
┌───────────────────────────┐
│ ◎  Goal Tracker           │
├───────────────────────────┤
│ Teams & Members           │
│ Manage teams & members    │
│               [+ New team]│
│                            │
│ ┌ Engineering ───────────┐│
│ │ 2 members    [+ Add]   ││
│ │ ────────────────────── ││
│ │ (AC) Alice Chen      › ││
│ │      alice.chen@ex...  ││
│ │ ────────────────────── ││
│ │ (BN) Bob Nguyen      › ││
│ │      bob.nguyen@ex...  ││
│ └────────────────────────┘│
│                            │
│ ┌ Design ────────────────┐│
│ │ 1 member     [+ Add]   ││
│ │ (CD) Carol Diaz      › ││
│ │      carol.diaz@ex...  ││
│ └────────────────────────┘│
└───────────────────────────┘
```
Below 480px: email drops to a second line under the name (muted, `--text-xs`,
`text-overflow: ellipsis`); the team header wraps to two lines if needed
(name+count on line 1, `+ Add member` right-aligned or full-width below).

### Component / interaction spec

**"+ New team" (page header, top-right)**
- Renders as `.btn.btn--primary.btn--sm` with `aria-expanded` + `aria-controls="new-team-panel"`.
- Default: collapsed. **Exception:** if there are zero teams, auto-expand the
  panel and hide/disable the trigger (the `EmptyState` CTA and the form would
  otherwise duplicate each other).
- Click → reveals `#new-team-panel`: a `.card` with the `Team name` field +
  `Cancel` / `Create team` actions, inserted directly under the page header.
  Expand/collapse via a height+opacity transition, ~180ms ease; instant
  show/hide under `prefers-reduced-motion: reduce`.
- Focus moves into the `Team name` input on expand; `Escape` or `Cancel`
  collapses it and returns focus to the trigger button.
- Validation: required, trimmed; surface a duplicate-name (409/400) error both
  as the existing global `ErrorBanner` *and* an inline `.field-error` under the
  input if the API returns a field-level message.
- On success: new team panel collapses, a new team section appears at the
  bottom of the list with a brief background flash (`--color-primary-bg`,
  fading over ~1s; skip the flash under reduced motion) so it's easy to spot,
  and focus returns to the "+ New team" trigger.

**"+ Add member" (per team-card header, right-aligned)**
- Same trigger/disclosure pattern, scoped per team:
  `aria-controls="add-member-panel-{teamId}"`.
- Only one add-member panel open at a time app-wide — opening one auto-closes
  any other open one, so the page doesn't accumulate several open forms.
- Reveals an inline row directly below the team header: `Display name` +
  `Email` side by side (≥480px) or stacked (<480px), plus `Cancel` / `Add
  member`. Email uses `type="email"` for built-in client validation.
- On success: new member row appended to that team's list with the same
  highlight-flash, form collapses, focus returns to that team's trigger.

**Empty states**
- Zero teams (page-level): existing `EmptyState` component, icon `◎`, title
  "No teams yet," hint "Create your first team above to get started" — form
  is auto-expanded per above, so the CTA and the action are the same control.
- A team with zero members: **not** a full `EmptyState` (too heavy nested
  inside a card). Add a `dense` prop to `EmptyState.vue` (smaller padding,
  ~`--space-4` instead of 48px, no big icon glyph) and use it inline: "No
  members yet" + a text-button that opens that team's Add-member panel.

**Click-through to a member**
- The entire member row is a `RouterLink` to `{ name: 'member-detail', params:
  { memberId } }` — not just the name text. New `.member-row` style (distinct
  from the existing `.card--interactive` grid-card treatment, which lifts on
  hover — wrong feel for a compact list row): background tint to
  `--color-bg-subtle` on hover/focus-visible, the trailing `›` chevron shifts
  `translateX(2px)` on hover only (skip under reduced motion). Minimum row
  height 44px for touch targets.

---

## 4. Per-screen polish notes

### Overview (`OverviewView.vue`) — keep read-only, polish only
- Give the `<table>` a real accessible name: `aria-label="Daily goals overview for {date}"` or a (can be visually-hidden) `<caption>`; add `scope="col"` to every `<th>`.
- Restyle the "No goal set" cell from italic text to a neutral dashed/outline
  pill (reuse the badge shape, `border: 1px dashed var(--color-border-strong)`,
  text `--color-text-faint`) so the empty case reads as consistently as a
  status, not as a stray text string.
- `StatusBadge` gets its icon (see §5) — small win, same component everywhere.
- Row hover: background `--color-bg-subtle` (was `--color-bg`, currently too
  close to the page background to read).
- **Responsive (P1):** below 640px, convert to a stacked card-per-row layout
  instead of relying only on horizontal scroll — each row becomes a compact
  card: `Team · Member` as a header line, `Task` + `StatusBadge` below. Pure
  CSS (`display: block` on `tr`/`td`, hide `thead`) is enough; no JS needed.
  If time-boxed, horizontal scroll (current behavior) is an acceptable P0
  fallback — just make sure the scroll container has a visible affordance
  (e.g. a subtle right-edge gradient fade) so it doesn't look cut off.
- Date field: add a small "Today" chip/button next to it that resets
  `selectedDate` to `todayIso()` — cheap, useful during a live demo when you've
  been clicking around other dates.

### MemberDetail (`MemberDetailView.vue`, `GoalCard.vue`) — goals board
- `GoalCard`: add a 4px left accent border in the goal's status color
  (`--color-status-*`) so the board is scannable by color from a distance —
  the strongest single visual upgrade available on this screen.
- Recolor the quick-action buttons to preview their outcome: "Mark Done" uses
  a success-tinted secondary style (border/text `--color-status-done`,
  background `--color-status-done-bg` on hover), "Mark Missed" uses the
  vermillion equivalent. "Edit" and "Check-ins →" stay the plain ghost style
  they already have.
- Keep the "New goal" form expanded by default (unlike the Teams & Members
  forms) — creating today's goal is the primary action on this screen, not an
  occasional one; only widen the spacing (`--space-6` card padding) and align
  the Title/Date fields on the existing `.form-row`.
- Editing state (inline form inside `GoalCard`): give the card a
  `border-color: var(--color-primary)` while `editing` is true, so it's
  obvious which card is mid-edit if the user scrolls.

### GoalDetail (`GoalDetailView.vue`, `CheckInItem.vue`) — check-ins
- Promote the `StatusBadge` here to a `size="lg"` variant (see §5) — it's the
  single most important piece of state on this screen and currently renders
  at the same tiny size as everywhere else.
- Turn the check-in list into a light timeline: a 2px vertical connector line
  behind each `CheckInItem`, with a small filled dot (color = `--color-primary`)
  marking each entry instead of the current plain `<li>` divider. Keep the
  existing progress bar, just thicken it slightly (6px → 8px) and round both
  ends.
- Progress `<input type="range">`: keep as-is functionally; the custom
  webkit/moz track-fill styling to visually match progress is a nice-to-have
  (P2) — cross-browser range styling is fiddly and not worth the time for a
  demo unless there's slack left.

### AppShell / nav (`AppShell.vue`)
- Add a 3px gradient top bar (`linear-gradient(90deg, var(--color-primary), #7c3aed)`)
  above the app bar — one line of CSS, gives the shell a designed, branded
  edge instead of a flat white slab.
- Active nav link: keep the existing tinted-background treatment, add a 2px
  bottom indicator bar (`::after`, `background: var(--color-primary)`) for a
  stronger, more conventional "you are here" signal.
- Add a visually-hidden "Skip to content" link as the first focusable element
  in `AppShell.vue`, targeting a `#main-content` id on the `<main>` element.
- At <380px, drop the "Goal Tracker" wordmark text (keep the `◎` mark) so the
  brand + both nav links don't crowd; two nav items is few enough that a
  hamburger menu is unnecessary complexity at any width in scope.

---

## 5. Component specs

### Buttons (`.btn`)
| Variant | Default | Hover | Focus-visible | Disabled |
|---|---|---|---|---|
| `--primary` | bg `--color-primary`, white text | bg `--color-primary-hover` | `outline: 2px solid var(--color-focus-ring); outline-offset: 2px` | `opacity: .55`, `cursor: not-allowed`, no hover/active states |
| `--secondary` | surface bg, `--color-border` border, `--color-text` | border → `--color-primary`, text → `--color-primary` | same outline | same |
| `--ghost` | transparent, `--color-text-muted` | bg `--color-primary-bg`, text `--color-primary` | same outline | same |
| `--success-tint` *(new, for "Mark Done")* | transparent, border+text `--color-status-done` | bg `--color-status-done-bg` | same outline | same |
| `--danger-tint` *(new, for "Mark Missed")* | transparent, border+text `--color-status-missed` | bg `--color-status-missed-bg` | same outline | same |

Sizes: default (`padding: 8px 14px`, `--text-sm`) and `--sm` (`padding: 5px
10px`, `--text-xs`+2px) — unchanged from current. Active/pressed state
(`:active:not(:disabled)`): darken bg one step further (`--color-primary-active`
for primary) and remove any hover transform, so pressing reads as pressing.

### Cards (`.card`)
- Base unchanged (`--color-surface` bg, `--color-border` border,
  `--radius-lg`, `--shadow-sm`, now `--space-6` padding instead of flat 20px).
- `.card--interactive` (grid cards — Overview's non-table cards don't use
  this, Teams grid did before the merge and may still elsewhere): hover lifts
  `translateY(-1px)` + `--shadow-md`, border → `--color-border-strong`. Keep,
  but do **not** reuse this class for the new `.member-row` (see §3 — rows get
  a flatter tint-only hover, not a lift).
- New `.member-row`: no border/shadow of its own (lives inside the team
  card), `padding: var(--space-3) var(--space-4)`, `border-radius:
  var(--radius-sm)` on hover/focus background only, min-height 44px.

### Table (`.overview-table`)
- Header cells: uppercase, `--text-xs`, `--font-weight-semibold`,
  `--color-text-muted`, `letter-spacing: 0.04em` (unchanged look, just tokenized).
- Row hover: bg `--color-bg-subtle` (see §4).
- Row focus-within (keyboard tabbing through links inside a row): same
  background as hover, so keyboard users get the same "which row am I on"
  cue as mouse users.
- Cell padding: `10px var(--space-5)` (was `10px 20px` — same value, tokenized).

### Form fields (`.field`, inputs/textarea/select)
- Label: `--text-sm`, `--font-weight-semibold`, `--color-text-muted` (unchanged).
- Input default border `--color-border`; focus border `--color-primary` **plus**
  `outline: 2px solid var(--color-focus-ring); outline-offset: 1px` (currently
  focus is border-color only, which fails the "visible focus indicator" bar
  for low-vision users on a 1px border change).
- Invalid state (new): `border-color: var(--color-danger)` +
  `aria-invalid="true"` when a field has an associated `.field-error`, with
  the error `<p>` linked via `aria-describedby`.
- Disabled: `background: var(--color-bg-subtle)`, `color:
  var(--color-text-faint)`, `cursor: not-allowed`.

### StatusBadge (`StatusBadge.vue`)
- Keep the existing `GOAL_STATUS_BADGE` mapping (`gray | blue | green | red`)
  as-is — just restyle what those four classes mean in CSS per the tokens in
  §2, and add a leading icon glyph (decorative, `aria-hidden="true"`; the
  text label remains the accessible name):
  - `badge--gray` (Planned): tint bg/text, icon `○`
  - `badge--blue` (In progress): tint bg/text, icon `◐`
  - `badge--green` (Done): **solid** bg `--color-status-done`, white text/icon `✓`
  - `badge--red` (Missed): **solid** bg `--color-status-missed`, white text/icon `✕`
- Add a `size` prop (`sm` default, `lg` for `GoalDetailView`'s header use):
  `lg` bumps padding to `6px 14px` and font to `--text-sm`.

### Badges / chips
- `.badge` (status, above) vs. new `.chip` (neutral, non-semantic — e.g. "2
  members" count): pill shape, `background: var(--color-bg-subtle)`, `color:
  var(--color-text-muted)`, no icon. Keeps status meaning (color = badge)
  visually distinct from plain metadata (gray = chip).

### Avatar (new component, `Avatar.vue`)
- 32px circle (28px in dense contexts, 40–48px on `MemberDetailView`'s header
  if adopted there), initials (first letter of first + last name), white
  text, `--font-weight-semibold`, background picked deterministically from
  `--avatar-1..6` via a simple hash of the member's id/name — decorative only,
  never used to convey goal status.

---

## 6. Accessibility checklist (must satisfy before calling this done)

- [ ] Every status is conveyed by icon **and** text label, never color alone
      (already true via `GOAL_STATUS_LABEL`; keep it true after restyling).
- [ ] All four status color pairs (text-on-tint and white-on-solid) verified
      ≥ 4.5:1 with a contrast tool (WebAIM or similar) — spot-checked by hand
      in §2, re-verify in-browser with the final hex values.
- [ ] Avatar palette: confirm white initials ≥ 4.5:1 on all 6 colors (amber
      and violet are the tightest — this is why they're pinned at 700/600
      weight, not 500).
- [ ] Focus indicator on every interactive element (links, buttons, inputs,
      disclosure triggers, table-row links) uses a real `outline` (not only
      `box-shadow`/border-color) so it still shows under Windows High
      Contrast / forced-colors mode.
- [ ] Disclosure triggers ("+ New team", "+ Add member") use `aria-expanded`
      + `aria-controls`; the panel they control is a real DOM region, not just
      a CSS visibility toggle.
- [ ] Every input has a `<label for>` (already the pattern — keep it).
  Required fields marked with the `required` attribute; on submit failure
      focus moves to the first invalid field; field errors linked via
      `aria-describedby`.
- [ ] Status-change buttons ("Mark Done", "Mark Missed") get an accessible
      name that disambiguates *which* goal when several `GoalCard`s are on
      screen, e.g. `aria-label="Mark 'Ship checkout redesign' as Done"`.
- [ ] Table: `aria-label` or `<caption>` states what date is being shown;
      every `<th>` has `scope="col"`.
- [ ] Skip-to-content link present and functional (`AppShell.vue`).
- [ ] All non-essential motion (hover lift/translate, form
      expand/collapse, highlight-flash, timeline dot transitions) wrapped so
      `@media (prefers-reduced-motion: reduce)` disables or instant-swaps it.
- [ ] Minimum 44×44px touch target on member rows, chevrons, and small icon
      buttons.
- [ ] Keyboard-only pass: can create a team, add a member, and click through
      to a member's goals using only Tab/Enter/Escape, in a sensible order,
      with focus always landing somewhere visible and sensible after each
      action (see §3's focus-return rules).
- [ ] If dark mode ships: contrast re-verified independently for every dark
      token pair — don't assume the light-theme numbers carry over.

---

### Suggested implementation order (P0 → P2, not required but keeps scope sane)
1. **P0** — tokens (§2, light only) dropped into `style.css`; StatusBadge
   restyle + icon; button variant additions.
2. **P0** — merged Teams & Members page (§3) with inline add-team/add-member.
3. **P1** — per-screen polish notes (§4): GoalCard accent border + tinted
   quick actions, AppShell gradient bar + active indicator, Overview empty-cell
   pill.
4. **P1** — accessibility checklist pass (§6).
5. **P2** — check-in timeline visual, responsive card-fallback for the
   Overview table, dark mode.
