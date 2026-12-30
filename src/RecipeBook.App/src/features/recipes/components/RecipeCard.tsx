import { RecipeImagePlaceholder } from '@/features/recipes/components/RecipeImagePlaceholder'
import { RecipeTags } from '@/features/recipes/components/RecipeTags'
import type { ListRecipesSummary } from '@/shared/api/generated/model'

interface RecipeCardProps {
  recipe: ListRecipesSummary
}

export function RecipeCard({ recipe }: RecipeCardProps) {
  return (
    <article className="h-full overflow-hidden rounded-lg border">
      <RecipeImagePlaceholder />
      <div className="space-y-2 p-3">
        <h2 className="line-clamp-2 font-semibold">{recipe.title}</h2>
        <RecipeTags tags={recipe.tags} />
      </div>
    </article>
  )
}
