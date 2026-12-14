# 2. Bill provider switching

Date: 2026-12-09 (updated 2026-12-14: one provider per bill type)

Status: Accepted

## Context
Bill payments (airtime and data) go through one of two providers,
VTpass or CoralPay. The project brief requires that an admin can switch
between them while the app is running, that payments follow the
switch automatically, and that HybridCache is used for caching.

Later we also wanted the option to use a different provider for each
bill type (for example VTpass for airtime and CoralPay for data), while
still being able to use one provider for both.

We needed to decide:
- where the admin's choice is stored,
- how payments find out which provider is active without a database
  read on every payment,
- how a switch is saved safely, and
- how we keep a record of who switched and when.

## Decision

### 1. One active provider per bill type, stored in the database
- `ProviderSettings` has one row per bill type (`BillType` is the
  primary key): one row for Airtime and one for Data. It is the single
  source of truth.
- The setup script creates both rows with VTpass, so the table is never
  empty.
- To use one provider for everything, both rows point to the same
  provider. To split them, the admin sets each row separately.
- The table only holds the current provider. Who changed it and when is
  recorded in `ProviderSwitchLog` (section 7), so it is not repeated
  here.

Options considered:
- `appsettings.json`: rejected. Changing it needs a file edit on the
  server and a restart, and an admin cannot do that through the API.
- Two columns on one row (`AirtimeProvider`, `DataProvider`): rejected.
  One row per bill type lets the same update and concurrency check work
  for any bill type, and a new bill type is a new row, not a new column.

### 2. The active provider is read through HybridCache
- `ProviderSettingsService.GetActiveProviderAsync(billType)` reads the
  provider through HybridCache, with one cache key per bill type
  (`ActiveProvider:Airtime`, `ActiveProvider:Data`). On a cache miss it
  loads the row from the database.
- `BillProviderFactory.GetActiveProviderAsync(billType)` asks the
  service which provider is active, then returns that adapter (see
  ADR 0003).
- After a switch, only that bill type's cache key is removed, so the
  next payment of that type uses the new provider straight away and the
  other bill type is not affected. HybridCache's default expiry (about
  5 minutes) is kept as a safety net.
- The service that changes the setting is also the one that reads and
  caches it, so the cache key and its removal live in one place.

Option considered: database only, no cache. Rejected: a database read
on every payment is wasteful for a value that rarely changes.

### 3. A switch is saved in one transaction
The settings update and the history entry (`ProviderSwitchLog`) are
saved together through `IUnitOfWork`: both are saved or neither is.
The cache is cleared only after the transaction commits.

### 4. Two admins switching the same bill type at the same moment
- The update only applies if the bill type's provider is still the one
  the service read a moment earlier:
  `WHERE BillType = @BillType AND ActiveProvider = @CurrentProvider`.
  `UpdateActiveProviderAsync` returns `false` if nothing changed.
- If another admin got there first, the service re-reads the setting:
  - if it is now what the late admin asked for, the answer is
    `AlreadyActive`;
  - otherwise (only possible with three or more providers) the answer
    is `ChangedByAnotherAdmin`.
  Both return the current setting so the admin can see what is active.
- Only the admin whose switch actually happened is written to the
  history.
- Switches of different bill types never block each other; they update
  different rows.

### 5. Switch outcomes
`SwitchProviderOutcome`:

| Outcome | Meaning | HTTP |
|---|---|---|
| `Success` | Switched | 200 |
| `InvalidProvider` | Not VTpass or CoralPay | 400 |
| `InvalidBillType` | Not Airtime or Data | 400 |
| `AlreadyActive` | Already the active provider for that bill type (including when another admin just switched to it) | 409 |
| `ChangedByAnotherAdmin` | Another admin switched it to a different provider first | 409 |
| `SettingsMissing` | The settings row does not exist (setup script not run) | 500 |

`SwitchProviderResult.Response` carries the current setting (bill type
and active provider) on `Success`, `AlreadyActive` and
`ChangedByAnotherAdmin`.

### 6. Endpoints (admins only)
- `GET /api/admin/bill-provider?billType=1`: the active provider for
  one bill type (1 = Airtime, 2 = Data). A missing or invalid bill
  type returns 400.
- `PUT /api/admin/bill-provider` with `{ "billType": 1, "provider": 2 }`:
  switch one bill type.

### 7. The switch history is kept as an audit trail
Every switch writes a `ProviderSwitchLog` row (admin, bill type, from,
to, when). A switch must change the provider (`FromProvider <>
ToProvider`). No endpoint shows the history yet; it is read in the
database.

## Consequences
- A switch takes effect on the next payment of that bill type, with no
  restart and no code change.
- Airtime and data can use different providers, or the same one.
- Payments read the provider from the cache, not the database.
- A data purchase uses the data provider for both the plan list and the
  purchase, so a plan code always matches the provider that sells it.
  A customer holding a plan code from before a data provider switch
  gets an error and must reload the plans.
- The setup script must run; without the settings rows every switch
  returns `SettingsMissing` and purchases fail.
- If more than one copy of the API runs, HybridCache needs a shared
  second-level cache (e.g. Redis), otherwise other copies keep the old
  provider until their cached value expires.
- Each payment stores which provider handled it, so a switch never
  sends a pending payment's status check to the wrong provider.
- Scripts 007 and 008 were changed in place for the per-bill-type
  change (they drop and recreate their tables) instead of adding a new
  numbered script. Databases set up before that change must re-run
  them; the old switch history is lost. Future changes should use a
  new numbered script.

## Where this lives in the code
- `Infrastructure/Database/Scripts/007_CreateProviderSwitchLog.sql`
- `Infrastructure/Database/Scripts/008_CreateProviderSetting.sql` (table + one VTpass row per bill type)
- `Domain/Entities/ProviderSettings.cs`, `ProviderSwitchLog.cs`
- `BLL/BillPayments/ProviderSelection/` (DTOs, outcome, result, repository
  interfaces, `ProviderSettingsService`, which reads, caches and switches
  the active provider)
- `BLL/BillPayments/Providers/BillProviderFactory.cs`
- `Infrastructure/Repositories/ProviderSettingsRepository.cs`,
  `ProviderSwitchLogRepository.cs`
- `Api/Controllers/AdminProvidersController.cs` 