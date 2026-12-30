import type { RouteObject } from 'react-router'
import { ErrorPage } from '@/app/ErrorPage'
import { Layout } from '@/app/Layout'
import { NotFoundPage } from '@/app/NotFoundPage'
import { RecipeListPage } from '@/features/recipes/pages/RecipeListPage'

export const routes: RouteObject[] = [
  {
    element: <Layout />,
    errorElement: <ErrorPage />,
    children: [
      { index: true, element: <RecipeListPage /> },
      { path: '*', element: <NotFoundPage /> },
    ],
  },
]
