# PayShield

A high-throughput FinTech payment processing and fraud monitoring system built with **ASP.NET Core MVC**, **Entity Framework Core**, and **SQL Server**, engineered to process and query **200,000+ financial records** using clean layered architecture, real-time fraud risk scoring, and database query optimization techniques.

## Tech Stack
- **Backend:** C# (.NET 11), ASP.NET Core MVC, Entity Framework Core (Fluent API)
- **Database:** SQL Server (`(localdb)\MSSQLLocalDB`)
- **Architecture:** Layered Architecture (Thin Controllers, Fraud & Payment Service Layer, Repository Pattern, Read/Write DTOs)

## Database Schema & Scale (200K Rows)
| Table | Records | Purpose |
| :--- | :---: | :--- |
| `Merchants` | 250 | Merchant directory, business categories, active flags, and risk tiers (`Low`, `Medium`, `High`) |
| `CustomerWallets` | 4,750 | Account balances (`decimal(18,2)`), daily spending limits, and wallet statuses (`Active`, `Frozen`, `Suspended`) |
| `PaymentTransactions` | 195,000 | Transaction ledger, unique references, payment modes, risk scores (0–100), and audit remarks |

## Key Engineering Highlights
- **Zero Key-Lookup Queries:** Composite covering indexes (`IX_PaymentTransactions_Dashboard_Covering`), `.AsNoTracking()`, and direct `.Select()` projections into immutable `record` DTOs to eliminate Change Tracker memory overhead and base-table key lookups.
- **Single-Pass SQL Aggregation & Index Seeks:** `GroupBy(_ => 1)` conditional aggregation for dashboard KPI metrics (total volume, counts, flagged/blocked totals, average risk score) and prefix-based (`StartsWith`) B-Tree index seeks for transaction reference search.
- **Real-Time Fraud Engine & Atomic Transactions:** Rule-based risk scoring engine evaluating transaction amount, merchant risk tier, and payment mode (`Completed`, `Flagged`, or `Blocked`), wrapped in atomic `BeginTransactionAsync` database transactions for safe wallet balance deductions.
- **Strict DTO Separation & Over-Posting Defense:** Immutable `record` Read DTOs (`init` accessors) aligned with covering indexes and minimal `class` Write DTOs (`CreatePaymentRequestDto`) preventing client-side `RiskScore` or `Status` manipulation.
- **Database-Level Financial Integrity:** Fluent API `CHECK` constraints (non-negative wallet balances, valid risk score bounds), `DeleteBehavior.Restrict` audit trail protection, and end-to-end `CancellationToken` support.

## Project Architecture
```text
PayShield/
├── Data/            # AppDbContext with Fluent API rules, CHECK constraints & covering indexes
├── Migrations/      # EF Core schema & composite index migrations
├── Models/          # Domain Entities, Enums & immutable Read/Write DTOs
├── Repositories/    # Optimized EF Core data access (AsNoTracking projections & tracked updates)
├── Services/        # Fraud risk scoring engine, limit validation & atomic payment transactions
├── Controllers/     # Thin MVC controllers delegating to IPaymentService
└── Views/           # Razor UI for KPI metrics, server-side paginated ledger & payment initiation
```

## Getting Started
1. **Clone & Configure:** Update `DefaultConnection` in `appsettings.json` to point to `(localdb)\MSSQLLocalDB`.
2. **Apply Migrations & Seed Data:** Run `dotnet ef database update` and execute the set-based T-SQL seeding script to populate the 200,000 benchmark records.
3. **Run Application:** Execute `dotnet run` and navigate to the dashboard to monitor transactions, inspect risk scores, and initiate payments.
