import { client } from "@/api/client.gen";
import {
  getApiAuthMe,
  postApiAuthRefresh,
  postApiAuthRevoke,
} from "@/api/sdk.gen";
import type { AuthUserDto } from "@/api/types.gen";
import { create } from "zustand";
import { persist } from "zustand/middleware";

export interface AuthState {
  token: string | null;
  refreshToken: string | null;
  user: AuthUserDto | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  login: (token: string, refreshToken: string, user: AuthUserDto) => void;
  setTokens: (token: string, refreshToken: string) => void;
  logout: () => Promise<void>;
  refreshTokens: () => Promise<string | null>;
  refreshUser: () => Promise<void>;
}

let refreshPromise: Promise<string | null> | null = null;

/**
 * Performs a singleton refresh operation using the stored refresh token.
 * Concurrent callers share the same promise to prevent duplicate refresh requests.
 */
export async function refreshAccessToken(): Promise<string | null> {
  if (refreshPromise) {
    return refreshPromise;
  }

  const { refreshToken, logout, setTokens } = useAuth.getState();
  if (!refreshToken) {
    await logout();
    return null;
  }

  refreshPromise = (async () => {
    try {
      const { data } = await postApiAuthRefresh({
        body: { refreshToken },
        throwOnError: true,
      });

      if (data?.accessToken && data?.refreshToken) {
        setTokens(data.accessToken, data.refreshToken);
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
    (set, get) => ({
      token: null,
      refreshToken: null,
      user: null,
      isAuthenticated: false,
      isLoading: false,

      login: (token: string, refreshToken: string, user: AuthUserDto) => {
        set({
          token,
          refreshToken,
          user,
          isAuthenticated: true,
          isLoading: false,
        });
      },

      setTokens: (token: string, refreshToken: string) => {
        set({
          token,
          refreshToken,
          isAuthenticated: true,
        });
      },

      logout: async () => {
        const { refreshToken } = get();
        set({
          token: null,
          refreshToken: null,
          user: null,
          isAuthenticated: false,
          isLoading: false,
        });

        if (refreshToken) {
          try {
            await postApiAuthRevoke({
              body: { refreshToken },
            });
          } catch {
            // Ignore revoke errors on client logout
          }
        }
      },

      refreshTokens: async () => {
        return refreshAccessToken();
      },

      refreshUser: async () => {
        const { token } = get();
        if (!token) return;

        try {
          set({ isLoading: true });
          const { data } = await getApiAuthMe({ throwOnError: true });
          if (data) {
            set({ user: data, isAuthenticated: true });
          }
        } catch {
          // Token expired or invalid and refresh failed
          await get().logout();
        } finally {
          set({ isLoading: false });
        }
      },
    }),
    {
      name: "kostfinder_auth",
      partialize: (state) => ({
        token: state.token,
        refreshToken: state.refreshToken,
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

  const { isAuthenticated, refreshToken, logout } = useAuth.getState();
  if (!isAuthenticated || !refreshToken) {
    await logout();
    return response;
  }

  // Attempt token refresh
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
