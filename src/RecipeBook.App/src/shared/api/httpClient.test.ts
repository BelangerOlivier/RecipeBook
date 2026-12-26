import { http, HttpResponse } from 'msw'
import { expect, test } from 'vitest'
import { httpClient } from '@/shared/api/httpClient'
import { server } from '@/test/server'

test('returns the JSON body', async () => {
  server.use(http.get('/api/things', () => HttpResponse.json({ id: 1 })))

  await expect(httpClient('/api/things')).resolves.toEqual({ id: 1 })
})

test('returns nothing for 204 No Content', async () => {
  server.use(
    http.delete('/api/things', () => new HttpResponse(null, { status: 204 })),
  )

  await expect(
    httpClient('/api/things', { method: 'DELETE' }),
  ).resolves.toBeUndefined()
})

test('throws the problem details on failure', async () => {
  const problem = { title: 'Invalid', errors: { title: ['Required'] } }
  server.use(
    http.post('/api/things', () =>
      HttpResponse.json(problem, {
        status: 400,
        headers: { 'content-type': 'application/problem+json' },
      }),
    ),
  )

  await expect(
    httpClient('/api/things', { method: 'POST' }),
  ).rejects.toMatchObject({ status: 400, problem })
})
