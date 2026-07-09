# Members Specification

## Purpose
Members belong to exactly one Team and are the entity that owns daily Goals.
This capability covers creating a Member under a Team, listing a Team's
Members, and reading a single Member.

## Requirements

### Requirement: Create Member under a Team
The system SHALL create a new Member under an existing Team from a
non-empty DisplayName and a unique, valid Email.

#### Scenario: Successful creation
- **WHEN** a client POSTs `/api/teams/{teamId}/members` for an existing Team,
  with a `DisplayName` (non-empty, at most 100 characters) and an `Email`
  (non-empty, at most 200 characters, a valid email address, and not already
  used by another Member)
- **THEN** the system creates the Member under that Team, responds
  `201 Created` with a `Location` header pointing at
  `GET /api/members/{id}` (via `CreatedAtAction`), and returns the created
  Member (`Id`, `TeamId`, `DisplayName`, `Email`, `CreatedOn`, `ModifiedOn`)

#### Scenario: Team does not exist
- **WHEN** a client POSTs `/api/teams/{teamId}/members` for a `teamId` that
  does not match any Team
- **THEN** the system responds `404 Not Found` as `application/problem+json`
  and no Member is created

#### Scenario: Invalid display name or email
- **WHEN** a client POSTs `/api/teams/{teamId}/members` with a missing/blank
  `DisplayName`, a `DisplayName` over 100 characters, a missing/blank `Email`,
  an `Email` over 200 characters, or an `Email` that is not a valid email
  address
- **THEN** the system responds `400 Bad Request` as `application/problem+json`
  with field-level validation errors, and no Member is created

#### Scenario: Duplicate email
- **WHEN** a client POSTs `/api/teams/{teamId}/members` with an `Email` that
  already belongs to an existing Member
- **THEN** the system rejects the request without creating a second Member,
  because Member Email is enforced unique by a database constraint

### Requirement: List a Team's Members
The system SHALL list all Members belonging to a given Team, ordered by
DisplayName.

#### Scenario: Team exists
- **WHEN** a client GETs `/api/teams/{teamId}/members` for an existing Team
- **THEN** the system responds `200 OK` with every Member of that Team,
  ordered alphabetically by DisplayName (an empty array if the Team has no
  Members)

#### Scenario: Team does not exist
- **WHEN** a client GETs `/api/teams/{teamId}/members` for a `teamId` that
  does not match any Team
- **THEN** the system responds `404 Not Found` as `application/problem+json`

### Requirement: Get Member by id
The system SHALL return a single Member by id, or a not-found error if it
does not exist.

#### Scenario: Member exists
- **WHEN** a client GETs `/api/members/{id}` for an existing Member id
- **THEN** the system responds `200 OK` with that Member's `Id`, `TeamId`,
  `DisplayName`, `Email`, `CreatedOn`, and `ModifiedOn`

#### Scenario: Member does not exist
- **WHEN** a client GETs `/api/members/{id}` for an id that does not match
  any Member
- **THEN** the system responds `404 Not Found` as `application/problem+json`
