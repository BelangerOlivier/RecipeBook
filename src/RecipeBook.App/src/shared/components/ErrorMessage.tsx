import { ApiError } from '@/shared/api/httpClient'

interface ErrorMessageProps {
  error: unknown
}

export function ErrorMessage({ error }: ErrorMessageProps) {
  const problem = error instanceof ApiError ? error.problem : undefined

  return (
    <div role="alert" className="my-4 rounded border border-red-500 p-4">
      <p className="font-semibold">
        {problem?.title ?? 'Something went wrong'}
      </p>
      {problem?.detail && <p>{problem.detail}</p>}
    </div>
  )
}
