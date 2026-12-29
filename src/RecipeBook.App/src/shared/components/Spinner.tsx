export function Spinner() {
  return (
    <div role="status" className="flex justify-center p-4">
      <span className="size-8 animate-spin rounded-full border-4 border-current border-t-transparent" />
      <span className="sr-only">Loading</span>
    </div>
  )
}
