import { render, screen } from '@testing-library/react'
import { expect, test } from 'vitest'
import { ApiError } from '@/shared/api/httpClient'
import { ErrorMessage } from '@/shared/components/ErrorMessage'

test('shows the problem title and detail from the API', () => {
  const error = new ApiError(404, {
    title: 'Not Found',
    detail: 'Recipe was not found.',
  })

  render(<ErrorMessage error={error} />)

  expect(screen.getByRole('alert')).toHaveTextContent('Not Found')
  expect(screen.getByRole('alert')).toHaveTextContent('Recipe was not found.')
})

test('shows a general message for other errors', () => {
  render(<ErrorMessage error={new Error('boom')} />)

  expect(screen.getByRole('alert')).toHaveTextContent('Something went wrong')
})
