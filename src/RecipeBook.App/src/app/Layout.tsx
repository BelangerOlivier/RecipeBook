import { Link, Outlet } from 'react-router'

export function Layout() {
  return (
    <div className="mx-auto max-w-7xl p-4">
      <header className="mb-6 border-b pb-3">
        <Link to="/" className="text-2xl font-semibold">
          Recipe Book
        </Link>
      </header>
      <main>
        <Outlet />
      </main>
    </div>
  )
}
