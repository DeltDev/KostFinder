import { client } from "@/api/client.gen";
import { postApiAuthRefresh, postApiAuthRevoke } from "@/api/sdk.gen";
import type { AuthUserDto } from "@/api/types.gen";
import { create } from "zustand";
import { persist } from "zustand/middleware";

export interface AuthState {
  token: string | null;
  user: AuthUserDto | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  login: (token: string, user: AuthUserDto) => void;
  setTokens: (token: string) => void;
  logout: () => Promise<void>;
  refreshTokens: () => Promise<string | null>;
}

let refreshPromise: Promise<string | null> | null = null;

/**
 * Performs a singleton refresh operation using the HttpOnly refresh token cookie.
 * Concurrent callers share the same promise to prevent duplicate refresh requests.
 */
export async function refreshAccessToken(): Promise<string | null> {
  if (refreshPromise) {
    return refreshPromise;
  }

  const { logout, setTokens } = useAuth.getState();

  refreshPromise = (async () => {
    try {
      const { data } = await postApiAuthRefresh({
        credentials: "include",
        throwOnError: true,
      });

      if (data?.accessToken) {
        setTokens(data.accessToken);
        return data.accessToken;
      }

      throw new Error("Invalid response received from refresh token endpoint.");
    } catch (err) {
      console.warn("Automatic token refresh failed, signing out:", err);
      await logout();
      return null;
    } finally {
      refreshPromise = null;
    }
  })();

  return refreshPromise;
}

export const useAuth = create<AuthState>()(
  persist(
    (set) => ({
      token: null,
      user: null,
      isAuthenticated: false,
      isLoading: false,

      login: (token: string, user: AuthUserDto) => {
        set({
          token,
          user,
          isAuthenticated: true,
          isLoading: false,
        });
      },

      setTokens: (token: string) => {
        set({
          token,
          isAuthenticated: true,
        });
      },

      logout: async () => {
        set({
          token: null,
          user: null,
          isAuthenticated: false,
          isLoading: false,
        });

        try {
          await postApiAuthRevoke({ credentials: "include" });
        } catch {
          // Ignore revoke errors on client logout
        }
      },

      refreshTokens: async () => {
        return refreshAccessToken();
      },
    }),
    {
      name: "kostfinder_auth",
      version: 2,
      migrate: (persistedState) => {
        if (
          persistedState &&
          typeof persistedState === "object" &&
          "refreshToken" in persistedState
        ) {
          const {
            refreshToken: _legacyRefreshToken,
            ...stateWithoutRefreshToken
          } = persistedState as Record<string, unknown>;

          return stateWithoutRefreshToken as unknown as AuthState;
        }

        return persistedState as AuthState;
      },
      partialize: (state) => ({
        token: state.token,
        user: state.user,
        isAuthenticated: !!state.token && !!state.user,
      }),
    },
  ),
);

// Interceptor to inject JWT Bearer token into outgoing requests
client.interceptors.request.use((request) => {
  const token = useAuth.getState().token;
  if (token) {
    request.headers.set("Authorization", `Bearer ${token}`);
  }
  return request;
});

// Interceptor to automatically refresh access token and retry original request on 401 Unauthorized
client.interceptors.response.use(async (response, request, opts) => {
  if (response.status !== 401) {
    return response;
  }

  const isAuthEndpoint =
    request.url.includes("/api/Auth/refresh") ||
    request.url.includes("/api/Auth/login") ||
    request.url.includes("/api/Auth/revoke");

  if (isAuthEndpoint) {
    return response;
  }

  const { isAuthenticated } = useAuth.getState();
  if (!isAuthenticated) {
    return response;
  }

  // Attempt token refresh using the HttpOnly refresh cookie
  const newToken = await refreshAccessToken();
  if (!newToken) {
    return response;
  }

  // Retry original request with new access token
  const newHeaders = new Headers(request.headers);
  newHeaders.set("Authorization", `Bearer ${newToken}`);

  const hasBody = !["GET", "HEAD"].includes(request.method.toUpperCase());
  const body = hasBody
    ? (opts.serializedBody ?? opts.body ?? undefined)
    : undefined;

  const retryInit: RequestInit = {
    method: request.method,
    headers: newHeaders,
    body:
      typeof body === "object" &&
      !(body instanceof FormData) &&
      !(body instanceof Blob)
        ? JSON.stringify(body)
        : (body as BodyInit | undefined),
    credentials: request.credentials,
    mode: request.mode,
    cache: request.cache,
    redirect: request.redirect,
    referrer: request.referrer,
    integrity: request.integrity,
    keepalive: request.keepalive,
    signal: request.signal,
  };

  return await (opts.fetch ?? fetch)(new Request(request.url, retryInit));
});
