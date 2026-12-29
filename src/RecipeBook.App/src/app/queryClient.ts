import { QueryClient } from '@tanstack/react-query'
import { ApiError } from '@/shared/api/httpClient'

export function shouldRetry(failureCount: number, error: Error): boolean {
  const isClientError =
    error instanceof ApiError && error.status >= 400 && error.status < 500

  return !isClientError && failureCount < 2
}

export function createQueryClient(): QueryClient {
  return new QueryClient({
    defaultOptions: { queries: { retry: shouldRetry } },
  })
}
