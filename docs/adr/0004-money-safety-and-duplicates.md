# 4. Money safety (ACID) and duplicate prevention

Date: 2026-12-09

Status: Accepted

## Context
The brief requires ACID database operations and that duplicate
transactions are prevented. Money moves in four places: deposits and
withdrawals, intrabank transfers, bill payments, and bill payment
refunds.

Two things must never happen:
- money leaves one place without arriving at the other, or a balance
  changes without a matching statement line;
- the same request is processed twice, for example when a customer
  taps "Send" twice or a phone retries after a timeout.

## Decision

### 1. One database transaction per money movement (Unit of Work)
`UnitOfWork` opens one SQL connection per web request and exposes it two
ways:
- `IUnitOfWork` (`Begin`, `Commit`, `Rollback`) for services;
- `IDbSession` (`Connection`, `Transaction`) for repositories.

Every repository passes `_session.Transaction` to every Dapper call, so
all the steps of one money movement run inside the same transaction.
Services follow one pattern:

    Begin -> do every step -> Commit
    any failure -> Rollback, then rethrow

If any step fails, none of the steps are saved.

Examples:
- **Transfer:** debit the sender, save the transfer, credit the
  receiver, write two statement lines. All five or none.
- **Bill payment:** save the payment as Pending and debit the customer
  in one transaction, then (after the provider answers) update the
  payment and refund if it failed in a second transaction.
- **Admin freeze or close:** change the account status and write the
  `AccountStatusLog` row together.

### 2. Balances change in one guarded UPDATE
A balance is never read, changed in C# and written back. Each change is
one SQL statement that checks the rule and returns the new balance:

    UPDATE Accounts SET Balance = Balance - @Amount
    OUTPUT INSERTED.Balance
    WHERE Id = @Id AND Status = Active AND Balance >= @Amount

- If the account is not Active or the money is not there, no row
  changes and the service reports `InsufficientFunds` or
  `AccountNotActive`.
- Two withdrawals at the same moment cannot both pass the check;
  SQL Server runs the two updates one after the other.
- Credits use `WHERE Status <> Closed`, so a frozen account can still
  receive money but a closed one cannot.
- `CHECK (Balance >= 0)` on the table is a last line of defence.

### 3. Every balance change writes a statement line
Each debit or credit inserts a `Transactions` row with the amount, the
category (deposit, withdrawal, transfer, bill payment, refund) and
`BalanceAfter`, the balance straight after that change. A customer's
statement can be rebuilt from these rows alone, and `BalanceAfter` makes
it easy to spot a gap.

Bill payments and refunds go through the shared `Ledger` class, which
does the guarded update and the statement line together and refuses to
run outside a transaction. Transfers, deposits and withdrawals do the
same two steps in their own repositories.

### 4. Duplicate prevention
| Request | What makes it unique | Enforced by |
|---|---|---|
| Transfer | `ClientReference` per sender account | Service check + unique index `UX_Transfers_Sender_ClientReference` |
| Bill payment | `ClientReference` per account | Service check + unique index `UX_BillPayments_Account_ClientReference` |
| Bill payment at the provider | Our `RequestId`, sent as the provider's reference | `RequestId` UNIQUE column; providers also reject a reused reference |
| Statement line | `Reference` | `Transactions.Reference` UNIQUE; the `Ledger` also checks it before writing |

- The client creates `ClientReference` (for example a new GUID per tap
  of "Send"). A retry with the same reference gets `409 Duplicate
  reference` instead of a second payment.
- The service check gives a friendly answer in the normal case. The
  unique index is the guarantee when two identical requests arrive at
  the same instant.
- A refund uses the payment's own reference with `-R` on the end, so a
  payment can never be refunded twice: the second refund would hit the
  unique `Reference`.

### 5. Amounts
Money is always `decimal` in C# and `DECIMAL(18, 2)` in SQL. Amounts
must be greater than zero and have at most two decimal places; both the
DTOs and the services check this.

## Consequences
- A crash or error mid-way never leaves half a transfer or a balance
  without a statement line.
- Customers can safely retry; a retry with the same reference is
  refused, not repeated.
- If two identical requests arrive at exactly the same instant, the
  second one is stopped by the unique index, which surfaces as a 500
  instead of a 409. No money moves, but the reply is less friendly.
  Catching that specific SQL error and returning `DuplicateReference`
  would fix it.
- Bill payments use two short transactions instead of one long one, so
  no database transaction stays open while we wait for a provider.
  Between the two, the money is held with the payment marked Pending
  (see ADR 0005).
- Transfers do not yet use the shared `Ledger`, so the same balance
  rules exist in two places and must be kept in step.

## Where this lives in the code
- `Infrastructure/Database/UnitOfWork.cs`, `IDbSession.cs`
- `Infrastructure/Database/Ledger.cs`
- `BLL/Transfers/Service/TransferService.cs`
- `BLL/Transactions/Service/TransactionService.cs`
- `BLL/BillPayments/Services/PurchaseBillService.cs`
- `Infrastructure/Database/Scripts/000_CreateSchema.sql` (CHECK
  constraints and unique indexes)
