import { setupServer } from 'msw/node'

/** Fake API for tests. Add handlers per test with `server.use(...)`. */
export const server = setupServer()
