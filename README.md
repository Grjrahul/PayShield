PayShield is a FinTech payment processing and fraud risk monitoring application built with ASP.NET Core MVC, Entity Framework Core, and Microsoft SQL Server. Engineered with a clean Service-Repository architecture and DTO-driven data flow, it evaluates transactions in real time using a 0–100 Fraud Risk Engine, guarantees ACID wallet balance integrity via database transactions, and enforces Cookie-based Role-Based Access Control (Manager & Employee) across ~200K+ ledger records.

Core Highlights:

Atomic Risk Engine: Real-time transaction scoring (Success, Flagged, Auto-Blocked) with rollback-safe wallet deductions.

High-Volume Performance: Fast server-side pagination and index-backed prefix search (TXN-...) on 195K+ records.

Role-Based Security (RBAC): Separate Employee and Manager workflows, including Manager-only manual override for flagged/blocked payments.

Clean Architecture: Thin Controllers, decoupled Service/Repository layers, PRG pattern, and CSRF protection.
