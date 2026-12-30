import { useInfiniteRecipes } from '@/features/recipes/api/useInfiniteRecipes'
import { LoadMoreTrigger } from '@/features/recipes/components/LoadMoreTrigger'
import { RecipeGrid } from '@/features/recipes/components/RecipeGrid'
import { ErrorMessage } from '@/shared/components/ErrorMessage'
import { Spinner } from '@/shared/components/Spinner'

export function RecipeListPage() {
  const {
    data,
    error,
    fetchNextPage,
    hasNextPage,
    isFetchingNextPage,
    isFetchNextPageError,
  } = useInfiniteRecipes()

  const recipes = data?.pages.flatMap((page) => page.items)

  function renderList() {
    if (!recipes) {
      return error ? <ErrorMessage error={error} /> : <Spinner />
    }

    if (recipes.length === 0) return <p>No recipes yet.</p>

    return <RecipeGrid recipes={recipes} />
  }

  function renderNextPage() {
    if (isFetchingNextPage) return <Spinner />

    if (isFetchNextPageError) {
      return (
        <div>
          <ErrorMessage error={error} />
          <button
            type="button"
            onClick={() => void fetchNextPage()}
            className="rounded border px-3 py-1"
          >
            Try again
          </button>
        </div>
      )
    }

    if (hasNextPage) return <LoadMoreTrigger onVisible={fetchNextPage} />
  }

  return (
    <>
      <h1 className="mb-4 text-3xl font-semibold">Recipes</h1>
      {renderList()}
      {renderNextPage()}
    </>
  )
}
