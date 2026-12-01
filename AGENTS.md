# EyeCamp backend: agent rules

- For any feature or backend change, use the `eyecamp-feature-implementation` skill and follow it.
- Architecture: service-based Clean Architecture modular monolith (.NET 10, EF Core). No MediatR, no generic repository.
- Project references: Domain <- Application <- Infrastructure; API is the composition root.
- Do not access another module's persistence or services directly. Reference other modules by ID only.
- Non-business helpers go in the layer's `Common` folder. Search it before writing any helper.
- Methods over ~25 lines, nesting over 2 levels, or more than 3 parameters need a reason or must be split.
- After editing C#, run CSharpier on the changed files, then `dotnet build`.
- Never create migrations and never run or write tests unless the task explicitly asks.
- Before finishing, review your own diff against the skill's self-review checklist and fix what fails.
- If existing code violates these rules, do not copy it. Follow the rules and report the violation.

## Placement rules

- One type per file. Never declare an exception class, options class, DTO or interface in the same file as the class that uses it.
- Exception factories: module-internal failures go in an `internal static <Module>Exceptions` class inside that module. Failures thrown across layers or modules go in a public static class in `Application/Security` or `Application/Common`. Exception types stay public; only factory visibility varies.
- Never put an exception factory in an API or Infrastructure implementation file.

## Dependency injection

- `Program.cs` only calls extension methods. It never contains inline service or options configuration beyond a single call per concern.
- Each concern gets its own small extension method in its own file, named `Add<Concern>` (for example `AddJwtAuthentication`, `AddTokenService`), under a `DependencyInjection` folder in the layer that owns it.
- Each layer exposes one `Add<Layer>` method that calls its per-concern methods.
