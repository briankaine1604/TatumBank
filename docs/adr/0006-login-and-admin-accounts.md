# 6. Login, roles and admin account management

Date: 2026-12-09

Status: Accepted

## Context
Customers and bank staff (admins) both use the API, but only admins may
switch the bill provider, re-check payments, or freeze, unfreeze and
close accounts. We needed to decide how each kind of user logs in, how
the API tells them apart, how admins are created, and how account
status changes are controlled and recorded.

## Decision

### 1. Passwords are hashed with BCrypt
Passwords are stored only as BCrypt hashes. BCrypt is one-way and
deliberately slow, so a stolen hash is very hard to turn back into the
password. A weak password can still be guessed, so password strength
rules on registration matter.

### 2. Customers are locked out after repeated failures
After 5 wrong passwords a customer is locked for 15 minutes. Old failed
attempts stop counting after 15 minutes, and a successful login clears
the count.

### 3. One kind of token (JWT) for everyone, with a role claim
Customers and admins both receive a signed JWT when they log in
(`POST /api/auth/login` and `POST /api/AdminAuth/login`). Each token
carries:

- `Sub`: the customer's or admin's Id
- `Email`
- `ClaimTypes.Role`: `Customer` or `Admin`

The API never takes a customer, account or admin Id from the request
body; it reads `Sub` from the token (for admins through the
`User.GetAdminId()` extension method).

Admin endpoints are protected with `[Authorize(Roles = "Admin")]`:

| Caller | Result |
|---|---|
| No token, or an invalid or expired token | 401 Unauthorized |
| Valid customer token | 403 Forbidden |
| Valid admin token | Allowed |

Option considered: a shared admin API key in its own header. Rejected
because a shared key cannot say which admin did something (the audit
logs need the admin's Id), it never expires, and it would be a second
login system to maintain.

### 4. Admins are created by script, not by an endpoint
There is no "create admin" endpoint, so nobody can make themselves an
admin through the API. For development, `009_SeedDevAdmin.sql` creates
one shared test admin (`admin@tatumbank.dev`) with a BCrypt hash. The
password is shared privately within the team, never in the repository.
In a real deployment each staff member would get their own admin
account.

### 5. Account statuses and what they allow
`AccountStatus` was agreed with the database design, so every service
enforces the same rules:

| | Active | Frozen | Closed |
|---|---|---|---|
| Log in, view balance | Yes | Yes | Yes |
| Receive transfers and deposits | Yes | Yes | No |
| Send transfers, withdraw, buy airtime or data | Yes | No | No |

Frozen works like a bank "Post No Debit": nothing can leave the account,
but money can still arrive, so an innocent sender's transfer does not
fail.

### 6. Admin account endpoints
Base route `api/admin/accounts`, admins only:

| Endpoint | What it does |
|---|---|
| `GET ?page=1` | List accounts with the owner's name and email, 10 per page, newest first, with total count and total pages |
| `GET /{accountNumber}` | One account |
| `PUT /{accountNumber}/freeze` | Active -> Frozen |
| `PUT /{accountNumber}/unfreeze` | Frozen -> Active |
| `PUT /{accountNumber}/close` | Active or Frozen -> Closed, only when the balance is 0 |

Rules:
- A change only applies if the account is still in the expected status
  (`WHERE Status = @ExpectedStatus`), so two admins acting at the same
  moment cannot both succeed. The late one gets 409 with the current
  account.
- Close checks `Balance = 0` in the same UPDATE, so money arriving at
  the last moment is never trapped in a closed account.
- Closed is final; there is no reopen.
- Wrong status or non-zero balance -> 409 Conflict with a message and
  the account. Unknown account -> 404.

### 7. Every status change is logged
Each freeze, unfreeze or close writes an `AccountStatusLog` row (account,
admin, from status, to status, time) in the same transaction as the
change, so a change is never saved without its record. Provider switches
are logged the same way in `ProviderSwitchLog` (ADR 0002).

## Consequences
- One login system and one token format for everyone; adding a role
  means adding a claim, not a new system.
- Every admin action can be traced to a specific admin.
- In Swagger, one page can hold one token at a time. To act as an admin
  and a customer together, use two browser tabs.
- Admin tokens last 30 minutes (set in code); customer tokens use the
  configured expiry.
- Admin logins have no lockout yet, and the `Admins.DisabledAt` column
  is not checked at login. Both would be needed before going live.
- There is no endpoint to view the status history yet; it is read in
  the database.

## Where this lives in the code
- `Infrastructure/Security/` (`PasswordHasher`, `TokenService`)
- `BLL/Auth/Services/AuthService.cs`, `BLL/Admins/Services/AdminAuthService.cs`
- `Api/Extensions/ClaimsPrincipalExtensions.cs`
- `BLL/Admins/` (account DTOs, outcome, result, interfaces,
  `AdminAccountService`)
- `Infrastructure/Repositories/AdminAccountRepository.cs`,
  `AccountStatusLogRepository.cs`
- `Api/Controllers/AdminAccountsController.cs`
- `Infrastructure/Database/Scripts/009_SeedDevAdmin.sql`,
  `010_CreateAccountStatusLog.sql`
