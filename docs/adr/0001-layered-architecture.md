# 1. Layered architecture with DTOs, Outcomes and Results

Date: 2026-12-03

## Context
TatumBank is an ASP.NET Core backend using Dapper over SQL Server.
We needed a consistent way to move data between the API, business
logic and database, and to report expected failures (wrong password,
email taken, insufficient funds) without leaking database shapes to
clients or relying on exceptions for normal flow.

## Decision
We use four layers with one-way dependencies:

    Controller -> Service -> Repository -> SQL Server

- **Controllers** accept Request DTOs, call a service, and map the
  service's Outcome to an HTTP status. No business logic.
- **Services** hold business rules (validation beyond DTO attributes,
  hashing, tokens, balance checks). They return a Result: an Outcome
  enum plus an optional Response DTO.
- **Repositories** do database access only (Dapper), speak in Entities,
  and make no decisions.
- **Entities** mirror tables and never leave the service layer.

Data crossing the API boundary is always a DTO. Request and response
DTOs are separate types: requests carry input (e.g. `Password`),
responses carry only what the client needs.

Expected failures are Outcomes. Unexpected failures (DB down, bugs)
throw and are not caught by services; ASP.NET Core turns them into
an HTTP 500. In Development the response shows the error details;
in production it is a plain 500 with no details.

Domain enums (e.g. `BillPaymentStatus`) describe stored state and
match SQL CHECK constraints. Outcome enums describe the result of one
service call and are never stored.

## Consequences
- Every expected failure is visible in a service's return type, and
  controllers must handle each one.
- Clients never see internal fields (hashes, provider references).
- More types to maintain: a Request DTO, Response DTO, Outcome and
  Result per use case.
- Mixing styles is not allowed: expected failures are never thrown.
- Entities use public setters (plain POCOs) because Dapper maps onto
  them directly; invariants are enforced in DTOs and services.