import { screen } from '@testing-library/react'
import { expect, test } from 'vitest'
import { renderWithProviders } from '@/test/renderWithProviders'

test('shows the home page inside the layout', () => {
  renderWithProviders('/')

  expect(screen.getByRole('link', { name: 'Recipe Book' })).toBeInTheDocument()
  expect(screen.getByRole('heading', { name: 'Recipes' })).toBeInTheDocument()
})

test('shows the not-found page for an unknown path', () => {
  renderWithProviders('/nope')

  expect(
    screen.getByRole('heading', { name: 'Page not found' }),
  ).toBeInTheDocument()
})
