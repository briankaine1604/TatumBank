<!--  Payment statuses, timeouts, refunds, the re-check worker -->
# 5. Bill payment failures, refunds and the re-check worker

Date: 2026-12-09

Status: Accepted

## Context
A bill payment involves an outside provider, so its result is not
always known straight away:

- the provider may say "still processing";
- the provider may time out, or the connection may drop, after it has
  already delivered the airtime;
- the provider may be unreachable altogether.

We take the customer's money before calling the provider. We needed
rules for when to keep the money, when to refund it, and how payments
with no clear answer get settled later, without ever paying for
airtime twice or refunding airtime that was delivered.

## Decision

### 1. Four payment statuses
`BillPaymentStatus` (stored on every `BillPayments` row):

| Status | Meaning | Money |
|---|---|---|
| `Pending` (1) | The provider accepted it but has not finished | Held |
| `Unknown` (2) | We could not find out what happened | Held |
| `Success` (3) | Delivered | Spent |
| `Failed` (4) | Definitely not delivered | Refunded |

Only `Success` and `Failed` are final.

### 2. The purchase flow
1. Check the account is Active, block a duplicate `ClientReference`,
   and for data take the price from the provider's plan list (never the
   amount the customer sent).
2. **Transaction 1:** save the payment as `Pending` and debit the
   customer. Commit.
3. Call the active provider (no database transaction is open while we
   wait).
4. **Transaction 2:** save the provider's answer. If it is `Failed`,
   refund the customer in the same transaction. Commit.

The customer gets 200 for Success, 202 for Pending or Unknown and 422
for Failed.

### 3. A timeout is Unknown, never Failed
If the provider times out, the connection drops, the reply cannot be
read or the HTTP status is not 200, the adapter returns `Unknown`.

Example: we send ₦1,000 of airtime and the connection drops before the
reply arrives. The provider may already have delivered it. Marking the
payment `Failed` and refunding would give the customer the airtime and
their money back.

### 4. Unknown is re-checked, never retried or refunded blindly
| Action | Done? | Why |
|---|---|---|
| Send the purchase again | Never | The first attempt may have worked; a second could deliver twice |
| Refund straight away | Never | If it was delivered, the bank loses the money |
| Ask the provider what happened | Yes, until there is a final answer | Asking changes nothing |

### 5. The re-check worker
`BillPaymentRecheckWorker` is a background service that runs inside the
API:

- Every 5 minutes it calls `CheckOpenPaymentsAsync`, which picks up to
  20 payments that are `Pending` or `Unknown` and older than 2 minutes.
- Each one is checked with the provider that handled it
  (`factory.GetProvider(payment.Provider)`), not the active one, so an
  admin switch never sends a check to the wrong provider.
- Provider says delivered -> `Success`. Provider says failed or "never
  received" (for example CoralPay code `25`) -> `Failed` and refunded in
  the same transaction. Still unclear -> left as it is for the next
  round.
- Each round uses a fresh dependency injection scope, so it gets its own
  database connection and Unit of Work.
- A failed round is logged and does not stop the worker.

The 2-minute wait gives providers time to finish, and makes "never
received" a safe reason to refund: a request still in flight is never
mistaken for one that did not arrive.

An admin can also re-check one payment on demand:
`POST /api/admin/bill-payments/{requestId}/check-status`.

### 6. Polling instead of webhooks
We ask the providers (polling) instead of waiting for them to call us
(webhooks).

- Polling works from anywhere that can reach the provider; webhooks
  need the API deployed at a public address.
- The internal CoralPay API does not offer webhooks.
- A webhook can be lost (our API restarting, a network error, the
  provider giving up after a few tries). Systems that use webhooks still
  keep a polling job as a safety net.
- The cost is one small query every 5 minutes. The index
  `IX_BillPayments_Status_CreatedAt` keeps it fast as the table grows.

## Consequences
- No payment is ever paid for twice or refunded while possibly
  delivered.
- The customer may wait up to about 7 minutes (2-minute wait plus one
  5-minute round) to see a Pending or Unknown payment settled.
- If a provider stays unreachable, its Unknown payments stay Unknown and
  the money stays held, with no time limit. A real bank would send
  these to manual review after some hours (an admin list of stuck
  payments and a "mark as delivered / refund" action, both logged).
  This is not built.
- If more than one copy of the API runs, each runs its own worker. A
  double refund is still impossible (the refund reference is unique),
  but the same payment may be checked twice.

## Where this lives in the code
- `Domain/Enums/enums.cs` (`BillPaymentStatus`)
- `BLL/BillPayments/Services/PurchaseBillService.cs` (`BuyAsync`,
  `CheckStatusAsync`, `CheckOpenPaymentsAsync`)
- `Infrastructure/Repositories/BillPaymentRepository.cs` (`GetOpenAsync`)
- `Api/Workers/BillPaymentRecheckWorker.cs`
- `Api/Controllers/AdminBillPaymentsController.cs`
- `Infrastructure/Database/Scripts/011_IndexBillPaymentsStatus.sql`
