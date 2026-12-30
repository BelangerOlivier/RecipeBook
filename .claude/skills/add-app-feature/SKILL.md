---
name: add-app-feature
description: Add or change a front-end feature in Recipe Book from start to finish (scope, API contract, data hooks, forms, components, routing, tests, verification, docs). Use when asked to add or change a page or UI behaviour, for example "show the recipe list", "create recipe form" or "delete button".
---

# Add a front-end feature

Requested feature: $ARGUMENTS

`src/RecipeBook.App/AGENTS.md` holds the conventions, commands and layout. Follow it; this file only adds the procedure. Where "Project rules" at the end has filled-in entries, follow them too.

Paths are under `src/RecipeBook.App/src/` unless they start with another folder or are root files.

Interview me until the requirements are clear.

Work through the steps in order. Skip a step only when the feature does not need it, and say so in the final report.

## 1. Scope

- State the screen or behaviour, URL, data read and written, user actions, and the loading, empty, error and not-found states.
- Ask only about what the request, the code and `README.md` leave ambiguous.
- Read the files under "Reference" below, and any existing feature closer to this one.

## 2. API contract

- Find the hooks and types in `shared/api/generated/`.
- Read the matching slice in `src/RecipeBook.Api/Features/` for status codes, errors and limits.
- If an endpoint is missing or does not fit, stop and ask. Do not edit the API or fake the data.
- If the endpoint exists but the generated client is out of date, regenerate it from the repo root, then review the diff:

  1. `docker compose up -d --wait db`
  2. Start the API in the background with `dotnet run --project src/RecipeBook.Api`. In Development this resets the database.
  3. `pnpm --dir src/RecipeBook.App gen:api`
  4. Stop the API.

## 3. Data hooks

In `features/<area>/api/`.

- Wrap the generated hooks. Components use these wrappers, never `fetch`.
- After a mutation, invalidate the affected queries using the generated query-key functions.

## 4. Schema

Only for forms. In `features/<area>/schemas/`.

- Write a Zod schema with the same limits as the API request and the `const`s in `src/RecipeBook.Domain/`.
- Infer the form type from the schema and map it to the generated request type.

## 5. Components and pages

In `features/<area>/components/` and `features/<area>/pages/`.

- Reuse `shared/components/Spinner.tsx` and `shared/components/ErrorMessage.tsx`.
- Handle every state listed in step 1.
- Forms: React Hook Form with the Zod resolver, submit disabled while saving, API validation errors shown on their fields, other errors through `ErrorMessage`.
- Use accessible markup: labelled inputs, headings, buttons for actions and links for navigation.
- Move code to `shared/` only when a second area needs it.

## 6. Routing

- Add the route in `app/router.tsx`.
- Add a link to it in `app/Layout.tsx` or on the related screen.

## 7. Tests

Put each test next to the file it tests.

- Pages: render with `renderWithProviders` from `test/renderWithProviders.tsx`, and fake the API with `server.use(...)` from `test/server.ts`.
- Cover success, and each state and error from step 1.
- Forms: also cover client validation, the request body sent and an API 400.
- Query elements by role or label.

## 8. Verify

From `src/RecipeBook.App/`, all must pass:

1. `pnpm lint`
2. `pnpm typecheck`
3. `pnpm test`
4. `pnpm format:check`
5. `pnpm build`

The screen is not checked in a browser. Say so in the report.

## 9. Docs

- `README.md`: the status line, the front-end notes under "Getting started" and the planned-features checklist.
- `src/RecipeBook.App/AGENTS.md`: only if a convention changed.

## 10. Report

List the files changed, the commands run and their results, and anything skipped. Leave the changes uncommitted.

## Reference

Files of the recipe list, in `features/recipes/` unless noted:

- Query hook: `api/useInfiniteRecipes.ts`
- Page with loading, empty, error and retry states: `pages/RecipeListPage.tsx`
- Small components: `components/RecipeGrid.tsx`, `components/RecipeCard.tsx`
- Page test with MSW: `pages/RecipeListPage.test.tsx`
- Fake `IntersectionObserver` for tests that scroll: `test/intersectionObserver.ts`

There is no form or schema yet. Add them here when a feature creates the first ones.

## Gotchas

- `getListRecipesQueryKey()` does not match a single recipe's key (`['/api/recipes/<id>']`). After an update or delete, invalidate or remove both.
- `httpClient` throws `ApiError` on any non-2xx status. `problem.errors` is set only for request validation failures; show other errors, such as a domain-rule 400 or a 409, with `ErrorMessage`.
- Match the field names in `problem.errors` to form fields ignoring case.
- Mutation variables are objects: `{ data }`, `{ id, data }` or `{ id }`.
- Unhandled requests fail tests. If `/` starts loading data, `app/App.test.tsx` needs a handler for it.
- A feature imports neither from `app/` nor from another feature. Lint only catches the first.
- `noUncheckedIndexedAccess` is on.
- `react-hook-form`, `@hookform/resolvers` and `zod` are already installed. Ask before adding a package.

## Project rules (to complete)

Fill in what applies. Empty entries are ignored.

- UI text: English only, hard-coded, no translation library.
- Visual style and layout:
- Delete confirmation:
- Navigation after saving:
- Definition of done:
