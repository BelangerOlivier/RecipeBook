import { Link } from 'react-router'

export function NotFoundPage() {
  return (
    <>
      <h1 className="text-3xl font-semibold">Page not found</h1>
      <Link to="/" className="underline">
        Back to the home page
      </Link>
    </>
  )
}
