# Goals Specification

## Purpose
A Goal captures one Member's intention for a specific date: a Title, an
optional Description, and a lifecycle Status. This capability covers creating
a Goal for a Member, listing a Member's Goals, reading a single Goal, editing
a Goal's Title/Description, and changing a Goal's Status.

## Requirements

### Requirement: Create Goal for a Member
The system SHALL create a new Goal for an existing Member from a GoalDate, a
non-empty Title, and an optional Description. A newly created Goal SHALL
start in the `Planned` status.

#### Scenario: Successful creation
- **WHEN** a client POSTs `/api/members/{memberId}/goals` for an existing
  Member, with a `GoalDate` that is set (not the default date value), a
  `Title` (non-empty, at most 200 characters), and an optional `Description`
  (at most 2000 characters)
- **THEN** the system creates the Goal with Status `Planned`, responds
  `201 Created` with a `Location` header pointing at
  `GET /api/goals/{id}` (via `CreatedAtAction`), and returns the created Goal
  (`Id`, `MemberId`, `GoalDate`, `Title`, `Description`, `Status`,
  `CreatedOn`, `ModifiedOn`)

#### Scenario: Member does not exist
- **WHEN** a client POSTs `/api/members/{memberId}/goals` for a `memberId`
  that does not match any Member
- **THEN** the system responds `404 Not Found` as `application/problem+json`
  and no Goal is created

#### Scenario: Missing goal date, title, or oversized fields
- **WHEN** a client POSTs `/api/members/{memberId}/goals` with a `GoalDate`
  left at its default (unset) value, a missing/blank `Title`, a `Title` over
  200 characters, or a `Description` over 2000 characters
- **THEN** the system responds `400 Bad Request` as `application/problem+json`
  with field-level validation errors, and no Goal is created

### Requirement: List a Member's Goals
The system SHALL list all Goals belonging to a given Member, ordered by
GoalDate, optionally filtered to a single date.

#### Scenario: List all goals for a member
- **WHEN** a client GETs `/api/members/{memberId}/goals` for an existing
  Member with no `date` query parameter
- **THEN** the system responds `200 OK` with every Goal belonging to that
  Member, ordered by `GoalDate` (an empty array if the Member has no Goals)

#### Scenario: Filter by date
- **WHEN** a client GETs `/api/members/{memberId}/goals?date=<GoalDate>` for
  an existing Member
- **THEN** the system responds `200 OK` with only that Member's Goals whose
  `GoalDate` equals the given date

#### Scenario: Member does not exist
- **WHEN** a client GETs `/api/members/{memberId}/goals` for a `memberId`
  that does not match any Member
- **THEN** the system responds `404 Not Found` as `application/problem+json`

### Requirement: Get Goal by id
The system SHALL return a single Goal by id, or a not-found error if it does
not exist.

#### Scenario: Goal exists
- **WHEN** a client GETs `/api/goals/{id}` for an existing Goal id
- **THEN** the system responds `200 OK` with that Goal's `Id`, `MemberId`,
  `GoalDate`, `Title`, `Description`, `Status`, `CreatedOn`, and `ModifiedOn`

#### Scenario: Goal does not exist
- **WHEN** a client GETs `/api/goals/{id}` for an id that does not match any
  Goal
- **THEN** the system responds `404 Not Found` as `application/problem+json`

### Requirement: Update Goal Title and Description
The system SHALL let a Goal's Title and Description be replaced in place.
Updating a Goal SHALL NOT change its Status or GoalDate.

#### Scenario: Successful update
- **WHEN** a client PUTs `/api/goals/{id}` for an existing Goal with a
  non-empty `Title` (at most 200 characters) and an optional `Description`
  (at most 2000 characters)
- **THEN** the system replaces the Goal's Title and Description, sets
  `ModifiedOn` to the current UTC time, responds `200 OK`, and returns the
  updated Goal

#### Scenario: Goal does not exist
- **WHEN** a client PUTs `/api/goals/{id}` for an id that does not match any
  Goal
- **THEN** the system responds `404 Not Found` as `application/problem+json`
  and nothing is changed

#### Scenario: Missing title or oversized fields
- **WHEN** a client PUTs `/api/goals/{id}` with a missing/blank `Title`, a
  `Title` over 200 characters, or a `Description` over 2000 characters
- **THEN** the system responds `400 Bad Request` as `application/problem+json`
  with field-level validation errors, and nothing is changed

### Requirement: Change Goal Status
The system SHALL let a Goal's Status be changed via a dedicated status
endpoint, enforcing the transition rules described in the goal-lifecycle
capability.

#### Scenario: Allowed transition
- **WHEN** a client PATCHes `/api/goals/{id}/status` for an existing Goal
  with a `Status` value that is a legal next status for the Goal's current
  Status
- **THEN** the system updates the Goal's Status, sets `ModifiedOn` to the
  current UTC time, responds `200 OK`, and returns the updated Goal

#### Scenario: Goal does not exist
- **WHEN** a client PATCHes `/api/goals/{id}/status` for an id that does not
  match any Goal
- **THEN** the system responds `404 Not Found` as `application/problem+json`

#### Scenario: Disallowed transition
- **WHEN** a client PATCHes `/api/goals/{id}/status` with a `Status` value
  that is not a legal next status for the Goal's current Status
- **THEN** the system responds `422 Unprocessable Entity` as
  `application/problem+json`, and the Goal's Status is unchanged
