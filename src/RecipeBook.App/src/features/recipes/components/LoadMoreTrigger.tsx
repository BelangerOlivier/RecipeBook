import { useEffect, useRef } from 'react'

interface LoadMoreTriggerProps {
  onVisible: () => void
}

export function LoadMoreTrigger({ onVisible }: LoadMoreTriggerProps) {
  const ref = useRef<HTMLDivElement>(null)

  useEffect(() => {
    const observer = new IntersectionObserver(
      (entries) => {
        if (entries.some((entry) => entry.isIntersecting)) onVisible()
      },
      { rootMargin: '200px' },
    )
    observer.observe(ref.current!)

    return () => observer.disconnect()
  }, [onVisible])

  return <div ref={ref} className="h-px" />
}
