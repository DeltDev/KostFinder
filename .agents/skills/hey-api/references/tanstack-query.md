# TanStack Query with Hey API Reference

## Generated Output Files (`KostFinder.Web/src/api/`)

The generated SDK structure:

- `client.gen.ts`: HTTP client instance configured with `@hey-api/client-fetch`.
- `types.gen.ts`: TypeScript interfaces for request bodies, query params, and API response models.
- `sdk.gen.ts`: Raw fetch functions for each endpoint.
- `@tanstack/react-query.gen.ts`: TanStack Query v5 query and mutation option factories, plus query key builders.

---

## Configuring API Base URL

Configure the base URL in your frontend before querying (e.g. in `src/main.tsx` or an API setup file):

```typescript
import { client } from "./api/client.gen";

client.setConfig({
  baseUrl: import.meta.env.VITE_API_URL || "http://localhost:5000",
});
```

---

## Consuming in Components


### 1. `useQuery` with Options Spread Pattern

Pass the generated options into `useQuery` using object spread syntax:

```tsx
import { useQuery } from '@tanstack/react-query';
import { getWeatherForecastOptions } from '#/api/@tanstack/react-query.gen';

export function WeatherWidget() {
  const query = useQuery({
    ...getWeatherForecastOptions(),
  });

  if (query.isLoading) return <div>Loading...</div>;
  if (query.error) return <div>Failed to load data: {query.error.message}</div>;

  return (
    <ul>
      {query.data?.map((item) => (
        <li key={item.date}>{item.summary}</li>
      ))}
    </ul>
  );
}
```

#### With Parameters (e.g. path / query parameters):

```tsx
const query = useQuery({
  ...getPetByIdOptions({
    path: {
      petId: 1,
    },
  }),
  // You can easily chain extra TanStack Query options:
  enabled: !!petId,
  staleTime: 1000 * 60 * 5,
});
```

### 2. Cache Invalidation with `QueryKey`

Use the generated query key functions for exact cache invalidation:

```tsx
import { useQueryClient } from "@tanstack/react-query";
import { getWeatherForecastQueryKey } from "#/api/@tanstack/react-query.gen";

export function RefreshButton() {
  const queryClient = useQueryClient();

  const handleRefresh = () => {
    queryClient.invalidateQueries({
      queryKey: getWeatherForecastQueryKey(),
    });
  };

  return <button onClick={handleRefresh}>Refresh Forecast</button>;
}
```

### 3. Mutations (`useMutation`)

When API endpoints use `POST`, `PUT`, or `DELETE`, Hey API generates mutation options:

```tsx
import { useMutation, useQueryClient } from "@tanstack/react-query";
// import { createKostMutation } from '#/api/@tanstack/react-query.gen';

// const queryClient = useQueryClient();
// const mutation = useMutation({
//   ...createKostMutation(),
//   onSuccess: () => {
//     queryClient.invalidateQueries({ queryKey: getKostsQueryKey() });
//   },
// });
```
