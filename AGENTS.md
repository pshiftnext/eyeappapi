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
