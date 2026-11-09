import React, { createContext, useContext, useEffect, useState } from "react";
import { client } from "@/api/client.gen";
import { getApiAuthMe } from "@/api/sdk.gen";
import type { AuthUserDto } from "@/api/types.gen";

const TOKEN_STORAGE_KEY = "kostfinder_token";
const USER_STORAGE_KEY = "kostfinder_user";

// Configure client interceptor to automatically add Authorization header
client.interceptors.request.use((request) => {
  const token = localStorage.getItem(TOKEN_STORAGE_KEY);
  if (token) {
    request.headers.set("Authorization", `Bearer ${token}`);
  }
  return request;
});

export interface AuthContextType {
  token: string | null;
  user: AuthUserDto | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  login: (token: string, user: AuthUserDto) => void;
  logout: () => void;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [token, setToken] = useState<string | null>(() => {
    return localStorage.getItem(TOKEN_STORAGE_KEY);
  });

  const [user, setUser] = useState<AuthUserDto | null>(() => {
    const savedUser = localStorage.getItem(USER_STORAGE_KEY);
    if (!savedUser) return null;
    try {
      return JSON.parse(savedUser) as AuthUserDto;
    } catch {
      return null;
    }
  });

  const [isLoading, setIsLoading] = useState<boolean>(true);

  // Sync / refresh user profile on initial mount if token exists
  useEffect(() => {
    let isMounted = true;

    async function initAuth() {
      const storedToken = localStorage.getItem(TOKEN_STORAGE_KEY);
      if (!storedToken) {
        if (isMounted) setIsLoading(false);
        return;
      }

      try {
        const { data } = await getApiAuthMe({ throwOnError: true });
        if (isMounted && data) {
          setUser(data);
          localStorage.setItem(USER_STORAGE_KEY, JSON.stringify(data));
        }
      } catch (err) {
        // Token expired or invalid
        if (isMounted) {
          setToken(null);
          setUser(null);
          localStorage.removeItem(TOKEN_STORAGE_KEY);
          localStorage.removeItem(USER_STORAGE_KEY);
        }
      } finally {
        if (isMounted) setIsLoading(false);
      }
    }

    initAuth();

    return () => {
      isMounted = false;
    };
  }, []);

  const login = (newToken: string, newUser: AuthUserDto) => {
    localStorage.setItem(TOKEN_STORAGE_KEY, newToken);
    localStorage.setItem(USER_STORAGE_KEY, JSON.stringify(newUser));
    setToken(newToken);
    setUser(newUser);
  };

  const logout = () => {
    localStorage.removeItem(TOKEN_STORAGE_KEY);
    localStorage.removeItem(USER_STORAGE_KEY);
    setToken(null);
    setUser(null);
  };

  return (
    <AuthContext.Provider
      value={{
        token,
        user,
        isAuthenticated: !!token && !!user,
        isLoading,
        login,
        logout,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth(): AuthContextType {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error("useAuth must be used within an AuthProvider");
  }
  return context;
}

