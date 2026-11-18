import { useAuth } from "@/hooks";
import { Route as AdminRoute } from "@/routes/_authenticated/_admin";
import { Route as ManageRoute } from "@/routes/_authenticated/_manage";
import { Route as AuthenticatedRoute } from "@/routes/_authenticated";
import { Route as LoginRoute } from "@/routes/auth/login";
import { isRedirect } from "@tanstack/react-router";
import { beforeEach, describe, expect, it } from "vitest";

interface RouteWithGuard {
  options: {
    beforeLoad?: unknown;
  };
}

/**
 * Runs a route's beforeLoad guard and returns the redirect target, or null
 * when the guard lets the navigation through.
 *
 * `throw redirect(...)` throws a Response carrying its options, so the check
 * must use `isRedirect` instead of `toThrow`.
 */
function redirectTarget(route: RouteWithGuard): string | null {
  const beforeLoad = route.options.beforeLoad;
  const guard = (
    Array.isArray(beforeLoad) ? beforeLoad[0] : beforeLoad
  ) as (() => void) | undefined;

  if (!guard) {
    throw new Error("Route has no beforeLoad guard");
  }

  try {
    guard();
    return null;
  } catch (error) {
    if (!isRedirect(error)) throw error;
    return String(error.options.to);
  }
}

function signIn(roles?: Array<string> | null) {
  useAuth.setState({
    token: "test-access-token",
    refreshToken: "test-refresh-token",
    user: {
      id: "user-1",
      email: "user@example.com",
      fullName: "Test User",
      roles,
    },
    isAuthenticated: true,
    isLoading: false,
  });
}

function signOut() {
  useAuth.setState({
    token: null,
    refreshToken: null,
    user: null,
    isAuthenticated: false,
    isLoading: false,
  });
}

beforeEach(() => {
  signOut();
});

describe("_authenticated route guard", () => {
  it("redirects unauthenticated visitors to the login page", () => {
    expect(redirectTarget(AuthenticatedRoute)).toBe("/auth/login");
  });

  it("allows authenticated visitors through", () => {
    signIn(["User"]);

    expect(redirectTarget(AuthenticatedRoute)).toBeNull();
  });

  it("only checks the isAuthenticated flag, not the stored token", () => {
    // Current behavior: the guard trusts the flag alone.
    useAuth.setState({
      token: null,
      refreshToken: null,
      user: null,
      isAuthenticated: true,
    });

    expect(redirectTarget(AuthenticatedRoute)).toBeNull();
  });
});

describe("login route guard", () => {
  it("redirects authenticated visitors to the dashboard root", () => {
    signIn(["User"]);

    expect(redirectTarget(LoginRoute)).toBe("/");
  });

  it("allows guests to see the login page", () => {
    expect(redirectTarget(LoginRoute)).toBeNull();
  });
});

describe("_admin route guard", () => {
  it("redirects unauthenticated visitors to login even with an admin role", () => {
    useAuth.setState({
      token: null,
      refreshToken: null,
      user: { id: "user-1", roles: ["Admin"] },
      isAuthenticated: false,
    });

    expect(redirectTarget(AdminRoute)).toBe("/auth/login");
  });

  it("allows the admin role regardless of casing", () => {
    for (const role of ["Admin", "admin", "ADMIN"]) {
      signIn([role]);

      expect(redirectTarget(AdminRoute), `role ${role}`).toBeNull();
    }
  });

  it("allows an admin role among other roles", () => {
    signIn(["HumanResources", "Admin"]);

    expect(redirectTarget(AdminRoute)).toBeNull();
  });

  it("allows a missing or empty roles list", () => {
    // Current behavior: roles that are absent or empty are treated as allowed.
    // Change this test deliberately if the access policy gets tightened.
    for (const roles of [undefined, null, []]) {
      signIn(roles);

      expect(redirectTarget(AdminRoute)).toBeNull();
    }
  });

  it("allows an authenticated visitor without a user object", () => {
    // `!user?.roles` is true when the user is missing, so access is granted.
    useAuth.setState({
      token: "test-access-token",
      refreshToken: "test-refresh-token",
      user: null,
      isAuthenticated: true,
    });

    expect(redirectTarget(AdminRoute)).toBeNull();
  });

  it("redirects non-admin roles to the dashboard", () => {
    for (const roles of [["User"], ["HumanResources"], ["KostOwner"]]) {
      signIn(roles);

      expect(redirectTarget(AdminRoute), `roles ${roles.join(",")}`).toBe(
        "/dashboard",
      );
    }
  });
});

describe("_manage route guard", () => {
  it("redirects unauthenticated visitors to login even with an allowed role", () => {
    useAuth.setState({
      token: null,
      refreshToken: null,
      user: { id: "user-1", roles: ["KostOwner"] },
      isAuthenticated: false,
    });

    expect(redirectTarget(ManageRoute)).toBe("/auth/login");
  });

  it("allows every permitted role regardless of casing", () => {
    for (const role of [
      "KostOwner",
      "kostowner",
      "KOSTOWNER",
      "HumanResources",
      "humanresources",
      "HR",
      "hr",
      "Admin",
    ]) {
      signIn([role]);

      expect(redirectTarget(ManageRoute), `role ${role}`).toBeNull();
    }
  });

  it("allows when at least one role is permitted", () => {
    signIn(["User", "Admin"]);

    expect(redirectTarget(ManageRoute)).toBeNull();
  });

  it("allows a missing or empty roles list", () => {
    // Current behavior: roles that are absent or empty are treated as allowed.
    // Change this test deliberately if the access policy gets tightened.
    for (const roles of [undefined, null, []]) {
      signIn(roles);

      expect(redirectTarget(ManageRoute)).toBeNull();
    }
  });

  it("redirects roles without management access to the dashboard", () => {
    for (const roles of [["User"], ["Guest"]]) {
      signIn(roles);

      expect(redirectTarget(ManageRoute), `roles ${roles.join(",")}`).toBe(
        "/dashboard",
      );
    }
  });
});
