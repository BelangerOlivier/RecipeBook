/** Stands in for the recipe photo until recipes have images. */
export function RecipeImagePlaceholder() {
  return (
    <div
      aria-hidden="true"
      className="flex aspect-square items-center justify-center bg-gray-200 text-sm text-gray-500 dark:bg-gray-800"
    >
      No image
    </div>
  )
}
