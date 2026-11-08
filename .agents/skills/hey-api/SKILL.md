---
name: hey-api
description: >-
  Generates and synchronizes TypeScript API SDK and TanStack Query options
  from OpenAPI/Swagger specifications using @hey-api/openapi-ts. Use whenever
  KostFinder.API endpoints/DTOs change, or when integrating frontend queries
  and mutations in KostFinder.Web.
---

# Hey API SDK & TanStack Query Generator

This skill manages OpenAPI code generation for `KostFinder.Web` from `KostFinder.API` using `@hey-api/openapi-ts` with `@tanstack/react-query` v5 plugin.

## Key Configuration Files

- OpenAPI Config: [openapi-ts.config.ts](file:///d:/code/projects/fmlx-kost-finder/KostFinder.Web/openapi-ts.config.ts)
- Backend Swagger Spec: [swagger.json](file:///d:/code/projects/fmlx-kost-finder/KostFinder.API/swagger.json)
- Generated Output: `KostFinder.Web/src/api/`
  - Generated TanStack Query: [react-query.gen.ts](file:///d:/code/projects/fmlx-kost-finder/KostFinder.Web/src/api/@tanstack/react-query.gen.ts)
  - Generated Types: [types.gen.ts](file:///d:/code/projects/fmlx-kost-finder/KostFinder.Web/src/api/types.gen.ts)
  - Generated Client: [client.gen.ts](file:///d:/code/projects/fmlx-kost-finder/KostFinder.Web/src/api/client.gen.ts)

---

## Quick Generation Runbook

### Option 1: End-to-End Automated Script (Recommended)

To rebuild the .NET API, export the swagger schema, and regenerate the TypeScript SDK in one step:

```powershell
powershell -ExecutionPolicy Bypass -File .agents/skills/hey-api/scripts/generate-sdk.ps1
```

### Option 2: Step-by-Step Manual Generation

1. **Rebuild the .NET API:**

   ```powershell
   dotnet build KostFinder.API/KostFinder.API.csproj -c Debug
   ```

2. **Export Swagger Schema:**

   ```powershell
   dotnet swagger tofile --output KostFinder.API/swagger.json KostFinder.API/bin/Debug/net8.0/KostFinder.API.dll v1
   ```

3. **Generate SDK & TanStack Query Hooks in Frontend:**

   ```powershell
   cd KostFinder.Web
   npm run generate-api
   ```

4. **Verify Frontend Compilation:**
   ```powershell
   npm run build
   ```

---

## Configuration Reference (`openapi-ts.config.ts`)

```typescript
import { defineConfig } from "@hey-api/openapi-ts";

export default defineConfig({
  input: "../KostFinder.API/swagger.json",
  output: "src/api",
  plugins: [
    "@hey-api/client-fetch",
    "@hey-api/typescript",
    "@hey-api/sdk",
    "@tanstack/react-query",
  ],
});
```

---

## Usage Guide


### Standard TanStack Query Pattern (Options Spread)

Always use the object-spread pattern when calling `useQuery` or `useMutation`:

```tsx
import { useQuery } from "@tanstack/react-query";
import { getWeatherForecastOptions } from "#/api/@tanstack/react-query.gen";

// Basic query
const query = useQuery({
  ...getWeatherForecastOptions(),
});

// Query with parameters & additional TanStack Query options
const petQuery = useQuery({
  ...getPetByIdOptions({
    path: {
      petId: 1,
    },
  }),
  enabled: true,
  staleTime: 1000 * 60 * 5,
});
```

See [TanStack Query Reference](file:///d:/code/projects/fmlx-kost-finder/.agents/skills/hey-api/references/tanstack-query.md) for full patterns on queries, mutations, and cache invalidation.
