import { screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { delay, http, HttpResponse } from 'msw'
import { afterEach, beforeEach, expect, test, vi } from 'vitest'
import type { ListRecipesSummary } from '@/shared/api/generated/model'
import { stubIntersectionObserver } from '@/test/intersectionObserver'
import { renderWithProviders } from '@/test/renderWithProviders'
import { server } from '@/test/server'

let scrollToEnd: () => void

beforeEach(() => {
  scrollToEnd = stubIntersectionObserver()
})

afterEach(() => vi.unstubAllGlobals())

function recipe(title: string, tags: string[] = []): ListRecipesSummary {
  return {
    id: title,
    title,
    description: null,
    servings: null,
    prepTimeMinutes: null,
    cookTimeMinutes: null,
    createdAt: '2026-01-01T00:00:00Z',
    tags,
  }
}

function page(items: ListRecipesSummary[], number = 1, totalPages = 1) {
  return HttpResponse.json({
    items,
    page: number,
    pageSize: 16,
    totalCount: items.length,
    totalPages,
  })
}

test('shows a card per recipe with its tags', async () => {
  server.use(
    http.get('/api/recipes', () =>
      page([recipe('Soup', ['dinner', 'quick']), recipe('Cake')]),
    ),
  )

  renderWithProviders('/')

  expect(screen.getByRole('status')).toHaveTextContent('Loading')
  expect(
    await screen.findByRole('heading', { name: 'Soup' }),
  ).toBeInTheDocument()
  expect(screen.getByRole('heading', { name: 'Cake' })).toBeInTheDocument()
  expect(screen.getByRole('list', { name: 'Tags' })).toHaveTextContent(
    'dinnerquick',
  )
  expect(screen.queryByRole('status')).not.toBeInTheDocument()
})

test('says when there are no recipes', async () => {
  server.use(http.get('/api/recipes', () => page([])))

  renderWithProviders('/')

  expect(await screen.findByText('No recipes yet.')).toBeInTheDocument()
})

test('shows the API error', async () => {
  server.use(
    http.get('/api/recipes', () =>
      HttpResponse.json({ title: 'Server Error' }, { status: 500 }),
    ),
  )

  renderWithProviders('/')

  expect(await screen.findByRole('alert')).toHaveTextContent('Server Error')
})

test('loads the next page on scroll, with a spinner under the list', async () => {
  const requested: string[] = []
  server.use(
    http.get('/api/recipes', async ({ request }) => {
      const query = new URL(request.url).search
      requested.push(query)

      if (query.includes('page=1&')) return page([recipe('Soup')], 1, 2)

      await delay(50)
      return page([recipe('Cake')], 2, 2)
    }),
  )

  renderWithProviders('/')
  await screen.findByRole('heading', { name: 'Soup' })

  scrollToEnd()

  expect(await screen.findByRole('status')).toHaveTextContent('Loading')
  expect(screen.getByRole('heading', { name: 'Soup' })).toBeInTheDocument()
  expect(
    await screen.findByRole('heading', { name: 'Cake' }),
  ).toBeInTheDocument()

  // The last page is loaded, so scrolling again asks for nothing.
  scrollToEnd()

  await waitFor(() =>
    expect(screen.queryByRole('status')).not.toBeInTheDocument(),
  )
  expect(requested).toEqual(['?page=1&pageSize=16', '?page=2&pageSize=16'])
})

test('keeps the list and offers a retry when the next page fails', async () => {
  let fail = true
  server.use(
    http.get('/api/recipes', ({ request }) => {
      if (new URL(request.url).searchParams.get('page') === '1') {
        return page([recipe('Soup')], 1, 2)
      }

      return fail
        ? HttpResponse.json({ title: 'Server Error' }, { status: 500 })
        : page([recipe('Cake')], 2, 2)
    }),
  )

  renderWithProviders('/')
  await screen.findByRole('heading', { name: 'Soup' })

  scrollToEnd()

  expect(await screen.findByRole('alert')).toHaveTextContent('Server Error')
  expect(screen.getByRole('heading', { name: 'Soup' })).toBeInTheDocument()

  fail = false
  await userEvent.click(screen.getByRole('button', { name: 'Try again' }))

  expect(
    await screen.findByRole('heading', { name: 'Cake' }),
  ).toBeInTheDocument()
})
