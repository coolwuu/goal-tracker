# Check-Ins Specification

## Purpose
A CheckIn is an append-only progress note against a Goal: a Note and a
ProgressPercent. This capability covers adding a CheckIn to a Goal and
listing a Goal's CheckIns. CheckIns are never edited or deleted once
created.

## Requirements

### Requirement: Create CheckIn on a Goal
The system SHALL append a new CheckIn to an existing Goal from a non-empty
Note and a ProgressPercent between 0 and 100 inclusive.

#### Scenario: Successful creation
- **WHEN** a client POSTs `/api/goals/{goalId}/checkins` for an existing
  Goal, with a `Note` (non-empty, at most 1000 characters) and a
  `ProgressPercent` between 0 and 100 inclusive
- **THEN** the system creates the CheckIn against that Goal, responds
  `201 Created` with a `Location` header pointing at
  `GET /api/goals/{goalId}/checkins` (via `CreatedAtAction`), and returns the
  created CheckIn (`Id`, `GoalId`, `Note`, `ProgressPercent`, `CreatedOn`)

#### Scenario: Goal does not exist
- **WHEN** a client POSTs `/api/goals/{goalId}/checkins` for a `goalId` that
  does not match any Goal
- **THEN** the system responds `404 Not Found` as `application/problem+json`
  and no CheckIn is created

#### Scenario: Missing note or out-of-range percent
- **WHEN** a client POSTs `/api/goals/{goalId}/checkins` with a missing/blank
  `Note`, a `Note` over 1000 characters, or a `ProgressPercent` outside the
  0–100 range
- **THEN** the system responds `400 Bad Request` as `application/problem+json`
  with field-level validation errors, and no CheckIn is created

### Requirement: List a Goal's CheckIns
The system SHALL list all CheckIns for a given Goal, ordered by CreatedOn
(oldest first).

#### Scenario: Goal exists
- **WHEN** a client GETs `/api/goals/{goalId}/checkins` for an existing Goal
- **THEN** the system responds `200 OK` with every CheckIn for that Goal, in
  the order they were created (an empty array if the Goal has no CheckIns)

#### Scenario: Goal does not exist
- **WHEN** a client GETs `/api/goals/{goalId}/checkins` for a `goalId` that
  does not match any Goal
- **THEN** the system responds `404 Not Found` as `application/problem+json`
