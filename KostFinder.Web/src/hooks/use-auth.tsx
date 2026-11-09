import { client } from "@/api/client.gen";
import { getApiAuthMe } from "@/api/sdk.gen";
import type { AuthUserDto } from "@/api/types.gen";
import { create } from "zustand";
import { persist } from "zustand/middleware";

export interface AuthState {
  token: string | null;
  user: AuthUserDto | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  login: (token: string, user: AuthUserDto) => void;
  logout: () => void;
  refreshUser: () => Promise<void>;
}

export const useAuth = create<AuthState>()(
  persist(
    (set, get) => ({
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

      logout: () => {
        set({
          token: null,
          user: null,
          isAuthenticated: false,
          isLoading: false,
        });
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
          // Token expired or invalid
          get().logout();
        } finally {
          set({ isLoading: false });
        }
      },
    }),
    {
      name: "kostfinder_auth",
      partialize: (state) => ({
        token: state.token,
        user: state.user,
        isAuthenticated: !!state.token && !!state.user,
      }),
    },
  ),
);

// Interceptor attached outside React to automatically inject JWT Bearer token
client.interceptors.request.use((request) => {
  const token = useAuth.getState().token;
  if (token) {
    request.headers.set("Authorization", `Bearer ${token}`);
  }
  return request;
});

// Interceptor to automatically log out on 401 Unauthorized
client.interceptors.response.use((response) => {
  if (response.status === 401) {
    const { isAuthenticated, logout } = useAuth.getState();
    if (isAuthenticated) {
      logout();
    }
  }
  return response;
});
