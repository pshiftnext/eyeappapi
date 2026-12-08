---
name: eyecamp-feature-implementation
description: Implement approved EyeCamp backend features and API use cases in the documented service-based Clean Architecture, following SOLID and Clean Code practices. Use when building or changing feature endpoints, application services, validation, or persistence; not for deciding unapproved product behavior.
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

Then inspect the existing code before writing anything new:

- Look at the sibling features in the same module to match established patterns and naming.
- Inspect the `Common` folders in each layer (see "Shared code and utilities") to learn what shared code already exists. Reuse it instead of writing an equivalent.

## Architecture and code placement

Follow the documented **service-based Clean Architecture modular monolith**. Do not introduce MediatR or a command/query handler bus unless the user approves an architecture change. In this project, "handler" refers to an existing ASP.NET handler/filter or exception handler, not a mediator request handler.

- Keep API controllers thin: handle HTTP binding and status/response concerns, then delegate to an Application service. Do not put business rules or direct database queries in controllers.
    - Inject at most 4 services through a controller constructor. Beyond that, either split the controller by feature area or inject per action with `[FromServices]`.
    - Do not create facade classes that wrap several services, and do not add a mediator.
- Keep Domain rules independent of API, Infrastructure, and EF Core.
- Keep EF Core provider configuration, entity configurations, migrations, and external technical implementations in Infrastructure.
- Preserve project references: Application may reference Domain and EF Core, but not API or Infrastructure; Infrastructure may reference Application and Domain; API is the composition root. Application owns `IEyeCampDbContext`; Infrastructure implements and registers it with the concrete `EyeCampDbContext`.
- Organize business code by approved business module and feature. Example folder names in architecture docs are illustrative; derive actual modules from the feature specs.
- Organize non-business shared code in each layer's `Common` folder (see next section).
- The current solution uses `Modules/<Module>/...` in Domain and Application, and `Modules/<Module>/Controllers` in API. Application feature folders currently use `DTOs`, `Validators`, `Services`, `Exceptions`, and `DependencyInjection`; match these names unless a feature has a clear reason to extend the structure.
- Related request/response record types may be grouped in a feature-local `*Contracts.cs` file, as in the current modules. Do not group unrelated types or place consumer-specific exception/options types beside their consumers.

## Application services

Service granularity depends on the kind of module:

- **CRUD-style modules** (Users, Organizations, Schools): one service per resource is fine, for example `UserService` with create, get, list, update and deactivate. Name it `<Resource>Service`.
- **Workflow modules** (screening visits, camps, referrals, synchronization): one service per use case, for example `SubmitVisitStageService`, with one public `ExecuteAsync` method. Name it `<UseCase>Service`.
- Split a CRUD-style service when it passes about 6 public methods or 300 lines, or when its methods need different dependencies.

Rules for every service:

- A service orchestrates: load data, check state, call domain rules, persist, map to a response DTO. It has no HTTP types and no business rules that belong in the Domain.
- Public methods are at most 25 lines. Extract well-named private methods. A mapping used by more than one method lives in one place (a private method or a mapper in the module).
- Inject the concrete service into controllers. Do not create an interface for a service unless it sits at a real boundary: an external system, an implementation in Infrastructure, or a contract exposed to another module. Never create an interface that mirrors every public method.
- Register services as scoped, following the existing registration pattern for the module.
- Current CRUD-style services are concrete sealed classes registered directly by module DI extensions. Continue that pattern; service interfaces are reserved for genuine boundaries.
- Do not inject another module's service or query another module's tables. Reference other modules by ID. If a module needs data from another, add a small interface owned by the providing module and depend on that. Existing violations are not a pattern to copy: report them in the final summary and leave them unless the task is to fix them.
- Existing code is not a style reference. If it conflicts with this skill, follow the skill and report the conflict.

## Shared code and utilities

Business code lives in business modules. Code with no business meaning lives in `Common`. Never leave generic helpers inside a business module.

Before writing any helper, extension method, constant, base class, or utility, search the existing `Common` folders and the wider layer for an equivalent. Reuse it. If the right shared location does not exist yet, check the architecture docs; if they do not define one, create the `Common` folder in the correct layer and mention it in the final summary.

Typical locations (confirm against the actual solution structure):

- `Domain/Common`: base entities, value objects, domain-wide rules and constants.
- `Application/Common`: shared abstractions, extensions, paging/result types, pure helpers with no EF/HTTP dependency.
- `Infrastructure/Common`: shared technical helpers tied to EF Core or external systems.
- `API/Common`: shared filters, middleware, and HTTP-only extensions.

Placement rules:

- Business-specific logic (rules tied to one feature or module) stays in that module.
- Non-business code (string, date, guid, paging, mapping, generic extensions, shared constants, shared result types) goes in the layer's `Common` folder, even when only one module uses it today.
- Put code in the lowest layer that can own it. Pure logic goes in Domain or Application `Common`; EF or external-system helpers go in Infrastructure `Common`; HTTP-only helpers go in API `Common`.
- `Common` code must never depend on a business module.
- Do not create `Utils`, `Helpers`, or `Misc` dumping grounds. Name files by purpose (for example `DateTimeExtensions`, `PagingExtensions`), one concern per file.
- Do not duplicate an existing helper inside a module. Reuse it, or move it to `Common` and update its callers.
- When a helper is found sitting in a business module while working on a feature, move it to `Common` only if the move is small and low risk. Otherwise leave it and report it in the summary.

