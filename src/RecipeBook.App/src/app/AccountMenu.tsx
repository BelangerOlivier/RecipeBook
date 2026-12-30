import { useEffect, useId, useRef, useState } from 'react'

interface AccountMenuProps {
  userName: string
}

const options = ['Settings', 'Logout']

export function AccountMenu({ userName }: AccountMenuProps) {
  const [isOpen, setIsOpen] = useState(false)
  const containerRef = useRef<HTMLDivElement>(null)
  const toggleRef = useRef<HTMLButtonElement>(null)
  const listId = useId()

  useEffect(() => {
    if (!isOpen) return

    function handlePointerDown(event: PointerEvent) {
      if (!containerRef.current?.contains(event.target as Node)) {
        setIsOpen(false)
      }
    }

    function handleKeyDown(event: KeyboardEvent) {
      if (event.key !== 'Escape') return

      setIsOpen(false)
      toggleRef.current?.focus()
    }

    document.addEventListener('pointerdown', handlePointerDown)
    document.addEventListener('keydown', handleKeyDown)

    return () => {
      document.removeEventListener('pointerdown', handlePointerDown)
      document.removeEventListener('keydown', handleKeyDown)
    }
  }, [isOpen])

  return (
    <div
      ref={containerRef}
      className="relative"
      onBlur={(event) => {
        const next = event.relatedTarget
        if (next && !event.currentTarget.contains(next)) setIsOpen(false)
      }}
    >
      <button
        ref={toggleRef}
        type="button"
        aria-label={`Account: ${userName}`}
        aria-expanded={isOpen}
        aria-controls={listId}
        onClick={() => setIsOpen((open) => !open)}
        className="cursor-pointer rounded border px-3 py-1"
      >
        {userName} <span aria-hidden="true">▾</span>
      </button>
      <ul
        id={listId}
        hidden={!isOpen}
        className="absolute right-0 z-10 mt-1 min-w-40 rounded border bg-white py-1 shadow-lg dark:bg-neutral-900"
      >
        {options.map((option) => (
          <li key={option}>
            <button
              type="button"
              onClick={() => {
                setIsOpen(false)
                toggleRef.current?.focus()
              }}
              className="w-full cursor-pointer px-3 py-1 text-left hover:bg-neutral-100 dark:hover:bg-neutral-800"
            >
              {option}
            </button>
          </li>
        ))}
      </ul>
    </div>
  )
}
