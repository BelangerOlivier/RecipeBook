import { act } from '@testing-library/react'
import { vi } from 'vitest'

/**
 * jsdom has no IntersectionObserver. Installs a fake and returns a function
 * that simulates scrolling every observed element into view.
 * Call `vi.unstubAllGlobals()` after the test.
 */
export function stubIntersectionObserver() {
  const observers = new Set<() => void>()

  vi.stubGlobal(
    'IntersectionObserver',
    class {
      private readonly notify: () => void

      constructor(callback: IntersectionObserverCallback) {
        this.notify = () =>
          callback(
            [{ isIntersecting: true } as IntersectionObserverEntry],
            this as unknown as IntersectionObserver,
          )
      }

      observe() {
        observers.add(this.notify)
      }

      disconnect() {
        observers.delete(this.notify)
      }
    },
  )

  return () => act(() => observers.forEach((notify) => notify()))
}
