# EyeCamp backend: agent rules

- For any feature or backend change, use the `eyecamp-feature-implementation` skill and follow it.
- Architecture: service-based Clean Architecture modular monolith (.NET 10, EF Core). No MediatR, no generic repository. Current implementation decisions and module status are recorded in `src/docs/technical/technical-architecture-and-design.md`.
- Project references: Domain <- Application <- Infrastructure; API is the composition root.
- Do not access another module's persistence or services directly. Reference other modules by ID only.
- Non-business helpers go in the layer's `Common` folder. Search it before writing any helper.
- Keep methods focused (usually about 25 lines or fewer), nesting at two levels or less, and parameters at three or fewer. Explain justified exceptions; do not fragment code just to meet a number.
- Follow established code conventions where they reflect an explicit current decision; report existing drift rather than treating every current implementation detail as an intentional standard.
- Small related types (records, constants, value-set classes, and options records) may share a group-named file; do not create a file for a 3–4 line type. Complementary services may share a common service if they are not too big in each. Keep exceptions, options classes, DTOs, and interfaces in their own contract files, separate from consuming services. Namespaces match folders and visibility follows the layer rules.
- Keep public methods around 25 lines or fewer. `ExecuteAsync` should read as named workflow steps; use focused private or internal static methods, guard clauses, no more than two nesting levels, at most four parameters, and no boolean flag parameters. Reuse one eye-level validator with a field path prefix; share assessment-status and refraction rules. Each validator method checks one rule group, while validator classes compose those groups.
- Screening stage services keep that stage's get, save, and submit operations in one service class, following the sibling stage pattern. Check sibling stages before introducing additional service classes for stage operations; split only when the user explicitly requests it.
- After editing C#, run CSharpier on the changed files, then `dotnet build`.
- Never create migrations and never run or write tests unless the task explicitly asks.
- Before finishing, review your own diff against the skill's self-review checklist and fix what fails.
- If existing code violates these rules, do not copy it. Follow the rules and report the violation.
- Stateless helpers (checkers, policies) are internal static classes whose methods take their dependencies as parameters. Types used in a public member signature must be public; keep helpers out of signatures.
- External libraries such as ClosedXML are referenced only from Infrastructure, behind an Application interface; Application never references them.
- Messages and logs never contain personal data from user files.

## Placement rules

- Exception factories: module-internal failures go in an `internal static <Module>Exceptions` class inside that module. Failures thrown across layers or modules go in a public static class in `Application/Security` or `Application/Common`. Exception types stay public; only factory visibility varies.
- Follow folder strcture and naming conventions from other modules.
- Never put an exception factory in an API or Infrastructure implementation file.

## Dependency injection

- `Program.cs` is the composition root: call layer registration extensions and configure ASP.NET host concerns there. Keep feature/service registrations in focused extensions owned by the appropriate layer; avoid artificial extensions used only to shorten `Program.cs`.
- Each concern gets its own small extension method in its own file, named `Add<Concern>` (for example `AddJwtAuthentication`, `AddTokenService`), under a `DependencyInjection` folder in the layer that owns it.
- Each layer exposes one `Add<Layer>` method that calls its per-concern methods.

## Team-scoped data

- Team-scoped entities (Team, TeamMembership, later visits) get an explicit global query filter in EyeCampDbContext, driven by ITeamScope. No reflection or convention-based filters.
- IgnoreQueryFilters() is allowed only in TeamScopeLoader, uniqueness checks, and the ITeamLookup implementation (which returns only ids, names and active flags).
- Load a parent through the filtered set before inserting children for it.
- Never read team ids from tokens or claims; only ITeamScope provides them.
- A caller outside a team gets "not found", not 403.
- The four required screening roles may be named only in CampStaffingPolicy.
- Teams defines ITeamChangeGuard; Camps implements it. Teams must never reference Camps.
- Camp assignment records (CampTeam) are deliberately not team-filtered.
- Visits, stage records and events use team filters without the CanAccessAllTeams bypass; patient records never grant unrestricted access automatically.
- Role names appear only in RolePermissionMap, Security/Authorization/Grants and CampStaffingPolicy. Screening code checks permissions.
- A new permission is added to its module's `All`; the catalog concatenates module lists.
- Visit snapshot fields (AgeAtVisit, ClassAtVisit, SectionAtVisit) are entered at registration and never read back from the student record.
- Token labels are assigned only by Camps when a team is assigned to a camp, never edited, and copied onto the visit at creation.
