# Eye Camp – Technical Architecture & Design Document

| Property    | Value                   |
| ----------- | ----------------------- |
| Document ID | EC-TADD-001             |
| Version     | 1.1                     |
| Scope       | Backend                 |
| Framework   | ASP.NET Core 10 Web API |
| Database    | Microsoft SQL Server    |
| ORM         | Entity Framework Core   |

## 1. Purpose

This document defines the technical architecture and implementation structure of the Eye Camp backend.

It translates the approved requirements and confirmed technology decisions into an implementation-oriented technical blueprint.

The document defines:

- Overall application architecture.
- Project structure and responsibilities.
- Module organization and boundaries.
- Dependency rules.
- Application service and data access approach.
- Inter-module communication.
- Authentication and data isolation architecture.
- Cross-cutting technical concerns.

## 2. Scope

### In Scope

- ASP.NET Core 10 Web API.
- Clean Architecture.
- Modular Monolith.
- Feature-based module organization.
- Entity Framework Core.
- SQL Server.
- JWT authentication.
- Service-based application design.
- FluentValidation.
- Module communication through interfaces.
- Team-level data isolation.

## 3. Confirmed Technology Stack

| Component      | Technology                            |
| -------------- | ------------------------------------- |
| Backend        | ASP.NET Core 10 Web API               |
| Database       | Microsoft SQL Server                  |
| ORM            | Entity Framework Core                 |
| Authentication | JWT                                   |
| Frontend       | React.js                              |
| Architecture   | Clean Architecture + Modular Monolith |
| Validation     | FluentValidation                      |

## 4. Architectural Approach

### 4.1 Clean Architecture

The application will follow Clean Architecture principles to separate business logic, application workflows, infrastructure and HTTP concerns.

The architecture will use four shared .NET projects:

1. EyeCamp.API
2. EyeCamp.Application
3. EyeCamp.Domain
4. EyeCamp.Infrastructure

The dependency direction must protect the domain and application logic from unnecessary infrastructure and presentation dependencies.

### 4.2 Modular Monolith

The application will be deployed as a single backend application.

Internally, functionality will be divided into independent business modules.

Each module will:

- Own its business responsibilities.
- Maintain its internal implementation.
- Expose interfaces for functionality required by other modules.
- Avoid direct access to another module's internal implementation.

Microservices are not part of the initial architecture.

## 5. Proposed Solution Structure

```text
EyeCamp/
├── src/
│   ├── EyeCamp.API/
│   ├── EyeCamp.Application/
│   ├── EyeCamp.Domain/
│   └── EyeCamp.Infrastructure/
```

The actual business module names and boundaries must be derived from the approved Phase 1 Requirements Specification.

## 6. Project Responsibilities

### 6.1 EyeCamp.Domain

Responsible for core business concepts and domain rules.

Contains:

- Domain entities.
- Value objects.
- Domain enums.
- Business invariants.
- Domain exceptions.
- Domain events where genuinely required.

Rules:

- Must not depend on Application.
- Must not depend on Infrastructure.
- Must not depend on API.
- Must not contain HTTP-specific logic.
- Must not contain EF Core persistence configurations.

### 6.2 EyeCamp.Application

Responsible for application workflows and business use cases.

Contains:

- Application services.
- `IEyeCampDbContext`, the persistence contract used by application use cases.
- Request and response DTOs.
- Module interfaces.
- Application-level abstractions.
- FluentValidation validators.
- Application exceptions.
- Use-case orchestration.

Rules:

- May depend on Domain.
- May depend on Entity Framework Core and `IEyeCampDbContext` for use-case queries and persistence. The interface exposes `DbSet` properties so application services can compose ordinary LINQ queries.
- Must not depend on API.
- Must not reference the Infrastructure project or its implementation classes. The concrete context and provider configuration belong to Infrastructure; Application owns only the persistence interface.
- Should not contain HTTP-specific concerns.
- Should not duplicate domain business rules.

### 6.3 EyeCamp.Infrastructure

Responsible for technical implementations and external dependencies.

Contains:

