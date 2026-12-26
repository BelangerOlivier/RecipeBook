/** The RFC 7807 body the API returns on failure. `errors` is set for validation failures. */
export interface Problem {
  title?: string | null
  detail?: string | null
  errors?: Record<string, string[]>
}

export class ApiError<TProblem = Problem> extends Error {
  readonly status: number
  readonly problem: TProblem | undefined

  constructor(status: number, problem: TProblem | undefined) {
    super(`Request failed with status ${status}`)
    this.name = 'ApiError'
    this.status = status
    this.problem = problem
  }
}

/** Orval uses this as the error type of the generated hooks. */
export type ErrorType<TProblem> = ApiError<TProblem>

/** Every generated request goes through here. */
export async function httpClient<T>(
  url: string,
  options?: RequestInit,
): Promise<T> {
  const response = await fetch(url, options)
  const isJson = response.headers.get('content-type')?.includes('json') ?? false
  const body: unknown = isJson ? await response.json() : undefined

  if (!response.ok) {
    throw new ApiError(response.status, body)
  }

  return body as T
}
