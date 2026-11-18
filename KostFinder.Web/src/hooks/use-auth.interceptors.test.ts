import { client } from "@/api/client.gen";
import {
  getApiFacilitiesAll,
  postApiAuthRefresh,
  postApiKosts,
} from "@/api/sdk.gen";
import type { AuthUserDto, FacilityDto } from "@/api/types.gen";
import { beforeEach, describe, expect, it, vi } from "vitest";
import { useAuth } from "./use-auth";

const API_BASE_URL = "http://localhost:5144";

const user: AuthUserDto = {
  id: "user-1",
  email: "user@example.com",
  fullName: "User Satu",
  roles: ["Admin"],
};

const facilities: FacilityDto[] = [{ id: 1, name: "WiFi" }];

function jsonResponse(body: unknown, status = 200): Response {
  return {
    ok: status >= 200 && status < 300,
    status,
    headers: new Headers({ "Content-Type": "application/json" }),
    text: async () => JSON.stringify(body),
  } as unknown as Response;
}

function stubFetch(
  impl: (request: Request) => Response | Promise<Response>,
) {
  const fetchMock = vi.fn(async (request: Request) => impl(request));
  vi.stubGlobal("fetch", fetchMock);
  return fetchMock;
}

beforeEach(() => {
  vi.spyOn(console, "warn").mockImplementation(() => {});
  client.setConfig({ baseUrl: API_BASE_URL });
  useAuth.setState({
    token: null,
    refreshToken: null,
    user: null,
    isAuthenticated: false,
    isLoading: false,
  });
});

describe("auth request interceptor", () => {
  it("attaches the stored access token as a Bearer header", async () => {
    useAuth.setState({ token: "access-1", isAuthenticated: true });
    const fetchMock = stubFetch(() => jsonResponse(facilities));

    const { data } = await getApiFacilitiesAll();

    expect(data).toEqual(facilities);
    const request = fetchMock.mock.calls[0][0];
    expect(request.url).toBe(`${API_BASE_URL}/api/facilities/all`);
    expect(request.headers.get("Authorization")).toBe("Bearer access-1");
  });

  it("omits the Authorization header when there is no token", async () => {
    const fetchMock = stubFetch(() => jsonResponse(facilities));

    await getApiFacilitiesAll();

    const request = fetchMock.mock.calls[0][0];
    expect(request.headers.get("Authorization")).toBeNull();
  });
});

describe("401 response interceptor", () => {
  it("refreshes the token and retries the original request", async () => {
    useAuth.setState({
      token: "old-access",
      refreshToken: "old-refresh",
      user,
      isAuthenticated: true,
    });
    let facilityCalls = 0;

    const fetchMock = stubFetch((request) => {
      if (request.url.includes("/api/Auth/refresh")) {
        return jsonResponse({
          accessToken: "new-access",
          refreshToken: "new-refresh",
        });
      }
      facilityCalls += 1;
      return facilityCalls === 1
        ? jsonResponse({ message: "expired" }, 401)
        : jsonResponse(facilities);
    });

    const { data } = await getApiFacilitiesAll({ throwOnError: true });

    expect(data).toEqual(facilities);
    expect(fetchMock).toHaveBeenCalledTimes(3);
    expect(useAuth.getState()).toMatchObject({
      token: "new-access",
      refreshToken: "new-refresh",
      isAuthenticated: true,
    });

    const retryRequest = fetchMock.mock.calls[2][0];
    expect(retryRequest.headers.get("Authorization")).toBe(
      "Bearer new-access",
    );
  });

  it("does not retry a 401 from an auth endpoint", async () => {
    useAuth.setState({
      token: "old-access",
      refreshToken: "old-refresh",
      user,
      isAuthenticated: true,
    });
    const fetchMock = stubFetch(() =>
      jsonResponse({ message: "invalid refresh token" }, 401),
    );

    const result = await postApiAuthRefresh({
      body: { refreshToken: "old-refresh" },
    });

    expect(fetchMock).toHaveBeenCalledTimes(1);
    expect(result.error).toMatchObject({ message: "invalid refresh token" });
    expect(useAuth.getState()).toMatchObject({
      token: "old-access",
      refreshToken: "old-refresh",
      isAuthenticated: true,
    });
  });

  it("logs out without refreshing when no refresh token is stored", async () => {
    useAuth.setState({
      token: "old-access",
      refreshToken: null,
      user,
      isAuthenticated: true,
    });
    const fetchMock = stubFetch(() =>
      jsonResponse({ message: "expired" }, 401),
    );

    const result = await getApiFacilitiesAll();

    expect(fetchMock).toHaveBeenCalledTimes(1);
    expect(result.response?.status).toBe(401);
    expect(useAuth.getState()).toMatchObject({
      token: null,
      refreshToken: null,
      user: null,
      isAuthenticated: false,
    });
  });

  it("logs out without refreshing when the session is not authenticated", async () => {
    const fetchMock = stubFetch(() =>
      jsonResponse({ message: "unauthorized" }, 401),
    );

    const result = await getApiFacilitiesAll();

    expect(fetchMock).toHaveBeenCalledTimes(1);
    expect(result.response?.status).toBe(401);
    expect(useAuth.getState().isAuthenticated).toBe(false);
  });

  it("logs out and surfaces the original 401 when refreshing fails", async () => {
    useAuth.setState({
      token: "old-access",
      refreshToken: "old-refresh",
      user,
      isAuthenticated: true,
    });
    const urls: string[] = [];

    stubFetch((request) => {
      urls.push(request.url);
      if (request.url.includes("/api/Auth/refresh")) {
        return jsonResponse({ message: "refresh revoked" }, 401);
      }
      if (request.url.includes("/api/Auth/revoke")) {
        return jsonResponse({});
      }
      return jsonResponse({ message: "expired" }, 401);
    });

    const result = await getApiFacilitiesAll();

    expect(result.response?.status).toBe(401);
    expect(urls.filter((url) => url.includes("/api/Auth/refresh"))).toHaveLength(
      1,
    );
    expect(urls.filter((url) => url.includes("/api/Auth/revoke"))).toHaveLength(
      1,
    );
    expect(useAuth.getState().isAuthenticated).toBe(false);
  });

  it("retries a POST without losing its JSON body", async () => {
    useAuth.setState({
      token: "old-access",
      refreshToken: "old-refresh",
      user,
      isAuthenticated: true,
    });
    const bodies: string[] = [];
    const authorizations: (string | null)[] = [];
    let kostCalls = 0;

    stubFetch(async (request) => {
      if (request.url.includes("/api/Auth/refresh")) {
        return jsonResponse({
          accessToken: "new-access",
          refreshToken: "new-refresh",
        });
      }

      kostCalls += 1;
      authorizations.push(request.headers.get("Authorization"));
      bodies.push(await request.text());

      return kostCalls === 1
        ? jsonResponse({ message: "expired" }, 401)
        : jsonResponse({ id: "kost-1" });
    });

    const { data } = await postApiKosts({
      body: { name: "Kost Melati" },
      throwOnError: true,
    });

    expect(data).toEqual({ id: "kost-1" });
    expect(bodies).toEqual([
      JSON.stringify({ name: "Kost Melati" }),
      JSON.stringify({ name: "Kost Melati" }),
    ]);
    expect(authorizations).toEqual([
      "Bearer old-access",
      "Bearer new-access",
    ]);
  });
});
