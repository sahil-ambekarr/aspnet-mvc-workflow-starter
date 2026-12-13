# ASP.NET MVC Workflow Starter

Clean **ASP.NET MVC + C# + SQL Server** starter blueprint demonstrating layered architecture, Repository Pattern, parameterized stored procedures with Table-Valued Parameters (TVP), and asynchronous webhook integration with external automation services (such as self-hosted **n8n**).

## Problem

Monolithic enterprise web applications often place SQL queries, HTTP calls, and business validation directly inside MVC controllers—making code hard to test, prone to concurrency deadlocks, and tightly coupled to third-party APIs.

## Architecture

```text
Presentation (ASP.NET MVC Controllers)
        │
        ▼
Service Layer (WorkflowOrchestrationService + Validation)
        │
        ├──▶ Repository Layer (ADO.NET / Parameterized Stored Procedures + TVP) ──▶ SQL Server
        └──▶ Async Webhook Dispatcher (HTTP POST) ──▶ External Automation (n8n)
```

## Project Structure

```text
aspnet-mvc-workflow-starter/
├── database/
│   ├── 001_initial_schema.sql          # Tables, TVP types, and covering indexes
│   └── 002_stored_procedures.sql       # Transactional UPSERT & status stored procedures
├── src/
│   ├── WorkflowStarter.Domain/         # Entities, DTOs, and repository interfaces
│   ├── WorkflowStarter.Data/           # SQL Server repository implementation
│   ├── WorkflowStarter.Services/       # Business orchestration & webhook dispatch
│   └── WorkflowStarter.Web/            # MVC controller, REST callback endpoint & config template
└── README.md
```

## Setup

1. Create a SQL Server database and execute `database/001_initial_schema.sql` followed by `database/002_stored_procedures.sql`.
2. Copy `src/WorkflowStarter.Web/Web.config.template` to `Web.config` and configure your local SQL Server connection string and webhook secret.
3. Open the project structure in Visual Studio, restore NuGet packages (`System.Data.SqlClient` / `Dapper`, `Newtonsoft.Json`), and build.

## What This Demonstrates

- **Clean Architecture:** Strict separation between presentation, business orchestration, and SQL data access.
- **Database Concurrency Safety:** Parameterized stored procedures, `TRY/CATCH` atomic transactions, Table-Valued Parameters, and covering non-clustered indexes.
- **Decoupled AI/Automation Integration:** Non-blocking job creation with authenticated callback ingestion.
