# Goal Lifecycle Specification

## Purpose
A Goal's Status moves through a fixed lifecycle. This capability is the
single source of truth for which Status transitions are legal, independent
of the HTTP endpoint (`PATCH /api/goals/{id}/status`, in the goals capability)
that triggers them.

## Requirements

### Requirement: Goal Status values
The system SHALL define exactly four Goal Status values: `Planned`,
`InProgress`, `Done`, and `Missed`.

#### Scenario: New goal starts Planned
- **WHEN** a Goal is created
- **THEN** its Status is `Planned`

### Requirement: Allowed transitions from Planned
The system SHALL allow a Goal in `Planned` status to move to `InProgress`,
`Done`, or `Missed`.

#### Scenario: Planned to InProgress
- **WHEN** a Goal's Status is `Planned` and a transition to `InProgress` is
  requested
- **THEN** the transition is allowed and the Goal's Status becomes
  `InProgress`

#### Scenario: Planned to Done
- **WHEN** a Goal's Status is `Planned` and a transition to `Done` is
  requested
- **THEN** the transition is allowed and the Goal's Status becomes `Done`

#### Scenario: Planned to Missed
- **WHEN** a Goal's Status is `Planned` and a transition to `Missed` is
  requested
- **THEN** the transition is allowed and the Goal's Status becomes `Missed`

### Requirement: Allowed transitions from InProgress
The system SHALL allow a Goal in `InProgress` status to move to `Done` or
`Missed`, but not back to `Planned`.

#### Scenario: InProgress to Done
- **WHEN** a Goal's Status is `InProgress` and a transition to `Done` is
  requested
- **THEN** the transition is allowed and the Goal's Status becomes `Done`

#### Scenario: InProgress to Missed
- **WHEN** a Goal's Status is `InProgress` and a transition to `Missed` is
  requested
- **THEN** the transition is allowed and the Goal's Status becomes `Missed`

#### Scenario: InProgress back to Planned is illegal
- **WHEN** a Goal's Status is `InProgress` and a transition to `Planned` is
  requested
- **THEN** the transition is rejected with an
  `InvalidStatusTransitionException`, which the API surfaces as
  `422 Unprocessable Entity`

### Requirement: Done and Missed are terminal
The system SHALL NOT allow any transition out of `Done` or out of `Missed`.

#### Scenario: Done to any other status is illegal
- **WHEN** a Goal's Status is `Done` and a transition to `Planned`,
  `InProgress`, or `Missed` is requested
- **THEN** the transition is rejected with an
  `InvalidStatusTransitionException`, which the API surfaces as
  `422 Unprocessable Entity`

#### Scenario: Missed to any other status is illegal
- **WHEN** a Goal's Status is `Missed` and a transition to `Planned`,
  `InProgress`, or `Done` is requested
- **THEN** the transition is rejected with an
  `InvalidStatusTransitionException`, which the API surfaces as
  `422 Unprocessable Entity`

### Requirement: Single source of truth for transition rules
The system SHALL encode the allowed transitions in exactly one place
(`Domain/GoalStatusTransitions`), so every code path that changes a Goal's
Status enforces the same rules.

#### Scenario: Transition rule reused
- **WHEN** any part of the system needs to change a Goal's Status
- **THEN** it consults `GoalStatusTransitions.IsAllowed(from, to)` rather
  than re-implementing the allowed-transition rules
