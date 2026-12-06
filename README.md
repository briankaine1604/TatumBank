# TatumBankSolution


## Database Setup

### 1. Start SQL Server

- **Docker users:** From the project root inside visual studio (where `docker-compose.yml` is located), run `docker compose up -d`.
- **Non-Docker user:** Start your local SQL Server instance use the same username and password to avoid connection issues.

### 2. Connect to the database

Connect to `localhost,1433` using:

- **Username:** `sa`
- **Password:** `TatumDev!2026`

### 3. Create the database

1. Open `TatumBank.Infrastructure/Database/Scripts/000_CreateSchema.sql` in Visual Studio.
2. Connect to your SQL Server instance.
3. Execute the script.
4. Refresh your databases. You should see `TatumBank`.

### 4. Configure the API

Add the connection string to `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "Default": "Server=localhost,1433;Database=TatumBank;User Id=sa;Password=TatumDev!2026;TrustServerCertificate=True"
  }
}
```

### 5. Run the API

You should now be able to run the API from Visual Studio.

### Database Changes

Whenever we make database changes:

1. Create a new numbered SQL script for the change.
2. Keep the individual scripts in the `Scripts` folder.
3. Update `000_CreateSchema.sql` to include the change for fresh database setups.
4. Commit and push the scripts so everyone can pull the changes.

**Important:** Run `000_CreateSchema.sql` only when setting up a fresh database. If your database already exists, run only the new SQL scripts you haven't applied yet.



## How a request flows (reference: Register)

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

## What lives where

| Layer | Project / folder | Job |
|---|---|---|
| Controller | `API/Controllers` | Takes a RequestDto, calls the service, maps Outcome to HTTP status |
| Service | `BLL/<Feature>/Services` | Business rules, hashing, decides the Outcome |
| Interfaces | `BLL/<Feature>/Interface` | Service and repository contracts (public) |
| DTOs / Outcomes / Results | `BLL/<Feature>/DTOs`, `Models` | Safe shapes in and out, plus what happened |
| Repository | `Infrastructure/Repositories` | SQL only, no decisions |
| Unit of Work | `Infrastructure/Database` | One connection + transaction per request |
| Entities / Enums | `Domain` | Mirror the DB tables |

## Adding your own endpoint (follow the Register slice)

1. **Request and Response DTOs** in `BLL/<Feature>/DTOs` (validation attributes on the request).
2. **Outcome enum + Result class** in `BLL/<Feature>/Models`. Add an outcome only for expected failures the controller must handle differently.
3. **Repository interface** in BLL, implementation in Infrastructure. Use `IDbSession` and pass `_session.Transaction` to every Dapper call.
4. **Service interface + implementation** in BLL. If several writes must succeed together: `Begin()`, writes, `Commit()`, and `Rollback()` + `throw;` in a `catch`.
5. **Controller action** that calls the service and `switch`es on the Outcome.
6. **Register in `Program.cs`**: services and repositories scoped.

## Rules

- Entities never leave the service layer. Controllers only see DTOs.
- Repositories use database verbs (get, add, update, exists) and contain no logic.
- Expected failures are Outcomes. Unexpected failures throw and become a 500.
- Never take `AccountId` or `CustomerId` from the client. Read it from the JWT.
- Money-moving requests carry a client-generated `ClientReference` for idempotency.


Then open `/swagger` and try `POST /api/auth/register`.