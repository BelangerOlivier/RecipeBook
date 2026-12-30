interface RecipeTagsProps {
  tags: string[]
}

export function RecipeTags({ tags }: RecipeTagsProps) {
  if (tags.length === 0) return null

  return (
    <ul aria-label="Tags" className="flex flex-wrap gap-1">
      {tags.map((tag) => (
        <li key={tag} className="rounded-full border px-2 py-0.5 text-xs">
          {tag}
        </li>
      ))}
    </ul>
  )
}
