# Georgian Profit Tax Declaration Service

## Problem Statement

Georgian legal entities are required to file monthly profit tax declarations with the Revenue Service (rs.ge) by the **15th of each following month**. This process is largely manual — accountants must gather transaction data from bank statements, categorize expenses, compute tax under Georgia's Estonian-model profit tax system, and submit the declaration through the rs.ge portal.

This service automates that pipeline by:

- Pulling transaction and statement data from **TBC Bank Open Banking API**
- Looking up taxpayer information from the **rs.ge Public Info API**
- Retrieving waybill data from the **rs.ge Waybill SOAP Service**
- Auto-categorizing transactions into declaration sections
- Computing profit tax using Georgian tax law formulas
- Supporting scheduled automation via Hangfire so declarations are prepared and optionally submitted without manual intervention

---

## Georgian Tax Law Context

Georgia adopted the **Estonian model of profit tax** in 2017. Key rules:

- Tax is triggered only when profit **leaves** the company (distribution, not accrual)
- Standard rate: **15%** — applied as `amount × 15/85` on the gross distribution
- International/Virtual Zone companies: **5%** — applied as `amount × 5/95`
- Free Industrial Zone companies: **0%**
- Declaration period: **monthly**, due by the **15th of the following month**

---

## Architecture

```
Solution
├── Domain                  # Entities, enums — no EF or framework dependencies
├── Application             # Services, DTOs, interfaces, validators
├── Infrastructure          # EF Core, repositories, external API clients
└── WebApi                  # Controllers, middleware, auth, Hangfire
```

### Key Domain Entities

| Entity                        | Purpose                                                       |
| ----------------------------- | ------------------------------------------------------------- |
| `Company`                     | Registered Georgian legal entity with TIN and tax status      |
| `TaxDeclaration`              | Monthly declaration with period (month/year) and status       |
| `ProfitDistribution`          | Section III სტ.16–18 — dividend and profit withdrawal data    |
| `NonBusinessExpenses`         | Section III სტ.19 — undocumented and non-business expenses    |
| `PaymentsToExemptParties`     | Section III სტ.20 — payments to exempt counterparties         |
| `FreeSupplyAndShortages`      | Section III სტ.21 — inventory shortages and free supply       |
| `ExcessRepresentationExpense` | Section III სტ.25 — representation expense over allowed limit |
| `LoanAndCapitalLedger`        | Section III სტ.26 — loan and capital movement tracking        |
| `TaxComputation`              | Section III სტ.28–29 — final tax liability calculation        |
| `UserAutomationSettings`      | Per-user, per-company automation schedule and preferences     |

---

## External APIs Used

### 1. rs.ge Public Taxpayer Info API

**Base URL:** `https://xdata.rs.ge/TaxPayer`

| Method | Endpoint        | Purpose                                                           |
| ------ | --------------- | ----------------------------------------------------------------- |
| `POST` | `/RSPublicInfo` | Look up company name, status, VAT registration, tax regime by TIN |

**Request:**

```json
{ "IdentCode": "204854595" }
```

**Response fields used:**

| Field               | Maps To                                                       |
| ------------------- | ------------------------------------------------------------- |
| `FullName`          | `Company.Name`                                                |
| `RegisteredSubject` | Legal entity type (შპს, სს, etc.)                             |
| `Status`            | `Company.Status`                                              |
| `AdditionalStatus`  | `Company.TaxStatus` (VirtualZone, InternationalCompany, etc.) |
| `NonResident`       | Used to set `CompanyStatus.NonResidentPermanentEstablishment` |

---

### 2. rs.ge Waybill SOAP Service

**WSDL:** `https://services.rs.ge/WayBillService/WayBillService.asmx`

| Method               | Purpose                                              | Declaration Use                                           |
| -------------------- | ---------------------------------------------------- | --------------------------------------------------------- |
| `get_waybills`       | Seller's issued waybills for a period                | `FreeSupplyAndShortages` — cancelled waybills = shortages |
| `get_buyer_waybills` | Received waybills                                    | Cross-check `NonBusinessExpenses`                         |
| `get_waybills_v1`    | Both sides filtered by update date (max 3-day range) | Reconciliation                                            |
| `get_name_from_tin`  | Counterparty name lookup by TIN                      | Transaction categorization enrichment                     |

**Waybill status codes used:**

