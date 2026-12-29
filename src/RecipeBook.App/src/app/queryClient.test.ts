import { expect, test } from 'vitest'
import { shouldRetry } from '@/app/queryClient'
import { ApiError } from '@/shared/api/httpClient'

test('does not retry a client error', () => {
  expect(shouldRetry(0, new ApiError(404, undefined))).toBe(false)
})

test('retries a server error twice', () => {
  const error = new ApiError(500, undefined)

  expect(shouldRetry(1, error)).toBe(true)
  expect(shouldRetry(2, error)).toBe(false)
})
