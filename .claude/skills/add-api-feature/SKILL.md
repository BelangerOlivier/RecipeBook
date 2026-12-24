---
name: add-api-feature
description: Add or change an API feature in Recipe Book from start to finish (domain, persistence, vertical slice, tests, verification, docs). Use when asked to add or change an endpoint or use case, for example "get a recipe by id", "delete a recipe" or "tag recipes".
---

# Add an API feature

Requested feature: $ARGUMENTS

`AGENTS.md` holds the conventions, commands and layout. Follow it; this file only adds the procedure. Where "Project rules" at the end has filled-in entries, follow them too.

Interview me until the requirements are clear.

Work through the steps in order. Skip a step only when the feature does not need it, and say so in the final report.

## 1. Scope

- State the route, verb, input, output and error cases of the feature.
- Ask only about what the request, the code and `README.md` leave ambiguous.
- Read `src/RecipeBook.Api/Features/Recipes/CreateRecipe.cs`, and any existing slice closer to the feature.

## 2. Domain

Only if there is new state or a new rule.

- Put rules in `src/RecipeBook.Domain/`, not in the handler.
- Change state through factory methods and entity methods, with `Guard` checks.
- Expose limits as `const` so requests and EF configurations reuse them.

## 3. Persistence

Only if the model changes.

- Add the `DbSet` to `Infrastructure/AppDbContext.cs` for a new aggregate root.
- Add or update the `IEntityTypeConfiguration<T>` in `Infrastructure/Configurations/`.
- Add a migration:

  ```
  dotnet tool restore
  dotnet ef migrations add <Name> --project src/RecipeBook.Api --output-dir Infrastructure/Migrations
  ```

- Read the generated migration before the API runs again: it is applied at startup in Development, by `dotnet run`, `docker compose up` and the API tests. If it drops or truncates data, ask before going further.

## 4. Slice

Create `src/RecipeBook.Api/Features/<Area>/<UseCase>.cs`. A new area also needs a tag in `Features/EndpointTags.cs`.

**Command that returns a value** (create): copy the structure of `CreateRecipe.cs`.

**Query** (read):

- `Query(...) : IQuery<Response>` and `Handler : IQueryHandler<Query, Response>`.
- Read with `AsNoTracking()` and project to `Response`. Never return entities.
- A missing item returns `Error.NotFound("Recipe.NotFound", "...")`.
- The endpoint returns `Results<Ok<Response>, ProblemHttpResult>`.

**Command without a value** (update, delete):

- `Command(...) : ICommand` and `Handler : ICommandHandler<Command>`, returning `Result`.
- Load the entity, return `NotFound` if it is missing, call a domain method, save.
- The endpoint returns `Results<NoContent, ProblemHttpResult>`.

For every endpoint, set `WithName`, `WithTags` and `WithSummary`. Add `ProducesValidationProblem()` when there is validated input.

## 5. Tests

See "First-time setup: tests" if a test project has no reference to the project it tests.

- `tests/RecipeBook.Domain.Tests`: each new or changed domain rule, including its limits.
- `tests/RecipeBook.Api.Tests`: call the endpoint over HTTP. Cover success, and each error case from step 1 (validation failure, not found, conflict).

## 6. Verify

1. `docker compose up -d --wait db`: PostgreSQL from `compose.yaml`, needed by the tests and the API.
2. `dotnet build`: no new warnings.
3. `dotnet test`: all tests pass.
4. Start the API in the background with `dotnet run --project src/RecipeBook.Api`.
5. Call the new endpoint at `http://localhost:5105/api/...` with one valid and one invalid request. Check status codes and bodies.
6. Check that the route appears in `http://localhost:5105/openapi/v1.json`.
7. Stop the API.

If the change touches packages, project files or `Dockerfile`, also run `docker compose build api`.

If Docker or PostgreSQL is unavailable, say which checks did not run. Do not report the feature as verified.

## 7. Docs

- `README.md`: the API table, the planned-features checklist and the status line.
- `AGENTS.md`: only if a convention changed or a known issue was fixed.

## 8. Report

List the files changed, the commands run and their results, and anything skipped. Leave the changes uncommitted.

## First-time setup: tests

Do this once per test project, when a feature first needs it.

1. Add a `ProjectReference` to the tested project in the test `.csproj`.
2. Delete the `UnitTest1.cs` placeholder once a real test exists.
3. For API tests only:
   - Add `Microsoft.AspNetCore.Mvc.Testing` to the test `.csproj`, with a pinned version (test projects do not use central package versions).
   - Use `WebApplicationFactory<Program>`.
   - Override `ConnectionStrings:RecipeBook` to use a separate database, `recipebook_test`, on the `compose.yaml` server. Never run tests against the development database.
   - The factory runs in Development by default, so startup applies the migrations and creates that database. No schema setup is needed in the tests.
4. When both test projects are set up, remove the tests line from "Known issues" in `AGENTS.md`.

## Gotchas

- Endpoints and handlers are found by scanning. Do not register them.
- `DomainExceptionDecorator` turns a `DomainException` into a 400. Do not catch it in handlers.
- Owned collections (`Ingredients`, `Steps`) have no guaranteed order when read: `OrderBy(x => x.Position)`.
- `Recipe.Servings` is `int?` on the entity, but `Recipe.Create` and `UpdateDetails` take `int`.
- The API project has no implicit usings.
- `Dockerfile` copies each `.csproj` by name before restoring. A new project under `src/` needs its own `COPY` line.

## Project rules (to complete)

Fill in what applies. Empty entries are ignored.

- Authentication and ownership:
- Pagination and sorting:
- Route and error-code naming:
- Delete strategy (hard or soft): soft delete, with `IsDeleted` and `DeletedAt` on the entity. The API returns 404 for deleted items.
- Definition of done:
