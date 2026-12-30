import { Link, NavLink, Outlet } from 'react-router'
import { AccountMenu } from '@/app/AccountMenu'

export function Layout() {
  return (
    <div className="mx-auto max-w-7xl p-4">
      <header className="mb-6 flex items-center gap-6 border-b pb-3">
        <Link to="/" className="text-2xl font-semibold">
          Recipe Book
        </Link>
        <nav aria-label="Main">
          <NavLink
            to="/"
            end
            className="hover:underline aria-[current=page]:underline"
          >
            Recipes
          </NavLink>
        </nav>
        <div className="ml-auto">
          <AccountMenu userName="Guest" />
        </div>
      </header>
      <main>
        <Outlet />
      </main>
    </div>
  )
}
