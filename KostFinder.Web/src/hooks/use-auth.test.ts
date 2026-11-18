import { getApiAuthMe, postApiAuthRefresh, postApiAuthRevoke } from "@/api/sdk.gen";
import type { AuthUserDto } from "@/api/types.gen";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { refreshAccessToken, useAuth } from "./use-auth";

vi.mock("@/api/sdk.gen", () => ({
  getApiAuthMe: vi.fn(),
  postApiAuthRefresh: vi.fn(),
  postApiAuthRevoke: vi.fn(),
}));

const mockedGetMe = vi.mocked(getApiAuthMe);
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
          refreshToken: string | null;
          user: AuthUserDto | null;
          isAuthenticated: boolean;
        };
      })
    : null;
}

function authenticatedState() {
  useAuth.setState({
    token: "old-access",
    refreshToken: "old-refresh",
    user,
    isAuthenticated: true,
    isLoading: false,
  });
}

beforeEach(() => {
  vi.spyOn(console, "warn").mockImplementation(() => {});
  useAuth.setState({
    token: null,
    refreshToken: null,
    user: null,
    isAuthenticated: false,
    isLoading: false,
  });
});

describe("useAuth login and tokens", () => {
  it("login stores the session and persists it", () => {
    useAuth.getState().login("access-1", "refresh-1", user);

    expect(useAuth.getState()).toMatchObject({
      token: "access-1",
      refreshToken: "refresh-1",
      user,
      isAuthenticated: true,
      isLoading: false,
    });
    expect(storedAuth()?.state).toMatchObject({
      token: "access-1",
      refreshToken: "refresh-1",
      user,
      isAuthenticated: true,
    });
  });

  it("setTokens keeps the cached user and marks the session authenticated", () => {
    useAuth.setState({ user, isAuthenticated: false });

    useAuth.getState().setTokens("access-2", "refresh-2");

    expect(useAuth.getState()).toMatchObject({
      token: "access-2",
      refreshToken: "refresh-2",
      user,
      isAuthenticated: true,
    });
  });

  it("only persists isAuthenticated when a user is cached", () => {
    useAuth.getState().setTokens("access-3", "refresh-3");

    expect(useAuth.getState().isAuthenticated).toBe(true);
    expect(storedAuth()?.state.isAuthenticated).toBe(false);
  });
});

describe("useAuth logout", () => {
  it("clears the session and revokes the refresh token", async () => {
    authenticatedState();
    mockedRevoke.mockResolvedValue({} as never);

    await useAuth.getState().logout();

    expect(mockedRevoke).toHaveBeenCalledWith({
      body: { refreshToken: "old-refresh" },
    });
    expect(useAuth.getState()).toMatchObject({
      token: null,
      refreshToken: null,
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

  it("does not call the API when there is no refresh token", async () => {
    await useAuth.getState().logout();

    expect(mockedRevoke).not.toHaveBeenCalled();
  });
});

describe("refreshAccessToken", () => {
  it("logs out and returns null when there is no refresh token", async () => {
    const result = await refreshAccessToken();

    expect(result).toBeNull();
    expect(mockedRefresh).not.toHaveBeenCalled();
    expect(mockedRevoke).not.toHaveBeenCalled();
  });

  it("exchanges the refresh token and stores the new tokens", async () => {
    authenticatedState();
    mockedRefresh.mockResolvedValue({
      data: { accessToken: "new-access", refreshToken: "new-refresh" },
    } as never);

    const result = await refreshAccessToken();

    expect(result).toBe("new-access");
    expect(mockedRefresh).toHaveBeenCalledWith({
      body: { refreshToken: "old-refresh" },
      throwOnError: true,
    });
    expect(useAuth.getState()).toMatchObject({
      token: "new-access",
      refreshToken: "new-refresh",
      isAuthenticated: true,
    });
  });

  it("logs out when the refresh endpoint returns an incomplete payload", async () => {
    authenticatedState();
    mockedRefresh.mockResolvedValue({
      data: { accessToken: null, refreshToken: null },
    } as never);

    const result = await refreshAccessToken();

    expect(result).toBeNull();
    expect(console.warn).toHaveBeenCalled();
    expect(mockedRevoke).toHaveBeenCalledWith({
      body: { refreshToken: "old-refresh" },
    });
    expect(useAuth.getState().isAuthenticated).toBe(false);
  });

  it("logs out when the refresh request fails", async () => {
    authenticatedState();
    mockedRefresh.mockRejectedValue(new Error("refresh revoked"));

    const result = await refreshAccessToken();

    expect(result).toBeNull();
    expect(useAuth.getState()).toMatchObject({
      token: null,
      refreshToken: null,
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
      data: { accessToken: "new-access", refreshToken: "new-refresh" },
    });

    await expect(first).resolves.toBe("new-access");
    await expect(second).resolves.toBe("new-access");
    expect(useAuth.getState().refreshToken).toBe("new-refresh");
  });
});

describe("refreshTokens", () => {
  it("delegates to the shared refresh helper", async () => {
    authenticatedState();
    mockedRefresh.mockResolvedValue({
      data: { accessToken: "new-access", refreshToken: "new-refresh" },
    } as never);

    await expect(useAuth.getState().refreshTokens()).resolves.toBe(
      "new-access",
    );
  });
});

describe("refreshUser", () => {
  it("does nothing without an access token", async () => {
    await useAuth.getState().refreshUser();

    expect(mockedGetMe).not.toHaveBeenCalled();
  });

  it("replaces the cached user", async () => {
    authenticatedState();
    const updated = { ...user, fullName: "Nama Baru" };
    mockedGetMe.mockResolvedValue({ data: updated } as never);

    await useAuth.getState().refreshUser();

    expect(mockedGetMe).toHaveBeenCalledWith({ throwOnError: true });
    expect(useAuth.getState()).toMatchObject({
      user: updated,
      isAuthenticated: true,
      isLoading: false,
    });
  });

  it("logs out when fetching the profile fails", async () => {
    authenticatedState();
    mockedGetMe.mockRejectedValue(new Error("token expired"));
    mockedRevoke.mockResolvedValue({} as never);

    await useAuth.getState().refreshUser();

    expect(useAuth.getState()).toMatchObject({
      token: null,
      user: null,
      isAuthenticated: false,
      isLoading: false,
    });
  });
});
