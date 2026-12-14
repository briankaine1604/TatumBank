# 3. Provider integration: Factory, Strategy and Adapter

Date: 2026-12-08

Status: Accepted

## Context
Bill payments (airtime and data) go through one of two outside
providers: VTpass and CoralPay. The two speak very different
"languages":

| | VTpass | CoralPay |
|---|---|---|
| Login | API key, secret key and public key headers | None (reached through the company's internal CoralPay API) |
| Success | Code `000` with status `delivered` | Code `00` with vendStatus `CONFIRMED` |
| Airtime ID | `serviceID = "mtn"` | `packageSlug = "MTN_VTU"` |
| Status check | `POST requery` | `GET transactions/paymentlookup` |

The brief requires the Factory, Strategy and Adapter patterns, an admin
switch between providers, and input from every team member on this part
of the code.

Baxi was the original second provider. It was replaced by CoralPay,
which the company exposes through an internal API that needs no API key.
The enum value `BillProvider.Baxi = 2` was renamed to
`BillProvider.CoralPay = 2`; the number stayed the same so the database
CHECK constraints and any saved rows remain valid.

## Decision

### 1. Strategy: one contract for every provider
`IBillProvider` (in the BLL) is the single shape every provider must have:

- `Provider`: which provider this is (`VTpass` or `CoralPay`)
- `BuyAsync(ProviderPaymentRequest)`: buy airtime or data
- `CheckStatusAsync(requestId)`: ask what happened to an earlier purchase
- `ListDataPlansAsync(network)`: the data plans and prices for a network

Every method answers in our own types (`ProviderPaymentResult`,
`ProviderOutcome`, `DataPlanDto`). The
bill payment service only ever talks to `IBillProvider`, so it does not
know or care which provider is behind it.

### 2. Adapter: one class per provider
Each provider has its own adapter that translates between our contract and the provider's API:

- `VTpassBillProvider`: builds VTpass's payloads, sends the key headers,
  and maps VTpass codes (`000` + `delivered`, `099`, `016`, ...) to
  `ProviderOutcome`.
- `CoralPayBillProvider`:
  - Holds a fixed table from our `Network` to CoralPay's slugs
    (for example `Mtn` -> biller `MTN_NIGERIA`, airtime package
    `MTN_VTU`).
  - Lists data plans by fetching the biller's packages and dropping the
    ones with no fixed amount (those are airtime).
  - Sends our `RequestId` as CoralPay's `paymentReference`, so a payment
    can always be looked up by our own reference.
  - Maps codes: `00` + `CONFIRMED` -> Success, `00` otherwise -> Pending,
    `06` and `25` -> Failed, `09` and `68` -> Pending, anything else
    (including `94` duplicate reference and `96`) -> Unknown.
  - Decides by `responseCode` and `vendStatus` only. The outer
    `"status": "success"` is ignored, because CoralPay returns it even
    for failed payments.

Provider-specific request and reply shapes stay inside the adapter's
folder (for example `CoralPay/DTOs/`); nothing outside the adapter sees
them.

### 3. Factory: one place that hands out the right adapter
`BillProviderFactory` (in the BLL) offers two methods:

- `GetActiveProviderAsync(billType)`: the provider the admin has chosen
  for airtime or for data. It asks `ProviderSettingsService`, which
  reads the setting through HybridCache (see ADR 0002). Used for new
  purchases and for listing data plans (always the data provider).
- `GetProvider(BillProvider)`: a specific provider. Used when re-checking
  a payment, so the check always goes to the provider that handled it,
  even if the admin has switched since.

Each adapter is registered as a keyed service, with its `BillProvider`
value as the key (`AddKeyedTransient<IBillProvider>(BillProvider.VTpass, ...)`).
`GetProvider` asks for that key, so only the adapter that is needed is
built. A provider with broken settings therefore cannot stop the other
provider from working.

Option considered: register every adapter as `IBillProvider` and search
the list (`IEnumerable<IBillProvider>`). This was the first version; it
was replaced because it built every adapter on every request.

### 4. Each adapter gets its own HttpClient
Each adapter is registered as a typed HttpClient
(`AddHttpClient<VTpassBillProvider>`, `AddHttpClient<CoralPayBillProvider>`),
so each has its own base address, headers and timeout from
`appsettings.json` (`Providers:VTpass`, `Providers:CoralPay`). Both use
a 30-second timeout instead of the 100-second default. The
registrations are grouped in `AddBillProviders` in
`Api/Extensions/ServiceCollectionExtensions.cs`.

### 5. Every failure to reach a provider becomes Unknown
A timeout, a lost connection, an unreadable reply or a non-200 HTTP
status means we cannot tell whether the airtime was delivered. Adapters
return `Unknown` in all of these cases and never `Failed`. ADR 0005
explains what happens to an Unknown payment.

## Consequences
- Adding a third provider means a new adapter class, one registration
  line, a new enum value and a new SQL CHECK script. The bill payment
  service does not change.
- The admin can switch providers without a restart, for airtime and
  data separately; the next purchase of that type uses the new adapter.
- Data plan codes belong to a provider (VTpass codes look like
  `mtn-10mb-100`, CoralPay codes like `MTN_1_GB_DATA_BUNDLE_MONTHLY`).
  A customer must fetch the plan list again after a switch. The data
  plans cache key includes the provider for this reason.
- The CoralPay internal API is only reachable from the bank's network.
  While CoralPay is the active provider, purchases made from outside
  that network come back as Unknown.
- There is no automatic fallback to the other provider when one is
  down. A switch is always an admin decision. Falling back
  automatically after a timeout could deliver airtime twice.

## Where this lives in the code
- `BLL/BillPayments/Providers/` (contract, factory, outcome, request
  and result types)
- `Infrastructure/Providers/VTpass/`
- `Infrastructure/Providers/CoralPay/` (adapter, settings, DTOs)
- `Api/Extensions/ServiceCollectionExtensions.cs` (`AddBillProviders`:
  the HttpClient and keyed registrations)