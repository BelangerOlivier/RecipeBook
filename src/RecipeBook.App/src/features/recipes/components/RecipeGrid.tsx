import { RecipeCard } from '@/features/recipes/components/RecipeCard'
import type { ListRecipesSummary } from '@/shared/api/generated/model'

interface RecipeGridProps {
  recipes: ListRecipesSummary[]
}

export function RecipeGrid({ recipes }: RecipeGridProps) {
  return (
    <ul className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4">
      {recipes.map((recipe) => (
        <li key={recipe.id}>
          <RecipeCard recipe={recipe} />
        </li>
      ))}
    </ul>
  )
}
