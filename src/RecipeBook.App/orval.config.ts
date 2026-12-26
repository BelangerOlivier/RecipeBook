import { defineConfig } from 'orval'

export default defineConfig({
  recipeBook: {
    input: {
      // The API must be running in Development.
      target: 'http://localhost:5105/openapi/v1.json',
    },
    output: {
      mode: 'tags-split',
      target: './src/shared/api/generated/endpoints.ts',
      schemas: './src/shared/api/generated/model',
      client: 'react-query',
      httpClient: 'fetch',
      clean: true,
      formatter: 'prettier',
      override: {
        mutator: {
          path: './src/shared/api/httpClient.ts',
          name: 'httpClient',
        },
        fetch: { includeHttpResponseReturnType: false },
      },
    },
  },
})
