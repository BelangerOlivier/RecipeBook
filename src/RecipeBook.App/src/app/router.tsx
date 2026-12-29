import type { RouteObject } from 'react-router'
import { ErrorPage } from '@/app/ErrorPage'
import { HomePage } from '@/app/HomePage'
import { Layout } from '@/app/Layout'
import { NotFoundPage } from '@/app/NotFoundPage'

export const routes: RouteObject[] = [
  {
    element: <Layout />,
    errorElement: <ErrorPage />,
    children: [
      { index: true, element: <HomePage /> },
      { path: '*', element: <NotFoundPage /> },
    ],
  },
]