- Concrete `EyeCampDbContext`, SQL Server provider configuration, and registration of the context behind `IEyeCampDbContext`.
- EF Core entity configurations.
- EF Core migrations.
- Infrastructure service implementations.
- External service integrations.
- Persistence-related implementations.

Rules:

- May depend on Domain and Application.
- Must not own application workflow orchestration.
- Must not become a place for unrelated business logic.

### 6.4 EyeCamp.API

Responsible for the HTTP interface and application composition.

Contains:

- Controllers.
- Middleware configuration.
- Authentication and authorization configuration.
- Dependency injection registration.
- Exception handling.
- OpenAPI configuration.
- Health endpoints.
- The design-time reference to `Microsoft.EntityFrameworkCore.Design` (private asset), required because the API is the startup project for EF Core tooling. See Section 11.1.

Rules:

- Controllers must remain thin.
- Controllers delegate operations to application services.
- Controllers must not directly implement business rules.
- Controllers must not directly query the database.

## 7. Dependency Architecture

The intended dependency direction is:

```text
API
 |
 +------> Application
 |
 +------> Infrastructure (composition root)

Application ------> Domain
Application ------> Entity Framework Core + IEyeCampDbContext

Infrastructure ---> Application (implements IEyeCampDbContext)
Infrastructure ---> Domain
```

Infrastructure registers the concrete `EyeCampDbContext` and maps the Application-owned `IEyeCampDbContext` interface to that same scoped instance through dependency injection. Application services inject the interface. Application may use EF Core LINQ and async query operators through its `DbSet` properties; it does not reference the concrete context or Infrastructure.

Project references must be reviewed to ensure Application does not reference Infrastructure. The Application-to-EF Core dependency is intentional: Infrastructure owns context construction, provider configuration, entity configuration and migrations, while Application owns the interface required by its use cases. The Domain remains independent of EF Core.

## 8. Feature-Based Module Organization

Business functionality will be organized by module within the four shared projects.

Illustrative structure:

```text
EyeCamp.Domain/
└── Modules/
    ├── ModuleA/
    └── ModuleB/

EyeCamp.Application/
└── Modules/
    ├── ModuleA/
    │   ├── Services/
    │   ├── Interfaces/
    │   ├── DTOs/
    │   └── Validators/
    │
    └── ModuleB/

EyeCamp.Infrastructure/
└── Modules/
    ├── ModuleA/
    │   └── Persistence/
    └── ModuleB/

EyeCamp.API/
└── Modules/
    ├── ModuleA/
    │   └── Controllers/
    └── ModuleB/
```

ModuleA and ModuleB are placeholders.

Final module boundaries must be based on Phase 1 requirements.

## 9. Application Design Pattern

The application will follow a service-based approach.

Typical request flow:

```text
HTTP Request
     |
     v
Controller
     |
     v
Application Service
     |
     v
IEyeCampDbContext (Application interface)
     |
     v
EyeCampDbContext (Infrastructure)
     |
     v
SQL Server
```

Principles:

- Controllers handle HTTP concerns.
- Application services implement use-case orchestration.
- Business rules remain in appropriate domain/application components.
- Services inject `IEyeCampDbContext` and use EF Core LINQ directly for persistence queries.
- Infrastructure implements the interface with the concrete `EyeCampDbContext` and registers the mapping in dependency injection.
- Services should have focused responsibilities.

### Repository Pattern

A generic repository pattern will not be implemented.

EF Core already provides:

- Querying through LINQ.
- Change tracking.
- Persistence.
- Transaction coordination through DbContext.

We will avoid creating unnecessary repository abstractions that merely wrap DbContext.

A generic repository pattern will not be implemented. Application owns `IEyeCampDbContext`, which exposes the `DbSet` surface and save operation needed by current use cases. Application services inject this interface and use EF Core LINQ directly for ordinary queries and writes, including focused `IQueryable<T>` extensions or specifications where useful. Infrastructure owns and implements the concrete `EyeCampDbContext`, its provider setup, entity configurations and migrations, and maps the interface to the same scoped context instance. Do not add wrappers that merely forward DbContext calls.

