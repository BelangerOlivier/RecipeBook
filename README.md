# Recipe Book

A small recipe-sharing app for the family: one place to keep everyone's recipes instead of scattered notes, screenshots and cookbooks.

> **Status:** early development. The back end is being built first; only creating, listing, reading, updating and deleting recipes, and tagging them, are implemented so far. The front-end shows the list of recipes, under a top menu whose account options (Settings, Logout) do nothing yet.

## Planned features

- [x] Create recipes with ingredients, steps, servings and prep/cook times
- [x] Browse, edit and delete recipes
- [x] Tags
- [ ] Search
- [ ] Weekly menu planning
- [ ] Ingredient price lookup
- [ ] Turn text (or a photo of a recipe) into a structured recipe

## Tech stack

- **.NET 10 / C# 14**, ASP.NET Core Minimal APIs
- **PostgreSQL** with Entity Framework Core (Npgsql)
- **Scrutor** for handler decoration (logging)
- **OpenAPI** document generated in development
- **xUnit** test projects for the API and the domain
- **React** and **TypeScript** front-end, built with Vite and managed with pnpm

## Architecture

The solution follows a **vertical slice** layout on top of a small, framework-free domain:

```
src/
  RecipeBook.Domain/        Entities and business rules (Recipe, Ingredient, RecipeStep, Guard)
  RecipeBook.Api/
    Features/               One file per use case: request, endpoint, command and handler together
    Common/                 Endpoint discovery, Result/Error types, CQRS contracts, logging decorator
    Infrastructure/         EF Core DbContext and entity configurations
  RecipeBook.App/           React front-end
tests/
  RecipeBook.Domain.Tests/
  RecipeBook.Api.Tests/
```

- Every endpoint implements `IEndpoint` and is registered automatically under `/api`.
- Requests are mapped to commands/queries handled by `ICommandHandler` / `IQueryHandler`, wrapped by a logging decorator.
- Handlers return a `Result<T>` instead of throwing; errors are turned into RFC 7807 `ProblemDetails` responses.
- The domain validates its own invariants (lengths, ranges, quantities) through `Guard`.

## Getting started

**Requirements:** [Docker](https://docs.docker.com/get-started/get-docker/) with Compose, and the [.NET 10 SDK](https://dotnet.microsoft.com/download) if you want to run the API outside Docker.

```bash
git clone https://github.com/BelangerOlivier/RecipeBook.git
cd RecipeBook

# PostgreSQL and the API, both in Docker: http://localhost:8080
docker compose up --build
```

To run the API on your machine against the database in Docker:

```bash
docker compose up -d db
dotnet run --project src/RecipeBook.Api
```

The API then listens on `http://localhost:5105` (and `https://localhost:7196` with the `https` profile).

In development, **every API start deletes the database**, recreates it from the migrations and fills it with 20 sample recipes, so anything you added is lost on restart. The OpenAPI document is available at `/openapi/v1.json`.

`docker compose down` stops the containers; add `-v` to also delete the database volume.

To run the front-end, which needs [Node.js](https://nodejs.org/) 22.19 or later and [pnpm](https://pnpm.io/installation):

```bash
cd src/RecipeBook.App
pnpm install
pnpm dev
```

It listens on `http://localhost:5173` and forwards `/api` requests to the API on `http://localhost:5105`. The home page lists the recipes, newest first, and loads more as you scroll.

The typed API client is generated from the OpenAPI document. After changing the API, run `pnpm gen:api` with the API running.

Run the back-end tests (`pnpm test` runs the front-end ones):

```bash
dotnet test
```

## API

| Method | Route               | Description       |
|--------|---------------------|-------------------|
| GET    | `/api/recipes`      | List recipes      |
| GET    | `/api/recipes/{id}` | Get a recipe      |
| POST   | `/api/recipes`      | Create a recipe   |
| PUT    | `/api/recipes/{id}` | Update a recipe   |
| DELETE | `/api/recipes/{id}` | Delete a recipe   |
| GET    | `/api/tags`         | List tags         |

`GET /api/recipes?page=1&pageSize=15` returns recipes newest first, without ingredients or steps, as `{ items, page, pageSize, totalCount, totalPages }`. Both parameters are optional. `pageSize` defaults to 15; values outside 1-100 (and pages below 1) are adjusted to the nearest valid one.

`GET /api/tags` returns the tags in use, sorted by name, as `{ items: [{ name, recipeCount }] }`. Deleted recipes are not counted.

`GET /api/recipes/{id}` returns one recipe with its ingredients and steps in order, or `404` if there is no recipe with that id.

`PUT /api/recipes/{id}` replaces a recipe. It takes the same body as the create request below, and its ingredients and steps replace the current ones. An omitted optional field is cleared, and omitted `servings` becomes 0. It returns `204 No Content`, `400` with details if the body is invalid, or `404` if there is no recipe with that id or it is deleted. If two saves of the same recipe overlap, the later one gets `409 Conflict` and can be retried. There is no check against edits saved since the client last read the recipe: the last save wins.

`DELETE /api/recipes/{id}` returns `204 No Content`, `404` if there is no recipe with that id or it is already deleted, or `409` if it was saved by another request at the same moment. It is a soft delete: the recipe stays in the database, marked as deleted, and the API no longer returns it. There is no restore endpoint yet. In development, the database reset at each start removes deleted recipes too.

Example request to create a recipe:

```json
{
  "title": "Pâté chinois",
  "description": "Family classic",
  "servings": 6,
  "prepTimeMinutes": 30,
  "cookTimeMinutes": 45,
  "tags": ["dinner", "quebecois"],
  "ingredients": [
    { "name": "Ground beef", "quantity": 1, "unit": "lb" },
    { "name": "Cream-style corn", "quantity": 1, "unit": "can" },
    { "name": "Potatoes", "quantity": 6, "unit": null }
  ],
  "steps": [
    "Brown the beef with the onion.",
    "Layer beef, corn and mashed potatoes in a dish.",
    "Bake at 375°F for 45 minutes."
  ]
}
```

A recipe can have up to 100 ingredients, 100 steps and 10 tags of at most 30 characters each. Tags are optional, trimmed and lowercased, and duplicates are removed; a blank tag is rejected. Recipes in the list and single-recipe responses include their `tags`. Numbers must be sent as JSON numbers: `"6"` is rejected with `400`.

Returns `201 Created` with the new recipe's `id`, or `400` with validation details.

---

*Recipe Book is a personal project.*
