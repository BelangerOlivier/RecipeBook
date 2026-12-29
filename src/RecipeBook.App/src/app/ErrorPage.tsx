import { useRouteError } from 'react-router'
import { ErrorMessage } from '@/shared/components/ErrorMessage'

/** Shown when a route fails to render. */
export function ErrorPage() {
  const error = useRouteError()

  return (
    <div className="mx-auto max-w-4xl p-4">
      <ErrorMessage error={error} />
      {/* A full reload, to leave the broken state behind. */}
      <a href="/" className="underline">
        Back to the home page
      </a>
    </div>
  )
}