Do not build speculative frameworks. Generic, obviously non-business helpers still belong in `Common`.

## Clean code rules

- **Names reveal intent.** Use full words and no abbreviations. Avoid vague names such as `Helper`, `Manager`, `Data`, `Info`, `Util`, and `Process`. Name booleans as questions (`IsActive`, `HasAccess`).
- **Small focused methods.** Each method does one thing at one level of abstraction. Aim for roughly 20 lines or fewer. Extract a well-named method when a block needs a comment to explain it.
- **Few parameters.** Prefer 3 or fewer. Group related values into a request or options object. Do not use boolean flag parameters; split into two methods instead.
- **Guard clauses.** Use early returns and guard clauses instead of deep nesting (no more than 2 levels).
- **No duplication (DRY).** Search for existing logic before writing new logic. Extract repeated logic into one place.
- **No magic values.** Replace magic numbers and strings with named constants or enums.
- **Comments explain why, not what.** Prefer better names over comments. Delete commented-out code. Do not leave TODOs without the user's agreement.
- **Safe returns and errors.** Never return null for collections; return empty ones. Do not swallow exceptions silently. Use specific exception types.
- **Command-query separation.** A method either does something (command) or returns something (query), unless there is a clear reason to combine them.
- **Limit coupling.** Avoid long call chains through other objects' internals (Law of Demeter).
- **Boy Scout rule.** Leave the code you touch a little cleaner than you found it, but keep unrelated refactors out of feature work.

Apply these with judgment. Do not split code into unreadable fragments just to satisfy a number. Methods should not be too long or too short.

## Apply SOLID with judgment

- **Single Responsibility:** separate HTTP handling, use-case orchestration, domain rules, validation, and infrastructure work. Split services when responsibilities or reasons to change diverge.See the Application services section for when to split.
- **Open/Closed:** extend through focused components and established contracts when requirements evolve. Do not build generic frameworks for hypothetical features.
- **Liskov Substitution:** keep implementations substitutable for their declared contracts and preserve contract invariants.
- **Interface Segregation:** keep interfaces small and purpose-specific.
- **Dependency Inversion:** introduce interfaces at meaningful module or external-system boundaries. Do not require an interface for every service or class. Use constructor injection and depend on abstractions where a real boundary benefits from one.

SOLID is a design check, not a reason to add layers, wrappers, or indirection without a concrete benefit. Use the established `IEyeCampDbContext` persistence boundary; do not add generic repository or unit-of-work wrappers around it.

## Persistence and access control

- Use asynchronous EF Core operations and pass cancellation tokens.
- Use no-tracking queries for read-only entity queries; project read results to DTOs where practical.
- Inject `IEyeCampDbContext` and use its `DbSet` properties for EF Core LINQ queries. Persist through `IEyeCampDbContext.SaveChangesAsync`. Infrastructure supplies the concrete context. Rely on its normal transaction for a single save; add an explicit short transaction only when multiple database operations must succeed or fail together. Never hold a database transaction across network calls.
- Current persistence contract exposes only the module `DbSet`s needed by implemented features and `SaveChangesAsync`; add a set when a feature needs it, while preserving module ownership rules. Infrastructure currently uses SQL Server and owns model customization, entity configurations, and migrations.
- Global query filters provide default team scope, not authorization. Derive camp/team scope from trusted server-side identity; fail closed when it is absent or invalid.
- Do not access another module's internal service or persistence implementation. Communicate across modules through an explicitly exposed interface and define transaction ownership. This rule applies to business services and persistence; generic helpers belong in `Common` and are shared freely.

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

## Self-review before finishing

Review every new or changed class and method against this checklist:

- Does it contain business meaning? If not, is it in the correct `Common` folder?
- Does an equivalent already exist? Reuse it instead of duplicating.
- Is any file or class named `Helper`, `Util`, `Manager`, or `Misc` inside a business module?
- Is anything duplicated across modules or features?
- Is any method too long, too deeply nested, over-parameterized, or poorly named?
- Are multiple top-level types limited to related request/response records in a feature-local `*Contracts.cs` file?
- Is any exception, options class or DTO declared beside its consumer?
- Are feature and layer registrations kept in their owning DI extensions, with host-level configuration kept in the API composition root?
- Are there magic numbers or strings, commented-out code, or swallowed exceptions?
- Do the project references and dependency directions still follow the architecture rules?
- Was CSharpier run on the changed C# files?

## Final summary

When finished, summarize the behavior and files changed, describe build/verification performed, list any shared code created or reused, and identify any unresolved spec decisions that prevented implementation. Report any misplaced helpers or duplication you noticed but intentionally left untouched.
