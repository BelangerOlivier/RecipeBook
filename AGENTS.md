# AGENTS.md

Recipe Book: a family recipe-sharing app.

## Stack

- .NET 10, C# 14, ASP.NET Core Minimal APIs
- PostgreSQL, EF Core 10 (Npgsql)
- Scrutor (assembly scanning, handler decoration)
- Built-in validation (`AddValidation`) and OpenAPI
- xUnit 2

## Commands (run from repo root)

| Task | Command |
|---|---|
| Build | `dotnet build` |
| Test | `dotnet test` |
| One test project | `dotnet test tests/RecipeBook.Domain.Tests` |
| Run (http://localhost:5105) | `dotnet run --project src/RecipeBook.Api` |
| Run with https (7196) | `dotnet run --project src/RecipeBook.Api --launch-profile https` |

The connection string `ConnectionStrings:RecipeBook` is set in `src/RecipeBook.Api/appsettings.Development.json` (local Postgres). To override it with user secrets, run `dotnet user-secrets init --project src/RecipeBook.Api` first.

## Layout

- `src/RecipeBook.Domain/`: entities and invariants, no framework dependencies
- `src/RecipeBook.Api/Features/<Area>/`: one file per use case
- `src/RecipeBook.Api/Common/`: endpoints, `Result`/`Error`, CQRS contracts, logging decorator
- `src/RecipeBook.Api/Infrastructure/`: `AppDbContext`, EF configurations
- `tests/`: `RecipeBook.Domain.Tests`, `RecipeBook.Api.Tests`

## Read when relevant

Paths are under `src/RecipeBook.Api/` unless they start with another folder or are root files.

| When you are... | Read |
|---|---|
| Adding an endpoint or use case | `Features/Recipes/CreateRecipe.cs` (the template) |
| Working on handler or endpoint registration | `Common/FeaturesRegistrations.cs` |
| Returning errors | `Common/Errors/` |
| Changing domain rules | `src/RecipeBook.Domain/Recipes/Recipe.cs`, `src/RecipeBook.Domain/Common/Guard.cs` |
| Changing persistence | `Infrastructure/Configurations/RecipeConfiguration.cs` |
| Changing the pipeline | `Program.cs`, `Common/GlobalExceptionHandler.cs` |
| Adding a package | `Directory.Packages.props`, `Directory.Build.props` |
| Formatting or naming | `.editorconfig` |
| Checking planned features | `README.md` |

## Conventions

- A use case is one static class holding `Request`, `Response`, `Command`/`Query`, a nested `Endpoint : IEndpoint` and a nested `Handler`.
- Endpoints and handlers are discovered by scanning; do not register them by hand.
- Routes are relative (`"recipes"`); `/api` is added in `Program.cs`. Tags go in `Features/EndpointTags.cs`.
- Handlers return `Result`/`Result<T>`; endpoints convert failures with `error.ToProblem()`.
- Requests are validated with DataAnnotations, using the domain's `const` limits.
- Entities are built through factory methods (`Recipe.Create`), with private setters and `Guard` checks. Entity IDs are `Guid.CreateVersion7()`.
- Get the time from an injected `TimeProvider`.
- The API project has no implicit usings: write them explicitly. Domain and tests have them.
- Use file-scoped namespaces and 4-space indentation in C#.
- API package versions go in `Directory.Packages.props`. Test projects opt out and pin versions in their `.csproj`.
- Commit messages: `feat: ...`, `fix: ...`.

## Known issues

Remove each line once it is fixed.

- Startup fails: `Decorate` in `FeaturesRegistrations.cs` throws when an interface has no implementation (`IQueryHandler<,>`, `ICommandHandler<>`). `TryDecorate` avoids it.
- Startup then fails: `TimeProvider` is not registered. It needs `AddSingleton(TimeProvider.System)`.
- `DomainException` is not mapped to a `Result`: it reaches `GlobalExceptionHandler` and returns 500, not 400.
- No EF migrations, and no `dotnet-ef` tool in `.config/dotnet-tools.json`.
- Tests are empty placeholders, and test projects have no reference to the projects they test.