Application use cases must pass cancellation tokens to asynchronous EF Core operations, project read-only results to DTOs where practical, and keep HTTP concerns out of persistence code. Use no-tracking queries for read-only entity queries when change tracking is not needed; tracked queries are appropriate for updates within the request. Use `SaveChangesAsync` through the context to persist a use case's changes. EF Core's default transaction around a single `SaveChanges` is sufficient for ordinary writes; use an explicit transaction only when a use case needs multiple database operations to succeed or fail together. Keep transactions short and do not hold them across network calls.

The Domain project must remain independent of EF Core. EF Core-specific entity configuration belongs in Infrastructure. Keep authorization checks in the application use case even when a global query filter limits visible rows; filters provide a default scope, not permission to perform an operation.

## 10. Module Communication

Modules will communicate through exposed interfaces.

Rules:

- Each module owns its internal implementation.
- Other modules consume only explicitly exposed interfaces.
- Direct injection of another module's internal concrete services is discouraged.
- Direct access to another module's internal persistence implementation is not permitted.
- Circular module dependencies must be avoided.
- Cross-module operations must have clearly defined transaction boundaries.

The exact interfaces will be identified during module implementation.

## 11. Database Architecture

Confirmed decisions:

- One SQL Server database.
- One shared database schema.
- EF Core for data access.
- Entity configurations organized by module.

Although the database is shared, logical module ownership must be maintained. A module should not freely modify another module's data simply because both use the same database.

The concrete `EyeCampDbContext` belongs to Infrastructure. Application owns `IEyeCampDbContext` and may use EF Core LINQ through that contract, as described in Sections 6, 7 and 9. Detailed database entities, relationships, constraints and indexes will be documented separately.

### 11.1 Migrations and Design-Time Tooling

EF Core migrations are created with `dotnet ef`, which runs a **startup project** to build the `DbContext` using the real configuration and dependency injection. The startup project must reference `Microsoft.EntityFrameworkCore.Design`.

`EyeCamp.API` is the composition root: it calls `AddInfrastructure()`, which registers the concrete `EyeCampDbContext` (Infrastructure) and maps it to `IEyeCampDbContext` (Application), and it holds the connection string. It is therefore the startup project for migrations.

Rules:

- `Microsoft.EntityFrameworkCore.Design` is referenced in `EyeCamp.API` with `PrivateAssets="all"`. It is a development-time tooling dependency only: it is not published, not used by application code, and does not flow to other projects.
- This reference does not change the dependency rules in Section 7. Application does not reference Infrastructure, and Domain remains free of EF Core.
- The `DbContext`, entity configurations and migrations remain in `EyeCamp.Infrastructure`.
- No design-time `DbContext` factory is used; migrations run with the same configuration as the application.
- The `Microsoft.EntityFrameworkCore.Design` version and the `dotnet-ef` tool version must match the EF Core version in use.

Commands:

```powershell
dotnet ef migrations add <Name> `
    --project src/EyeCamp.Infrastructure `
    --startup-project src/EyeCamp.API `
    --context EyeCampDbContext `
    --output-dir Persistence/Migrations

dotnet ef database update `
    --project src/EyeCamp.Infrastructure `
    --startup-project src/EyeCamp.API `
    --context EyeCampDbContext
