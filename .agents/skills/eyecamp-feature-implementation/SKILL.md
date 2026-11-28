---
name: eyecamp-feature-implementation
description: Implement approved EyeCamp backend features and API use cases in the documented service-based Clean Architecture. Use when building or changing feature endpoints, application services, validation, or persistence; not for deciding unapproved product behavior.
---

# EyeCamp feature implementation

Use this skill when implementing a requested EyeCamp backend feature or changing an existing feature workflow. Treat the repository documents and the user's current request as the source of truth.

## Read before coding

Read the relevant feature specification under `src/docs/features/`, plus:

- `src/docs/technical/technical-architecture-and-design.md`
- `src/docs/technical/api-design.md`
- `src/docs/technical/security-design.md`
- `src/docs/product-context.md` when product workflow or scope is involved

Identify the approved behavior, actors and permissions, input/output contracts, state transitions, invariants, data scope, and important failure cases. The product context records current product decisions; do not revive older or conflicting scope. Call out unresolved decisions that affect behavior or contracts instead of inventing an answer.

## Architecture and code placement

Follow the documented **service-based Clean Architecture modular monolith**. Do not introduce MediatR or a command/query handler bus unless the user approves an architecture change. In this project, “handler” refers to an existing ASP.NET handler/filter or exception handler, not a mediator request handler.

- Keep API controllers thin: handle HTTP binding and status/response concerns, then delegate to an Application service. Do not put business rules or direct database queries in controllers.
- Keep Application services focused on one coherent use case or workflow. They orchestrate the operation, authorization, validation boundaries, and persistence; avoid a single broad service for an entire module.
- Keep Domain rules independent of API, Infrastructure, and EF Core.
- Keep EF Core provider configuration, entity configurations, migrations, and external technical implementations in Infrastructure.
- Preserve project references: Application may reference Domain and EF Core, but not API or Infrastructure; Infrastructure may reference Application and Domain; API is the composition root. Application owns `IEyeCampDbContext`; Infrastructure implements and registers it with the concrete `EyeCampDbContext`.
- Organize code by approved business module and feature. Example folder names in architecture docs are illustrative; derive actual modules from the feature specs.

## Apply SOLID with judgment

- **Single Responsibility:** separate HTTP handling, use-case orchestration, domain rules, validation, and infrastructure work. Split services when responsibilities or reasons to change diverge.
- **Open/Closed:** extend through focused components and established contracts when requirements evolve. Do not build generic frameworks for hypothetical features.
- **Liskov Substitution:** keep implementations substitutable for their declared contracts and preserve contract invariants.
- **Interface Segregation:** keep interfaces small and purpose-specific.
- **Dependency Inversion:** introduce interfaces at meaningful module or external-system boundaries. Do not require an interface for every service or class. Use constructor injection and depend on abstractions where a real boundary benefits from one.

SOLID is a design check, not a reason to add layers, wrappers, or indirection without a concrete benefit. Use the established `IEyeCampDbContext` persistence boundary; do not add generic repository or unit-of-work wrappers around it.

## Persistence and access control

- Use asynchronous EF Core operations and pass cancellation tokens.
- Use no-tracking queries for read-only entity queries; project read results to DTOs where practical.
- Inject `IEyeCampDbContext` and use its `DbSet` properties for EF Core LINQ queries. Persist through `IEyeCampDbContext.SaveChangesAsync`. Infrastructure supplies the concrete context. Rely on its normal transaction for a single save; add an explicit short transaction only when multiple database operations must succeed or fail together. Never hold a database transaction across network calls.
- Enforce authorization in the application use case. Global query filters provide default team scope, not authorization. Derive camp/team scope from trusted server-side identity; fail closed when it is absent or invalid.
- Do not access another module's internal service or persistence implementation. Communicate across modules through an explicitly exposed interface and define transaction ownership.

## API, validation, and failures

- Use dedicated request/response DTOs; never expose EF Core entities as API contracts.
- Follow API design conventions, while treating choices marked pending (such as versioning, response envelope, and pagination defaults) as undecided.
- Put request validators beside their feature/module and execute validation before application work. Keep domain invariants enforced independently of request validation.
- Represent expected business failures with the existing typed `BusinessException` family. Its message is returned to clients, so keep it deliberate, actionable, and free of sensitive or implementation details. Use the appropriate not-found, conflict, or forbidden subtype when relevant.
- Do not convert unexpected infrastructure/programming exceptions into business exceptions. Keep those responses generic and log details server-side.

## Formatting

After editing C# code, run CSharpier on the changed C# files before building or summarizing the work. Use the repository's configured CSharpier command. If CSharpier is not installed or configured, report that formatting could not be run and ask before adding the tool or its configuration; do not claim the code was formatted.

## Scope discipline

Implement only the feature behavior requested and supported by approved specs. Do not add speculative features, module names, authentication rules, API policies, or infrastructure providers. Respect the user's testing instructions; this project currently has no test projects, so do not add or run tests unless the user asks.

When finished, summarize the behavior and files changed, describe build/verification performed, and identify any unresolved spec decisions that prevented implementation.
