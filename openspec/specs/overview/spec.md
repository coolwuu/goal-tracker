# Overview Specification

## Purpose
The manager overview is a read-only, cross-team view of daily goals: every
Team, each Team's Members, and each Member's Goals for a chosen date. It
backs the frontend's home page and reports detail only — no aggregate stats.

## Requirements

### Requirement: Get overview for a date
The system SHALL return every Team with all of its Members, and each
Member's Goals for a given date, defaulting to today (UTC) when no date is
given.

#### Scenario: Explicit date
- **WHEN** a client GETs `/api/overview?date=<date>`
- **THEN** the system responds `200 OK` with every Team (ordered by Name),
  each Team's Members (ordered by DisplayName), and each Member's Goals
  whose GoalDate equals `<date>` (ordered by Title), returning `TeamId`,
  `TeamName`, `MemberId`, `DisplayName`, and for each Goal its `GoalId`,
  `Title`, and `Status`

#### Scenario: No date given defaults to today
- **WHEN** a client GETs `/api/overview` with no `date` query parameter
- **THEN** the system uses the current UTC date as the overview date and
  responds `200 OK` as in the explicit-date scenario

#### Scenario: Member with no goal that day still appears
- **WHEN** a Member has no Goal whose GoalDate equals the overview date
- **THEN** that Member still appears in the overview, with an empty Goals
  list

#### Scenario: Team with no members still appears
- **WHEN** a Team has no Members
- **THEN** that Team still appears in the overview, with an empty Members
  list
