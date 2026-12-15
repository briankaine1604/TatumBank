# Tatum Bank API

A banking Web API that onboards new customers and lets them transact:
intrabank transfers and bill payments (airtime and data). Bill payments
go through two providers, VTpass and CoralPay, and an admin can choose
which provider handles airtime and which handles data while the app is
running.

Interbank transfers are out of scope for now.

## Contents

- [Tech stack](#tech-stack)
- [Features](#features)
- [Architecture](#architecture)
- [Solution structure](#solution-structure)
- [Getting started](#getting-started)
- [Database](#database)
- [Adding a new endpoint](#adding-a-new-endpoint)
- [Rules](#rules)
- [Git workflow](#git-workflow)
- [Architecture decision records](#architecture-decision-records)

## Tech stack

| Area | Choice |
|---|---|
| Framework | .NET 10, ASP.NET Core Web API |
| Database | SQL Server 2022 (Docker) |
| Data access | Dapper |
| Password hashing | BCrypt |
| Caching | HybridCache |
| API docs and testing | Swagger (Swashbuckle) |

## Features

- [x] Customer registration
- [x] Customer and admin login (JWT)
- [x] Accounts: create on registration, deposit, withdraw, view balance
- [x] Transaction history for customers
- [x] Intrabank transfers
- [x] Bill payments: airtime and data through VTpass or CoralPay, with a data plans list
- [x] Admin: switch the active bill provider, separately for airtime and data
- [x] Re-check of pending and unknown bill payments every 5 minutes
- [x] Admin: list and view accounts; freeze, unfreeze and close accounts

## Architecture

### How the four projects talk

![Project architecture](docs/architectural-diagrams/project-architecture.png)

### Database tables

![Database tables](docs/architectural-diagrams/database-tables.png)

### How a request flows (example: Register)

```mermaid
flowchart TD
    C[Client] -->|RequestDto JSON| CT[Controller]
    CT -->|RequestDto| S[Service]
    S -->|"Begin()"| U[IUnitOfWork]
    S -->|Entities| R[Repository - Dapper]
    R -->|"Connection + Transaction"| DB[(SQL Server)]
    S -->|"Commit() / Rollback()"| U
    S -->|"Result (Outcome + ResponseDto)"| CT
    CT -->|"switch on Outcome -> HTTP status"| C
```

### Bill provider integration

Bill payments use three design patterns:

- **Strategy:** `IBillProvider` is the one shape every provider follows.
  The payment service only talks to this interface.
- **Adapter:** VTpass and CoralPay each have a class that translates our
  request into their API format, and their reply back into our result.
- **Factory:** `BillProviderFactory` returns the provider the admin
  selected for that bill type (airtime or data). The choice is stored in
  the `ProviderSettings` table, one row per bill type, and read through
  HybridCache.

## Solution structure

| Project | Holds | References |
|---|---|---|
| `TatumBank.Domain` | Entities (one per table) and enums | nothing |
| `TatumBank.BLL` | Services, DTOs, Outcomes, Results and all interfaces | Domain |
| `TatumBank.Infrastructure` | Repositories (Dapper), database plumbing, security, providers, SQL scripts | BLL, Domain |
| `TatumBank.Api` | Controllers, `Program.cs`, service registrations, background worker, configuration | BLL, Infrastructure |

BLL never references Infrastructure. It defines interfaces, Infrastructure
implements them, and the API's startup (`Program.cs` and
`Extensions/ServiceCollectionExtensions.cs`) connects the two.

### What lives where

| Layer | Folder | Job |
|---|---|---|
| Controller | `TatumBank.Api/Controllers` | Takes a RequestDto, calls the service, maps the Outcome to an HTTP status |
| Service registrations | `TatumBank.Api/Extensions/ServiceCollectionExtensions.cs` | Registers every repository, service and provider, grouped by area |
| Background worker | `TatumBank.Api/Workers` | Re-checks pending and unknown bill payments |
| Service | `TatumBank.BLL/<Feature>/Services` | Business rules; decides the Outcome |
| Interfaces | `TatumBank.BLL/<Feature>/Interface` | Service and repository contracts |
| DTOs | `TatumBank.BLL/<Feature>/DTOs` | Shapes coming in and going out |
| Outcomes and Results | `TatumBank.BLL/<Feature>/Models` | What happened, plus the response |
| Repository | `TatumBank.Infrastructure/Repositories` | SQL only, no decisions |
| Providers | `TatumBank.Infrastructure/Providers` | One adapter per bill provider |
| Unit of Work | `TatumBank.Infrastructure/Database` | One connection and transaction per request |
| Entities and enums | `TatumBank.Domain` | Mirror the database tables |

Features in BLL: `Auth`, `Accounts`, `Customers`, `Admins`, `Transfers`,
`Transactions`, `BillPayments` (with `BillPayments/ProviderSelection`
for the admin provider switch), and `Common` for shared pieces.

## Getting started

### 1. Start SQL Server

- **With Docker:** from the solution folder (where `docker-compose.yml`
  is), run `docker compose up -d`.
- **Without Docker:** start your local SQL Server and use the same
  username and password as the team, so the connection string works
  unchanged.

### 2. Connect

Connect to `localhost,1433` with the `sa` login. Get the password
from the team.

### 3. Create the database

1. Open `TatumBank.Infrastructure/Database/Scripts/000_CreateSchema.sql`.
2. Connect to your SQL Server instance.
3. Run the script.
4. Refresh your databases. You should see `TatumBank`.

### 4. Check the connection string

`TatumBank.Api/appsettings.json` should contain:

```json
"ConnectionStrings": {
  "Default": "Server=localhost,1433;Database=TatumBank;User Id=sa;Password=<your-password>;TrustServerCertificate=True"
}
```

### 5. Run the API

Run `TatumBank.Api` from Visual Studio. Swagger opens at `/swagger`.
Try `POST /api/auth/register`.

## Database

| Script | Creates |
|---|---|
| `000_CreateSchema.sql` | The whole database in one go (fresh setups only) |
| `001_CreateCustomers.sql` | Customers |
| `002_CreateAccounts.sql` | Accounts |
| `003_CreateAdmins.sql` | Admins |
| `004_CreateTransfers.sql` | Transfers |
| `005_BillsPayments.sql` | BillPayments |
| `006_CreateTransactions.sql` | Transactions (the ledger) |
| `007_CreateProviderSwitchLog.sql` | ProviderSwitchLog (history of provider switches, per bill type) |
| `008_CreateProviderSetting.sql` | ProviderSettings, one row per bill type, both starting on VTpass |
| `009_SeedDevAdmin.sql` | The shared development admin (development only) |
| `010_CreateAccountStatusLog.sql` | AccountStatusLog (history of freeze, unfreeze and close) |
| `011_IndexBillPaymentsStatus.sql` | Index that keeps the re-check worker's query fast |
| `012_CreateLedgerAccounts.sql` | LedgerAccounts and LedgerEntries for bill-payment ledger postings |

Scripts are in `TatumBank.Infrastructure/Database/Scripts`.

### Making a database change

1. Add a new numbered script for the change. Never edit a script that is
   already merged.
2. Add the same change to `000_CreateSchema.sql`, so fresh setups get it.
3. Commit and push both.

Run `000_CreateSchema.sql` only on a fresh database. On an existing
database, run only the new scripts you haven't applied yet.

## Adding a new endpoint

Follow the Register example:

1. **Request and Response DTOs** in `BLL/<Feature>/DTOs`, with validation
   attributes on the request.
2. **Outcome enum and Result class** in `BLL/<Feature>/Models`. Add an
   outcome only for an expected failure the controller must handle
   differently.
3. **Repository interface** in BLL, implementation in Infrastructure.
   Use `IDbSession` and pass `_session.Transaction` to every Dapper call.
4. **Service interface and implementation** in BLL. When several writes
   must succeed together: `Begin()`, the writes, `Commit()`, and
   `Rollback()` plus `throw;` in a `catch`.
5. **Controller action** that calls the service and switches on the
   Outcome.
6. **Register** the service and repository as scoped, in the matching
   method of `TatumBank.Api/Extensions/ServiceCollectionExtensions.cs`
   (`AddRepositories` or `AddApplicationServices`), not in `Program.cs`.

## Rules

- Entities never leave the service layer. Controllers only see DTOs.
- Repositories use database verbs (get, add, update, exists) and contain
  no logic.
- Expected failures are Outcomes. Unexpected failures throw and become a 500.
- Never take `AccountId`, `CustomerId` or `AdminId` from the client. Read it
  from the login token.
- Every money-moving request carries a client-generated `ClientReference`,
  so a retried request is never processed twice.
- Money is always `decimal`; times are stored in UTC.
- Enum numbers are fixed. New values go at the end with the next number.
- Shared files (entities, enums, merged SQL scripts, shared interfaces)
  change only after the team agrees.

## Git workflow

1. Pull the latest `master`.
2. Create a branch: `feature/<name>` or `fix/<name>`.
3. Commit small and often.
4. Push and open a pull request into `master`.
5. Merge after review and a passing build. Never push directly to `master`.

## Architecture decision records

| File | What it records |
|---|---|
| [0001-layered-architecture.md](docs/adr/0001-layered-architecture.md) | The layers, DTOs vs entities, and using Outcomes and Results instead of exceptions for expected failures |
| [0002-bill-provider-switching.md](docs/adr/0002-bill-provider-switching.md) | Where the active provider for each bill type is stored and cached, how a switch is saved safely, and the switch history |
| [0003-provider-integration-patterns.md](docs/adr/0003-provider-integration-patterns.md) | Factory, Strategy and Adapter for VTpass and CoralPay, and keyed provider registration |
| [0004-money-safety-and-duplicates.md](docs/adr/0004-money-safety-and-duplicates.md) | One database transaction per money movement, the ledger, and duplicate prevention |
| [0005-bill-payment-failures-and-refunds.md](docs/adr/0005-bill-payment-failures-and-refunds.md) | Bill payment statuses, timeouts, refunds and the re-check worker |
| [0006-login-and-admin-accounts.md](docs/adr/0006-login-and-admin-accounts.md) | Login, roles, password hashing, how admins are created, account statuses and the admin account endpoints |