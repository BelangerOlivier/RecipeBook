import { screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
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

test('shows the menu in the header', () => {
  renderWithProviders('/nope')

  expect(screen.getByRole('link', { name: 'Recipe Book' })).toBeInTheDocument()
  expect(screen.getByRole('link', { name: 'Recipes' })).toBeInTheDocument()
  expect(
    screen.getByRole('button', { name: 'Account: Guest' }),
  ).toHaveTextContent('Guest')
})

test.each(['Recipe Book', 'Recipes'])(
  'goes to the recipe list from the %s link',
  async (name) => {
    server.use(http.get('/api/recipes', () => HttpResponse.json({ items: [] })))
    renderWithProviders('/nope')

    await userEvent.click(screen.getByRole('link', { name }))

    expect(
      await screen.findByRole('heading', { name: 'Recipes' }),
    ).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Recipes' })).toHaveAttribute(
      'aria-current',
      'page',
    )
  },
)
