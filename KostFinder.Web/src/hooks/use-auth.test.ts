import { postApiAuthRefresh, postApiAuthRevoke } from "@/api/sdk.gen";
import type { AuthUserDto } from "@/api/types.gen";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { refreshAccessToken, useAuth } from "./use-auth";

vi.mock("@/api/sdk.gen", () => ({
  postApiAuthRefresh: vi.fn(),
  postApiAuthRevoke: vi.fn(),
}));

const mockedRefresh = vi.mocked(postApiAuthRefresh);
const mockedRevoke = vi.mocked(postApiAuthRevoke);

const user: AuthUserDto = {
  id: "user-1",
  email: "user@example.com",
  fullName: "User Satu",
  roles: ["Admin"],
};

const AUTH_STORAGE_KEY = "kostfinder_auth";

function storedAuth() {
  const raw = window.localStorage.getItem(AUTH_STORAGE_KEY);
  return raw
    ? (JSON.parse(raw) as {
        state: {
          token: string | null;
          user: AuthUserDto | null;
          isAuthenticated: boolean;
        };
      })
    : null;
}

function authenticatedState() {
  useAuth.setState({
    token: "old-access",
    user,
    isAuthenticated: true,
    isLoading: false,
  });
}

beforeEach(() => {
  vi.spyOn(console, "warn").mockImplementation(() => {});
  useAuth.setState({
    token: null,
    user: null,
    isAuthenticated: false,
    isLoading: false,
  });
});

describe("useAuth login and tokens", () => {
  it("login stores the session and persists it", () => {
    useAuth.getState().login("access-1", user);

    expect(useAuth.getState()).toMatchObject({
      token: "access-1",
      user,
      isAuthenticated: true,
      isLoading: false,
    });
    expect(storedAuth()?.state).toMatchObject({
      token: "access-1",
      user,
      isAuthenticated: true,
    });
    expect(storedAuth()?.state).not.toHaveProperty("refreshToken");
  });

  it("setTokens keeps the cached user and marks the session authenticated", () => {
    useAuth.setState({ user, isAuthenticated: false });

    useAuth.getState().setTokens("access-2");

    expect(useAuth.getState()).toMatchObject({
      token: "access-2",
      user,
      isAuthenticated: true,
    });
  });

  it("only persists isAuthenticated when a user is cached", () => {
    useAuth.getState().setTokens("access-3");

    expect(useAuth.getState().isAuthenticated).toBe(true);
    expect(storedAuth()?.state.isAuthenticated).toBe(false);
  });

  it("drops the legacy refresh token from persisted storage", async () => {
    window.localStorage.setItem(
      AUTH_STORAGE_KEY,
      JSON.stringify({
        state: {
          token: "legacy-access",
          refreshToken: "legacy-refresh",
          user,
          isAuthenticated: true,
        },
        version: 0,
      }),
    );

    await useAuth.persist.rehydrate();

    expect(useAuth.getState().token).toBe("legacy-access");
    expect(storedAuth()?.state).not.toHaveProperty("refreshToken");
  });
});

describe("useAuth logout", () => {
  it("clears the session and revokes the refresh cookie", async () => {
    authenticatedState();
    mockedRevoke.mockResolvedValue({} as never);

    await useAuth.getState().logout();

    expect(mockedRevoke).toHaveBeenCalledWith({ credentials: "include" });
    expect(useAuth.getState()).toMatchObject({
      token: null,
      user: null,
      isAuthenticated: false,
      isLoading: false,
    });
    expect(storedAuth()?.state.isAuthenticated).toBe(false);
  });

  it("still clears the session when revoking fails", async () => {
    authenticatedState();
    mockedRevoke.mockRejectedValue(new Error("network down"));

    await expect(useAuth.getState().logout()).resolves.toBeUndefined();

    expect(useAuth.getState().isAuthenticated).toBe(false);
  });

  it("still calls the revoke endpoint when there is no cached session", async () => {
    await useAuth.getState().logout();

    expect(mockedRevoke).toHaveBeenCalledWith({ credentials: "include" });
  });
});

describe("refreshAccessToken", () => {
  it("exchanges the refresh cookie and stores the new access token", async () => {
    authenticatedState();
    mockedRefresh.mockResolvedValue({
      data: { accessToken: "new-access" },
    } as never);

    const result = await refreshAccessToken();

    expect(result).toBe("new-access");
    expect(mockedRefresh).toHaveBeenCalledWith({
      credentials: "include",
      throwOnError: true,
    });
    expect(useAuth.getState()).toMatchObject({
      token: "new-access",
      isAuthenticated: true,
    });
  });

  it("logs out when the refresh endpoint returns an incomplete payload", async () => {
    authenticatedState();
    mockedRefresh.mockResolvedValue({
      data: { accessToken: null },
    } as never);

    const result = await refreshAccessToken();

    expect(result).toBeNull();
    expect(console.warn).toHaveBeenCalled();
    expect(mockedRevoke).toHaveBeenCalledWith({ credentials: "include" });
    expect(useAuth.getState().isAuthenticated).toBe(false);
  });

  it("logs out when the refresh request fails", async () => {
    authenticatedState();
    mockedRefresh.mockRejectedValue(new Error("refresh revoked"));

    const result = await refreshAccessToken();

    expect(result).toBeNull();
    expect(useAuth.getState()).toMatchObject({
      token: null,
      isAuthenticated: false,
    });
  });

  it("shares one in-flight refresh between concurrent callers", async () => {
    authenticatedState();
    let resolveRefresh!: (value: unknown) => void;
    mockedRefresh.mockReturnValue(
      new Promise((resolve) => {
        resolveRefresh = resolve;
      }) as never,
    );

    const first = refreshAccessToken();
    const second = refreshAccessToken();

    expect(mockedRefresh).toHaveBeenCalledTimes(1);

    resolveRefresh({
      data: { accessToken: "new-access" },
    });

    await expect(first).resolves.toBe("new-access");
    await expect(second).resolves.toBe("new-access");
    expect(useAuth.getState().token).toBe("new-access");
  });
});

describe("refreshTokens", () => {
  it("delegates to the shared refresh helper", async () => {
    authenticatedState();
    mockedRefresh.mockResolvedValue({
      data: { accessToken: "new-access" },
    } as never);

    await expect(useAuth.getState().refreshTokens()).resolves.toBe(
      "new-access",
    );
  });
});