| Status | Meaning             | Usage                                                                  |
| ------ | ------------------- | ---------------------------------------------------------------------- |
| `1`    | Active (in transit) | Outstanding receivables → `LoanAndCapitalLedger`                       |
| `2`    | Closed (delivered)  | Normal completed sale                                                  |
| `-2`   | Cancelled           | Goods left but not received → `FreeSupplyAndShortages.otherFreeSupply` |

**Test credentials:**

```
user: tbilisi / password: 123456 / TIN: 206322102
user: satesto2 / password: 123456 / TIN: 12345678910
```

---

### 3. TBC Bank Open Banking API (AIS)

**Base URL:** `https://api.tbcbank.ge/v1`

**OAuth 2.0 flow:** Authorization Code Grant

| Endpoint                          | Purpose                               | Declaration Use                                     |
| --------------------------------- | ------------------------------------- | --------------------------------------------------- |
| `GET /accounts`                   | List company bank accounts            | Identify account IDs                                |
| `GET /accounts/{id}/transactions` | Transaction history with counterparty | Categorize expenses and income                      |
| `POST /GetAccountStatement`       | Aggregated period summary             | Revenue, salary fund, loan balances                 |
| `GET /cards/{id}/transactions`    | Business card spending                | `NonBusinessExpenses.expenseWithoutBusinessPurpose` |
| `GET /exchange-rates/commercial`  | GEL exchange rates                    | Foreign currency → GEL conversion                   |

**Transaction categorization logic:**

| Transaction Flag                 | Maps To                                                         |
| -------------------------------- | --------------------------------------------------------------- |
| `OUT` + `IsDividend`             | `ProfitDistribution.dividendFromInvestmentCompanyToNonResident` |
| `OUT` + `IsAdvanceToIndividual`  | `PaymentsToExemptParties.advancePaidToExemptParty`              |
| `OUT` + `IsLoanToIndividual`     | `PaymentsToExemptParties.claimTransferLossToExemptParty`        |
| `OUT` + `IsRepresentation`       | `ExcessRepresentationExpense.actualRepresentationExpense`       |
| `OUT` + `IsSalary`               | `ExcessRepresentationExpense.annualSalaryFund`                  |
| `OUT` + no VAT + not categorized | `NonBusinessExpenses.undocumentedExpense`                       |
| `IN` all                         | `ExcessRepresentationExpense.annualRevenue`                     |
| Statement `CreditSum`            | `LoanAndCapitalLedger.loansReceived.increase`                   |
| Statement `DebitSum`             | `LoanAndCapitalLedger.loansReceived.decrease`                   |

---

## API Endpoints

### Companies

| Method | Endpoint                     | Description                                            |
| ------ | ---------------------------- | ------------------------------------------------------ |
| `POST` | `/api/companies/seed`        | Register company from TIN — auto-fills name from rs.ge |
| `GET`  | `/api/companies/{companyId}` | Get company details                                    |
| `GET`  | `/api/companies`             | List all companies                                     |

### Declarations

Base route: `/api/companies/{companyId}/declarations`

| Method   | Endpoint                  | Description                                             |
| -------- | ------------------------- | ------------------------------------------------------- |
| `POST`   | `/`                       | Create new declaration for a period                     |
| `GET`    | `/{id}`                   | Get full declaration with all sections                  |
| `GET`    | `/`                       | List declarations for company                           |
| `DELETE` | `/{id}`                   | Delete draft declaration                                |
| `POST`   | `/{id}/prefill-from-bank` | Auto-fill all sections from TBC + rs.ge, then calculate |
| `POST`   | `/{id}/calculate`         | Recalculate tax (use after manual corrections)          |
| `POST`   | `/{id}/submit`            | Submit declaration (sets status = Submitted)            |

### Section Update Endpoints

| Method | Endpoint                                  |
| ------ | ----------------------------------------- |
| `PUT`  | `/{id}/profit-distribution`               |
| `PUT`  | `/{id}/non-business-expenses`             |
| `PUT`  | `/{id}/payments-to-exempt-parties`        |
| `PUT`  | `/{id}/free-supply-and-shortages`         |
| `PUT`  | `/{id}/excess-representation-expense`     |
| `PUT`  | `/{id}/loan-and-capital-ledger`           |
| `PUT`  | `/{id}/tax-computation/manual-inputs`     |
| `PUT`  | `/{id}/old-system-tax-credit`             |
| `POST` | `/{id}/old-system-tax-credit-corrections` |
| `PUT`  | `/{id}/audit-based-tax-reduction`         |
| `PUT`  | `/{id}/gambling-tax-computation`          |