```

## 12. Team-Level Data Isolation

Team-level data isolation is an architectural requirement. The application will use EF Core Global Query Filters for applicable team-scoped entities, with scope derived from trusted server-side authenticated context.

Global Query Filters provide default data filtering; they do not replace application-level authorization. The detailed scope-resolution, authorization, exception and filter-bypass requirements are defined in the Security Design Document.

## 13. Validation

FluentValidation is the selected request-validation framework. Validators are organized by feature/module and run before application services process requests. Domain invariants remain enforced independently of request validation.

API request-validation conventions and error responses are defined in the API Design Document.

## 14. Authentication and Authorization

JWT is the confirmed authentication mechanism. The API project is responsible for configuring authentication and authorization middleware, while application use cases enforce authorization at the use-case boundary.

The authoritative token, role, permission, account-lifecycle and access-control requirements are defined in the Security Design Document. API-facing authentication and authorization conventions are defined in the API Design Document.

## 15. Cross-Cutting Concerns

The application must provide consistent handling for concerns that span modules, including:

- Structured logging and request correlation.
- Centralized exception handling.
- Authentication and authorization integration.
- Request validation.
- Health checks.
- Configuration management.
- OpenAPI documentation.
- Database migrations.

The detailed API, security and operational requirements for these concerns are owned by the API Design, Security Design and Infrastructure & Deployment documents respectively.

## 16. Implementation Principles

1. Implement only functionality supported by approved requirements.
2. Keep controllers thin.
3. Keep services focused.
4. Avoid unnecessary repository abstractions.
5. Preserve module boundaries.
6. Avoid premature microservices.
7. Enforce authorization on the backend.
8. Treat team-level data isolation as a security requirement.
9. Record material architectural deviations.

## Offline and node architecture

- **Terms.** Central = the main system. Node = the SQL Server Express server at a camp site that devices connect to. Bundle = the package central sends to a node before the camp. Change feed = the records the node sends back to central.
- **Topology.** Each team uses exactly one node during a camp. One node serves several teams, but only teams of one camp. The node is assigned per camp assignment (`CampTeam.NodeId`, set when a node registry exists). A `Camp` has no `NodeId`. A central `Nodes` module (name, credential, status) comes later.
- **One codebase, two modes.** The node runs the same backend in node mode, with SQL Server Express, the same EF Core model, its own JWT signing key, bootstrap disabled, and migrations applied through a migration bundle in the installer. Image files are stored on disk, not in the database.
- **Thin clients.** Devices hold no data and no business logic. Drafts are saved on the node. If a device loses the camp network, it cannot work. The node is a single point of failure: backups, backup status and a spare node procedure are required.
- **Authentication is local.** The node verifies logins against password hashes from the bundle and issues its own tokens. Central never validates node tokens.
- **Ownership (who wins on conflict).**
    - Users, schools, camps, assignments: central only; central wins.
    - Memberships of the camp's teams: central before start; the node once the camp is InProgress; the node wins.
    - Visits and clinical records: node only; node wins; a completed or finalized record is never silently overwritten, conflicts are flagged.
    - Students added on site: node; central flags duplicates.
- **Bundle.** One per node. Contains the organization, the camp, its school, the assigned teams and their members, user accounts of members, a replacement pool of active users with a field role (optionally administrator-selected), and the roster. It is built, versioned, imported in one transaction and keeps the original ids. Import is a system operation that bypasses `ICurrentUser` and permissions. A bundle can also be a file imported manually.
- **Replacement on the node.** Uses the same membership and swap services and the same `ITeamChangeGuard`. Coverage is enforced fully; overlap is checked only against local data. Central re-validates on sync and raises attention if a person is double-booked.
- **Change feed.** Ordered records with id, version and type. Central applies them idempotently, per record type according to ownership. Sync states per record: pending, synced, failed, conflict. They live in a separate Sync module, filled from `SaveChanges`.
- **Camp start and completion.** Central starts, completes and finalizes camps for now. The node never changes camp status. Open: the client may ask for node-side start.
- **Day-one entity rules for Roster and Screening.** GUID ids generated in application code (time-ordered). An application-incremented `Version` on every syncable record. Server-assigned `CreatedAt` and `UpdatedAt`. No hard deletes. `CampId` and `TeamId` on every visit and clinical child record.
- **Not now.** Nodes module, Sync module, bundle format, node installer, TLS certificates for the camp network, how devices find the node.
- **Open.** Password changes made centrally only reach a node with a newer bundle. The size of the replacement pool. Who may start a camp.

## 17. Related Documents

| Document                        | Responsibility                                 |
| ------------------------------- | ---------------------------------------------- |
| Requirements Specification      | What the system must do                        |
| Technical Architecture & Design | How the backend is structured                  |
| API Design                      | How the frontend communicates with the backend |
| Security Design                 | How access and data are protected              |
| Infrastructure & Deployment     | How the application runs                       |

---

End of Document
