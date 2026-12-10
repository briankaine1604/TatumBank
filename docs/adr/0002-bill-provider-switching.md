# 2. Bill provider switching

Date: 2026-12-09

Status: Accepted

## Context
Bill payments (airtime and data) go through one of two providers,
VTpass or CoralPay. The project brief requires that an admin can switch
between them while the app is running, that payments follow the
switch automatically, and that HybridCache is used for caching.

We needed to decide:
- where the admin's choice is stored,
- how payments find out which provider is active without a database
  read on every payment,
- how a switch is saved safely, and
- how we keep a record of who switched and when.

## Decision

### 1. The active provider is stored in the database and cached
- The choice lives in a one-row `ProviderSettings` table (`Id` is
  always 1). It is the single source of truth.
- The row is created by the setup script with VTpass as the starting
  provider, so the table is never empty.
- `BillProviderFactory` reads the active provider through HybridCache.
  On a cache miss it loads the row from the database.
- After every switch the cached value is removed
  (`BillProviderFactory.ActiveProviderKey`), so the next payment
  reloads the new provider straight away. HybridCache's default expiry
  (about 5 minutes) is kept as a safety net in case a removal is ever
  missed.

Options considered:
- `appsettings.json`: rejected. Changing it needs a file edit on the
  server and a restart, and an admin cannot do that through the API.
- Database only, no cache: rejected. A database read on every payment
  is wasteful for a value that rarely changes.

### 2. A switch is saved in one transaction
The settings update and the history entry (`ProviderSwitchLog`) are
saved together through `IUnitOfWork`: both are saved or neither is.
The cache is cleared only after the transaction commits.

### 3. Two admins switching at the same moment
More than one admin can be logged in at once (separate admin accounts,
or one account used on two devices), and the history must say
correctly who made each switch.
- The update only applies if the provider is still the one the
  service read a moment earlier
  (`UpdateActiveProviderAsync(newProvider, expectedCurrentProvider, adminId)`
  returns `false` if nothing was changed).
- If another admin got there first, the service re-reads the setting
  and answers `AlreadyActive` with the current setting. With only two
  providers, the setting is then already what the late admin asked
  for, so no extra outcome is needed.
- Only the admin whose switch actually happened is written to the
  history.

### 4. Switch outcomes
`SwitchProviderOutcome`:

| Outcome | Meaning | HTTP |
|---|---|---|
| `Success` | Switched | 200 |
| `InvalidProvider` | Not VTpass or CoralPay | 400 |
| `AlreadyActive` | Already the active provider (including when another admin just switched to it) | 409 |
| `SettingsMissing` | The settings row does not exist (setup script not run) | 500 |

`SwitchProviderResult.Response` carries the current setting on
`Success` and `AlreadyActive`, and is empty otherwise.

### 5. The switch history is kept as an audit trail
Every switch writes a `ProviderSwitchLog` row (admin, from, to, when),
even though no endpoint shows the history yet. For now it is read
directly in the database. A "view history" endpoint can be added
later if admins need it in the app.

## Consequences
- A switch takes effect on the next payment, with no restart and no
  code change.
- Payments read the provider from the cache, not the database.
- The setup script must run; without the settings row every switch
  returns `SettingsMissing`.
- If more than one copy of the API runs, HybridCache needs a shared
  second-level cache (e.g. Redis), otherwise other copies keep the old
  provider until their cached value expires.
- The history is accurate per admin, at the cost of one extra
  parameter on the update method.
- Adding a third provider would need a new enum value, a new SQL
  CHECK script, and a new outcome for "changed to a different
  provider by another admin".
- Each payment also stores which provider handled it (decided in the
  provider integration ADR), so switching never sends a pending
  payment's status check to the wrong provider.

## Where this lives in the code
- `Infrastructure/Database/Scripts/007_CreateProviderSwitchLog.sql`
- `Infrastructure/Database/Scripts/008_CreateProviderSetting.sql` (table + VTpass seed row)
- `Domain/Entities/ProviderSettings.cs`, `ProviderSwitchLog.cs`
- `BLL/BillPayments/ProviderSelection/` (DTOs, outcome, result, repository
  interfaces, `ProviderSettingsService`)
- `BLL/BillPayments/Providers/BillProviderFactory.cs` (reads the active
  provider through HybridCache)
- `Infrastructure/Repositories/ProviderSettingsRepository.cs`,
  `ProviderSwitchLogRepository.cs`
- `Api/Controllers/AdminProvidersController.cs`
  (`GET` and `PUT /api/admin/bill-provider`, admins only; see ADR 0006)
