# AGENTS.md

Recipe Book: a family recipe-sharing app.

## Stack

- .NET 10, C# 14, ASP.NET Core Minimal APIs
- PostgreSQL, EF Core 10 (Npgsql)
- Scrutor (assembly scanning, handler decoration)
- Built-in validation (`AddValidation`) and OpenAPI
- xUnit 2
- Front-end: React 19, TypeScript, Vite, Oxlint, pnpm

## Commands (run from repo root)

| Task | Command |
|---|---|
| Restore local tools (`dotnet-ef`) | `dotnet tool restore` |
| Build | `dotnet build` |
| Test | `dotnet test` |
| One test project | `dotnet test tests/RecipeBook.Domain.Tests` |
| Run (http://localhost:5105) | `dotnet run --project src/RecipeBook.Api` |
| Run with https (7196) | `dotnet run --project src/RecipeBook.Api --launch-profile https` |
| Start PostgreSQL only | `docker compose up -d db` |
| Run API and PostgreSQL in Docker (http://localhost:8080) | `docker compose up --build` |
| Install front-end packages | `pnpm --dir src/RecipeBook.App install` |
| Run the front-end (http://localhost:5173) | `pnpm --dir src/RecipeBook.App dev` |
| Build the front-end | `pnpm --dir src/RecipeBook.App build` |
| Lint the front-end | `pnpm --dir src/RecipeBook.App lint` |
| Test the front-end | `pnpm --dir src/RecipeBook.App test` |
| Regenerate the API client (API running) | `pnpm --dir src/RecipeBook.App gen:api` |
| Add a migration | `dotnet ef migrations add <Name> --project src/RecipeBook.Api --output-dir Infrastructure/Migrations` |

In Development, every startup deletes the database, applies the migrations and seeds the sample recipes (`Infrastructure/Seeding/`).

The connection string `ConnectionStrings:RecipeBook` is set in `src/RecipeBook.Api/appsettings.Development.json` (PostgreSQL from `compose.yaml`). To override it with user secrets, run `dotnet user-secrets init --project src/RecipeBook.Api` first.

## Layout

- `src/RecipeBook.Domain/`: entities and invariants, no framework dependencies
- `src/RecipeBook.Api/Features/<Area>/`: one file per use case
- `src/RecipeBook.Api/Common/`: endpoints, `Result`/`Error`, CQRS contracts, logging decorator
- `src/RecipeBook.Api/Infrastructure/`: `AppDbContext`, EF configurations
- `src/RecipeBook.App/`: React front-end; read its `AGENTS.md` before changing it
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
