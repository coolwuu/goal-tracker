# Teams Specification

## Purpose
Teams are the top-level grouping in Goal Tracker: every Member belongs to exactly
one Team, and the manager overview is organized team-by-team. This capability
covers creating and reading Teams.

## Requirements

### Requirement: Create Team
The system SHALL create a new Team from a unique, non-empty Name.

#### Scenario: Successful creation
- **WHEN** a client POSTs `/api/teams` with a `Name` that is non-empty, at most
  100 characters, and not already used by another Team
- **THEN** the system creates the Team, responds `201 Created` with a
  `Location` header pointing at `GET /api/teams/{id}` (via `CreatedAtAction`),
  and returns the created Team (`Id`, `Name`, `CreatedOn`, `ModifiedOn`)

#### Scenario: Blank or missing name
- **WHEN** a client POSTs `/api/teams` with a `Name` that is empty or missing
- **THEN** the system responds `400 Bad Request` as `application/problem+json`
  with a field-level validation error, and no Team is created

#### Scenario: Name too long
- **WHEN** a client POSTs `/api/teams` with a `Name` longer than 100 characters
- **THEN** the system responds `400 Bad Request` as `application/problem+json`
  and no Team is created

#### Scenario: Duplicate name
- **WHEN** a client POSTs `/api/teams` with a `Name` that already belongs to
  an existing Team
- **THEN** the system rejects the request without creating a second Team,
  because Team Name is enforced unique by a database constraint

### Requirement: List Teams
The system SHALL list all Teams ordered by Name.

#### Scenario: List all teams
- **WHEN** a client GETs `/api/teams`
- **THEN** the system responds `200 OK` with every Team, ordered alphabetically
  by Name (an empty array if no Teams exist)

### Requirement: Get Team by id
The system SHALL return a single Team by its id, or a not-found error if it
does not exist.

#### Scenario: Team exists
- **WHEN** a client GETs `/api/teams/{id}` for an existing Team id
- **THEN** the system responds `200 OK` with that Team's `Id`, `Name`,
  `CreatedOn`, and `ModifiedOn`

#### Scenario: Team does not exist
- **WHEN** a client GETs `/api/teams/{id}` for an id that does not match any
  Team
- **THEN** the system responds `404 Not Found` as `application/problem+json`