### Automation Settings

| Method | Endpoint                                         | Description                             |
| ------ | ------------------------------------------------ | --------------------------------------- |
| `GET`  | `/api/companies/{companyId}/automation-settings` | Get automation preferences              |
| `PUT`  | `/api/companies/{companyId}/automation-settings` | Create or update automation preferences |

---

## Recommended Declaration Flow

### Manual flow

```
POST /companies/seed                    → register company (rs.ge lookup)
POST /declarations                      → create for current period
POST /declarations/{id}/prefill-from-bank → auto-fill + calculate
  (optional) PUT section endpoints      → correct any values
  (optional) POST /calculate            → recalculate after corrections
POST /declarations/{id}/submit          → done
```

### Automated flow (Hangfire)

```
User sets AutoPrefillEnabled=true, AutoPrefillDayOfMonth=2

Every month on the 2nd at 08:00 UTC:
  → Hangfire creates declaration for previous month
  → Prefills from TBC + rs.ge
  → Calculates tax
  → Stops for user review (AutoSubmitEnabled=false by default)

User reviews before 15th deadline → submits manually
```

---

## Fields Auto-Filled vs Manual

### Auto-filled by prefill-from-bank

| Field                                                           | Source                             |
| --------------------------------------------------------------- | ---------------------------------- |
| `profitDistribution.dividendFromInvestmentCompanyToNonResident` | TBC — dividend transactions        |
| `paymentsToExemptParties.advancePaidToExemptParty`              | TBC — advance transactions         |
| `paymentsToExemptParties.claimTransferLossToExemptParty`        | TBC — loan transactions            |
| `nonBusinessExpenses.undocumentedExpense`                       | TBC — unflagged OUT transactions   |
| `excessRepresentationExpense.actualRepresentationExpense`       | TBC — representation transactions  |
| `excessRepresentationExpense.annualSalaryFund`                  | TBC — salary transactions (annual) |
| `excessRepresentationExpense.annualRevenue`                     | TBC — IN transactions (annual)     |
| `loanAndCapitalLedger` (all balances)                           | TBC — account statement            |
| `freeSupplyAndShortages.otherFreeSupply`                        | rs.ge — cancelled waybills         |

### Always manual (cannot be derived from any API)

| Field                                               | Reason                                  |
| --------------------------------------------------- | --------------------------------------- |
| `freeSupplyAndShortages.inventoryShortage`          | Physical inventory count required       |
| `nonBusinessExpenses.expenseWithoutBusinessPurpose` | Accountant judgment                     |
| `nonBusinessExpenses.otherNonBusinessExpense`       | Accountant judgment                     |
| `taxComputation.exemptDistributions`                | Accountant knowledge of exempt earnings |
| `taxComputation.creditFromForeignTax`               | Foreign tax certificates required       |
| `taxComputation.creditFromArticle309`               | Pre-2017 legacy credit data             |

> For a standard Georgian service company all manual fields are typically 0, making the flow fully automated.

## Tech Stack

| Layer           | Technology                             |
| --------------- | -------------------------------------- |
| Runtime         | .NET 8, ASP.NET Core                   |
| ORM             | Entity Framework Core 8 + SQL Server   |
| Auth            | ASP.NET Core Identity + JWT Bearer     |
| Validation      | FluentValidation                       |
| Mapping         | Mapster                                |
| Background Jobs | Hangfire + Hangfire.SqlServer          |
| HTTP Client     | `HttpClient` with `IHttpClientFactory` |
| SOAP Client     | Raw `HttpClient` + XML parsing         |
| Logging         | Microsoft.Extensions.Logging           |

---

## Setup

```bash
# 1. Clone and restore
dotnet restore

# 2. Set connection string in appsettings.json
"ConnectionStrings": {
  "DefaultConnection": "Server=...;Database=DeclarationDb;..."
}

# 3. Run migrations
dotnet ef database update --project Infrastructure --startup-project WebApi

# 4. Run
dotnet run --project WebApi
```

**Hangfire dashboard:** `https://localhost:7089/hangfire`

---

## Environment Notes

- `MockTbcBankClient` — simulates TBC AIS with realistic Georgian transaction data
- `MockRsGeWaybillClient` — simulates rs.ge waybill responses
- `MockTaxpayerLookupService` — can be swapped back if rs.ge API is unreachable
- Real TBC OAuth requires `client_id` and `client_secret` from TBC Developer Portal
- Real SOAP calls to rs.ge Waybill Service require registered service user credentials
