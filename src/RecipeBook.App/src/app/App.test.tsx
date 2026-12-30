import { screen } from '@testing-library/react'
import { http, HttpResponse } from 'msw'
import { expect, test } from 'vitest'
import { renderWithProviders } from '@/test/renderWithProviders'
import { server } from '@/test/server'

test('shows the recipe list inside the layout', () => {
  server.use(http.get('/api/recipes', () => HttpResponse.json({ items: [] })))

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
