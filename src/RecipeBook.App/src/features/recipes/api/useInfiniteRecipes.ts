import { useInfiniteQuery } from '@tanstack/react-query'
import {
  getListRecipesQueryKey,
  listRecipes,
} from '@/shared/api/generated/recipes/recipes'

export const RECIPES_PAGE_SIZE = 16

export function useInfiniteRecipes() {
  return useInfiniteQuery({
    queryKey: [...getListRecipesQueryKey(), 'infinite'],
    queryFn: ({ pageParam, signal }) =>
      listRecipes({ page: pageParam, pageSize: RECIPES_PAGE_SIZE }, { signal }),
    initialPageParam: 1,
    getNextPageParam: ({ page, totalPages }) =>
      page < totalPages ? page + 1 : undefined,
  })
}
