import { client } from "@/api/client.gen";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import {
  render,
  renderHook,
  type RenderHookOptions,
  type RenderOptions,
} from "@testing-library/react";
import type { ReactElement, ReactNode } from "react";
import { IntlProvider } from "react-intl";

/** Query client tuned for tests: no retries, no background garbage collection. */
export function createTestQueryClient(): QueryClient {
  return new QueryClient({
    defaultOptions: {
      queries: { retry: false, gcTime: 0 },
      mutations: { retry: false },
    },
  });
}

/** Points the generated API client at a deterministic base URL. */
export function stubApiBaseUrl(baseUrl = "http://localhost:5144"): void {
  client.setConfig({ baseUrl });
}

export function renderWithProviders(
  ui: ReactElement,
  options: Omit<RenderOptions, "wrapper"> = {},
) {
  const queryClient = createTestQueryClient();

  return {
    queryClient,
    ...render(ui, {
      wrapper: ({ children }: { children: ReactNode }) => (
        <QueryClientProvider client={queryClient}>
          <IntlProvider locale="id" defaultLocale="id">
            {children}
          </IntlProvider>
        </QueryClientProvider>
      ),
      ...options,
    }),
  };
}

export function renderHookWithProviders<Result, Props>(
  hook: (initialProps: Props) => Result,
  options: Omit<RenderHookOptions<Props>, "wrapper"> = {},
) {
  const queryClient = createTestQueryClient();

  return {
    queryClient,
    ...renderHook(hook, {
      wrapper: ({ children }: { children: ReactNode }) => (
        <QueryClientProvider client={queryClient}>
          <IntlProvider locale="id" defaultLocale="id">
            {children}
          </IntlProvider>
        </QueryClientProvider>
      ),
      ...options,
    }),
  };
}
