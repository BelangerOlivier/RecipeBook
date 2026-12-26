# AGENTS.md (front-end)

React, TypeScript and Vite, managed with pnpm. Run commands from `src/RecipeBook.App/`.

## Commands

| Task                                                                 | Command                             |
| -------------------------------------------------------------------- | ----------------------------------- |
| Install                                                              | `pnpm install`                      |
| Run (http://localhost:5173, proxies `/api` to http://localhost:5105) | `pnpm dev`                          |
| Regenerate the API client (the API must be running)                  | `pnpm gen:api`                      |
| Test / watch                                                         | `pnpm test` / `pnpm test:watch`     |
| Lint                                                                 | `pnpm lint`                         |
| Type-check                                                           | `pnpm typecheck`                    |
| Format / check                                                       | `pnpm format` / `pnpm format:check` |
| Build                                                                | `pnpm build`                        |

`lint`, `typecheck`, `test`, `format:check` and `build` must pass before a commit.

## Layout (`src/`)

- `app/`: app setup (providers, router, layout, error boundary)
- `features/<area>/`: `api/`, `components/`, `pages/`, `schemas/`
- `shared/`: `api/`, `components/`, `hooks/`, `lib/`
- `shared/api/generated/`: Orval output, committed, never edited by hand
- `test/`: test setup and the MSW server

## Architecture rules

- Imports go one way: `app` → `features` → `shared`.
- A feature never imports from another feature.
- Components do not call `fetch`; they use hooks from the feature's `api/`, built on the generated client.
- Every request goes through `shared/api/httpClient.ts`, which throws `ApiError` with the API's problem details.
- Server data lives in TanStack Query; other state is React state. No global state library.
- Forms use React Hook Form with Zod schemas that match the API's limits.
- Style with Tailwind classes.

## Code rules

- Function components only, one main component per file.
- `PascalCase.tsx` for components, `camelCase.ts` for everything else.
- Named exports. Use `@/` for imports across folders.
- No `any`.
- Tests sit next to the file they test (`RecipeCard.test.tsx`). Fake the API with MSW; unhandled requests fail.
