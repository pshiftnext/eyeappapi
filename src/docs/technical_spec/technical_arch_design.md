# Eye Camp â€“ Technical Architecture & Design Document

| Property    | Value                   |
| ----------- | ----------------------- |
| Document ID | EC-TADD-001             |
| Version     | 1.1                     |
| Status      | Draft                   |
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

### Out of Scope

- React frontend implementation.
- Detailed database schema and entity relationships.
- Detailed API endpoint specifications.
- Hosting-provider-specific infrastructure configuration.

The React application is an API consumer. Backend API integration contracts are included in the technical scope.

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
- `EyeCampDbContext` and its `DbSet` surface, used by application use cases.
- Request and response DTOs.
- Module interfaces.
- Application-level abstractions.
- FluentValidation validators.
- Application exceptions.
- Use-case orchestration.

Rules:

- May depend on Domain.
- May depend on Entity Framework Core and the application's `EyeCampDbContext` for use-case queries and persistence.
- Must not depend on API.
- Must not reference the Infrastructure project or its implementation classes. It deliberately depends on EF Core and its own `EyeCampDbContext` type as described in Section 9.
- Should not contain HTTP-specific concerns.
- Should not duplicate domain business rules.

### 6.3 EyeCamp.Infrastructure

Responsible for technical implementations and external dependencies.

Contains:

- SQL Server provider configuration and registration for `EyeCampDbContext`.
- EF Core entity configurations.
- EF Core migrations.
- Infrastructure service implementations.
- External service integrations.
- Persistence-related implementations.

Rules:

- May depend on Domain and Application.
- Must not own application workflow orchestration.
- Must not become a place for unrelated business logic.

The `EyeCampDbContext` type and its `DbSet` surface are defined in Application so use cases can inject and query it without Application referencing Infrastructure. Infrastructure supplies provider setup, entity configurations, migrations, and the DI registration. Domain entities remain free of EF Core attributes and persistence concerns.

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
Application ------> Entity Framework Core (and its own EyeCampDbContext type)

Infrastructure ---> Application
Infrastructure ---> Domain
```

Infrastructure implementations will be registered through dependency injection.

Project references must be reviewed to ensure Application does not reference Infrastructure. The Application-to-EF Core dependency is intentional; infrastructure owns the provider and persistence implementation details. This is a pragmatic boundary that preserves a framework-independent Domain while allowing use cases to express queries directly.

## 8. Feature-Based Module Organization

Business functionality will be organized by module within the four shared projects.

Illustrative structure:

```text
EyeCamp.Domain/
â””â”€â”€ Modules/
    â”œâ”€â”€ ModuleA/
    â””â”€â”€ ModuleB/

EyeCamp.Application/
â””â”€â”€ Modules/
    â”œâ”€â”€ ModuleA/
    â”‚   â”œâ”€â”€ Services/
    â”‚   â”œâ”€â”€ Interfaces/
    â”‚   â”œâ”€â”€ DTOs/
    â”‚   â””â”€â”€ Validators/
    â”‚
    â””â”€â”€ ModuleB/

EyeCamp.Infrastructure/
â””â”€â”€ Modules/
    â”œâ”€â”€ ModuleA/
    â”‚   â””â”€â”€ Persistence/
    â””â”€â”€ ModuleB/

EyeCamp.API/
â””â”€â”€ Modules/
    â”œâ”€â”€ ModuleA/
    â”‚   â””â”€â”€ Controllers/
    â””â”€â”€ ModuleB/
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
EF Core DbContext
     |
     v
SQL Server
```

Principles:

- Controllers handle HTTP concerns.
- Application services implement use-case orchestration.
- Business rules remain in appropriate domain/application components.
- Services use EF Core DbContext directly for persistence.
- Services should have focused responsibilities.

### Repository Pattern

A generic repository pattern will not be implemented.

EF Core already provides:

- Querying through LINQ.
- Change tracking.
- Persistence.
- Transaction coordination through DbContext.

We will avoid creating unnecessary repository abstractions that merely wrap DbContext.

A separate abstraction should be introduced only when it provides meaningful architectural value, such as a domain-specific persistence operation or a genuine boundary between independently owned modules. Application use cases should inject `EyeCampDbContext` and use EF Core LINQ directly for ordinary queries and writes. Do not add repository or unit-of-work wrappers that merely forward DbContext calls. Reusable query composition may use focused `IQueryable<T>` extensions or specifications.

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
- One shared EyeCampDbContext.
- EF Core for data access.
- Entity configurations organized by module.

Although the database is shared, logical module ownership must be maintained.

A module should not freely modify another module's data simply because both use the same database.

Detailed database entities, relationships, constraints and indexes will be documented separately.

## 12. Team-Level Data Isolation

EF Core Global Query Filters will be used for applicable team-scoped entities.

The filtering scope must be derived from trusted server-side authenticated context.

Principles:

- TeamId and CampId must not be trusted solely because they are supplied by the client.
- Global Query Filters provide default filtering.
- Application services must still enforce authorization.
- Missing or invalid scope must fail closed.
- IgnoreQueryFilters() must be used only for explicitly authorized scenarios.
- Administrative and background-job access must have separately designed scope rules.


## 13. Validation

FluentValidation will be used for request validation.

Principles:

- Validators will be organized by feature.
- Validation must occur consistently before application services execute.
- Complex and conditional validation rules should remain in validator classes.
- Domain invariants must be enforced independently of request validation.
- Database constraints will provide additional data-integrity protection.

## 14. Authentication and Authorization

JWT is the confirmed authentication mechanism.

The detailed design must define:

- Token issuer.
- Token audience.
- Signing-key management.
- Token expiration.
- Claims.
- Role and permission model.
- Active camp/team context.

Authentication identifies the user.

Authorization determines what the user can do and which data the user can access.

These concerns must remain separate.

## 15. Cross-Cutting Concerns

The application should provide consistent handling for:

- Structured logging.
- Centralized exception handling.
- Request correlation IDs.
- Authentication and authorization.
- Input validation.
- Health checks.
- Configuration management.
- OpenAPI documentation.
- Database migrations.

Specific libraries should be selected only when needed.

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

## 17. Pending Technical Decisions

- Final module names and responsibilities.
- Final placement and registration details for the Application-owned `EyeCampDbContext` type (including module-specific configuration composition).
- JWT configuration.
- Refresh-token and revocation strategy.
- Role and permission model.
- Active camp/team context resolution.
- Administrative access rules.
- API versioning.
- Error response format.
- Logging and monitoring provider.
- File storage requirements.
- Hosting provider.
- Database migration deployment process.

These decisions must not be treated as finalized until approved.

## 18. Related Documents

| Document                        | Responsibility                                 |
| ------------------------------- | ---------------------------------------------- |
| Requirements Specification      | What the system must do                        |
| Technical Architecture & Design | How the backend is structured                  |
| API Design                      | How the frontend communicates with the backend |
| Security Design                 | How access and data are protected              |
| Infrastructure & Deployment     | How the application runs                       |
| Database Design                 | How data is structured and stored              |

---

End of Document


